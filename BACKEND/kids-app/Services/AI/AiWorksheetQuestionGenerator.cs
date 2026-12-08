
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using kids_app.Models;
using kids_app.Dto.AI;

namespace kids_app.Services.AI
{
    public class AiWorksheetQuestionGenerator
        : IAiWorksheetQuestionGenerator
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly AiPromptBuilder _promptBuilder;
        private readonly ILogger<AiWorksheetQuestionGenerator> _logger;

        private const string OpenRouterEndpoint =
            "https://openrouter.ai/api/v1/chat/completions";

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public AiWorksheetQuestionGenerator(
            HttpClient httpClient,
            IConfiguration configuration,
            AiPromptBuilder promptBuilder,
            ILogger<AiWorksheetQuestionGenerator> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _promptBuilder = promptBuilder;
            _logger = logger;
        }

        public async Task<List<GeneratedQuestion>> GenerateQuestionsAsync(
            WorksheetTopics topic,
            WorksheetCategory category,
            QuestionType questionType,
            LearningLevel level,
            Difficulty difficulty,
            int questionCount)
        {
            if (questionCount <= 0 || questionCount > 50)
                throw new ArgumentException(
                    "Question count must be between 1 and 50.");

            string? apiKey =
                _configuration["OpenRouter:ApiKey"];

            string? model =
                _configuration["AI:Model"];

            if (string.IsNullOrWhiteSpace(apiKey))
                throw new InvalidOperationException(
                    "OpenRouter:ApiKey is not configured.");

            if (string.IsNullOrWhiteSpace(model))
                throw new InvalidOperationException(
                    "AI:Model is not configured.");

            // Safety: Never allow a paid model.
            // Safety: Allow only explicitly free model routes.
            bool isFreeModel =
                model.Equals(
                    "openrouter/free",
                    StringComparison.OrdinalIgnoreCase)
                ||
                model.EndsWith(
                    ":free",
                    StringComparison.OrdinalIgnoreCase);

            if (!isFreeModel)
            {
                throw new InvalidOperationException(
                    "Only OpenRouter free models are allowed.");
            }

            int maxRetries = Math.Clamp(
                _configuration.GetValue<int?>("AI:MaxRetries") ?? 2,
                0, 3);

            int timeoutSeconds = Math.Clamp(
                _configuration.GetValue<int?>(
                    "AI:RequestTimeoutSeconds") ?? 120,
                15, 300);

            string prompt = _promptBuilder.BuildPrompt(
                topic,
                category,
                questionType,
                level,
                difficulty,
                questionCount);

            _logger.LogInformation(
                "Generating {Count} questions using OpenRouter model {Model}. QuestionTypeId: {QuestionTypeId}",
                questionCount,
                model,
                questionType.QuestionTypeId);

            string outputText = await CallOpenRouterAsync(
                apiKey,
                model,
                prompt,
                maxRetries,
                timeoutSeconds);

            return ParseAndValidateQuestions(
                outputText,
                questionCount,
                questionType.QuestionTypeId);
        }

        // -----------------------------------------
        // OPENROUTER API CALL
        // -----------------------------------------

        private async Task<string> CallOpenRouterAsync(
            string apiKey,
            string model,
            string prompt,
            int maxRetries,
            int timeoutSeconds)
        {
            var requestBody = new
            {
                model = model,

                messages = new object[]
                {
                    new
                    {
                        role = "system",
                        content =
                            "You are an educational worksheet generator. " +
                            "Return only valid JSON. Do not use Markdown fences."
                    },
                    new
                    {
                        role = "user",
                        content = prompt
                    }
                },

                temperature = 0.7,
                max_tokens = 8192,

                response_format = new
                {
                    type = "json_object"
                }
            };

            for (int attempt = 0; attempt <= maxRetries; attempt++)
            {
                using var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    OpenRouterEndpoint);

                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", apiKey);

                request.Headers.Accept.Add(
                    new MediaTypeWithQualityHeaderValue(
                        "application/json"));

                request.Headers.Add(
                    "X-Title",
                    "Kids Worksheet Generator");

                request.Content =
                    JsonContent.Create(requestBody);

                using var timeoutCts =
                    new CancellationTokenSource(
                        TimeSpan.FromSeconds(timeoutSeconds));

                try
                {
                    using var response = await _httpClient.SendAsync(
                        request,
                        HttpCompletionOption.ResponseContentRead,
                        timeoutCts.Token);

                    string responseBody =
                        await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        return ExtractOpenRouterOutput(
                            responseBody);
                    }

                    // Do not retry daily quota or account-credit errors.
                    if (response.StatusCode ==
                            HttpStatusCode.PaymentRequired ||
                        IsQuotaExhausted(responseBody))
                    {
                        throw new InvalidOperationException(
                            "OpenRouter free model limit or account restriction: " +
                            LimitError(responseBody));
                    }

                    bool transient =
                        IsTransientStatusCode(response.StatusCode);

                    if (!transient || attempt >= maxRetries)
                    {
                        throw new InvalidOperationException(
                            $"OpenRouter API failed. HTTP " +
                            $"{(int)response.StatusCode} " +
                            $"({response.StatusCode}). " +
                            LimitError(responseBody));
                    }

                    TimeSpan delay = GetRetryDelay(
                        attempt,
                        response.Headers.RetryAfter);

                    _logger.LogWarning(
                        "OpenRouter returned HTTP {StatusCode}. " +
                        "Retrying after {Delay} seconds. Attempt {Attempt}.",
                        (int)response.StatusCode,
                        delay.TotalSeconds,
                        attempt + 1);

                    await Task.Delay(delay);
                }
                catch (OperationCanceledException ex)
                    when (timeoutCts.IsCancellationRequested)
                {
                    if (attempt >= maxRetries)
                    {
                        throw new InvalidOperationException(
                            $"OpenRouter request timed out after " +
                            $"{timeoutSeconds} seconds.",
                            ex);
                    }

                    await Task.Delay(GetRetryDelay(attempt, null));
                }
                catch (HttpRequestException ex)
                {
                    if (attempt >= maxRetries)
                    {
                        throw new InvalidOperationException(
                            "OpenRouter network request failed.",
                            ex);
                    }

                    _logger.LogWarning(
                        ex,
                        "OpenRouter network error. Retrying attempt {Attempt}.",
                        attempt + 1);

                    await Task.Delay(GetRetryDelay(attempt, null));
                }
            }

            throw new InvalidOperationException(
                "OpenRouter request failed after all retries.");
        }

        // -----------------------------------------
        // READ OPENROUTER RESPONSE
        // -----------------------------------------

        private static string ExtractOpenRouterOutput(
            string responseBody)
        {
            using JsonDocument document =
                JsonDocument.Parse(responseBody);

            JsonElement root = document.RootElement;

            if (!root.TryGetProperty("choices", out var choices) ||
                choices.ValueKind != JsonValueKind.Array ||
                choices.GetArrayLength() == 0)
            {
                throw new InvalidOperationException(
                    "OpenRouter returned no choices.");
            }

            JsonElement message =
                choices[0].GetProperty("message");

            if (!message.TryGetProperty("content", out var content))
            {
                throw new InvalidOperationException(
                    "OpenRouter returned no message content.");
            }

            if (content.ValueKind == JsonValueKind.String)
            {
                return content.GetString() ?? string.Empty;
            }

            // Also support array-style text content.
            if (content.ValueKind == JsonValueKind.Array)
            {
                var builder = new StringBuilder();

                foreach (var item in content.EnumerateArray())
                {
                    if (item.TryGetProperty("text", out var text) &&
                        text.ValueKind == JsonValueKind.String)
                    {
                        builder.Append(text.GetString());
                    }
                }

                return builder.ToString();
            }

            throw new InvalidOperationException(
                "OpenRouter returned an unsupported content format.");
        }

        // -----------------------------------------
        // QUESTION VALIDATION
        // -----------------------------------------

        private static List<GeneratedQuestion>
            ParseAndValidateQuestions(
                string outputText,
                int questionCount,
                int questionTypeId)
        {
            if (string.IsNullOrWhiteSpace(outputText))
                throw new InvalidOperationException(
                    "AI returned an empty response.");

            string jsonText = ExtractJson(outputText);

            AiGeneratedQuestionResponseDto? result;

            try
            {
                result =
                    JsonSerializer.Deserialize<
                        AiGeneratedQuestionResponseDto>(
                            jsonText,
                            JsonOptions);
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException(
                    "AI returned invalid question JSON.",
                    ex);
            }

            if (result?.Questions == null)
                throw new InvalidOperationException(
                    "AI response does not contain a questions array.");

            if (result.Questions.Count != questionCount)
                throw new InvalidOperationException(
                    $"AI returned {result.Questions.Count} questions, " +
                    $"but {questionCount} were requested.");

            var generatedQuestions =
                new List<GeneratedQuestion>();

            var uniqueQuestions = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < result.Questions.Count; i++)
            {
                var item = result.Questions[i];

                if (item == null ||
                    string.IsNullOrWhiteSpace(item.QuestionText) ||
                    string.IsNullOrWhiteSpace(item.CorrectAnswer) ||
                    item.QuestionData == null ||
                    item.Marks <= 0)
                {
                    throw new InvalidOperationException(
                        $"Invalid AI question at position {i + 1}.");
                }

                string questionData = JsonSerializer.Serialize(item.QuestionData);

                string combinedQuestion =
                    item.QuestionText + " " +
                    questionData + " " +
                    item.CorrectAnswer;

                string normalized = Regex.Replace(
                    combinedQuestion.ToLowerInvariant(),
                    @"[^\p{L}\p{N}]",
                    "");

                if (!uniqueQuestions.Add(normalized))
                {
                    throw new InvalidOperationException(
                        $"Exact duplicate question detected at position {i + 1}.");
                }

                generatedQuestions.Add(new GeneratedQuestion
                {
                    QuestionNumber = i + 1,
                    QuestionTypeId = questionTypeId,
                    QuestionText = item.QuestionText.Trim(),
                    QuestionDataJson = JsonSerializer.Serialize(
                        item.QuestionData),
                    CorrectAnswer = item.CorrectAnswer.Trim(),
                    Marks = item.Marks
                });
            }

            return generatedQuestions;
        }

        // -----------------------------------------
        // HELPERS
        // -----------------------------------------

        private static string ExtractJson(string output)
        {
            string cleaned = output.Trim();

            cleaned = Regex.Replace(
                cleaned,
                @"^```(?:json)?\s*",
                "",
                RegexOptions.IgnoreCase);

            cleaned = Regex.Replace(
                cleaned,
                @"\s*```$",
                "").Trim();

            int first = cleaned.IndexOf('{');
            int last = cleaned.LastIndexOf('}');

            if (first >= 0 && last > first)
            {
                cleaned = cleaned.Substring(
                    first,
                    last - first + 1);
            }

            return cleaned;
        }

        private static bool IsTransientStatusCode(
            HttpStatusCode statusCode)
        {
            return statusCode == HttpStatusCode.RequestTimeout
                || statusCode == HttpStatusCode.TooManyRequests
                || statusCode == HttpStatusCode.InternalServerError
                || statusCode == HttpStatusCode.BadGateway
                || statusCode == HttpStatusCode.ServiceUnavailable
                || statusCode == HttpStatusCode.GatewayTimeout;
        }

        private static bool IsQuotaExhausted(string responseBody)
        {
            string message = responseBody.ToLowerInvariant();

            return message.Contains("daily limit") ||
                   message.Contains("daily quota") ||
                   message.Contains("insufficient credits") ||
                   message.Contains("free model limit exceeded");
        }

        private static TimeSpan GetRetryDelay(
            int attempt,
            RetryConditionHeaderValue? retryAfter)
        {
            if (retryAfter?.Delta != null)
            {
                return TimeSpan.FromSeconds(
                    Math.Clamp(
                        retryAfter.Delta.Value.TotalSeconds,
                        1, 30));
            }

            if (retryAfter?.Date != null)
            {
                double seconds =
                    (retryAfter.Date.Value -
                     DateTimeOffset.UtcNow).TotalSeconds;

                return TimeSpan.FromSeconds(
                    Math.Clamp(seconds, 1, 30));
            }

            double exponential =
                Math.Pow(2, attempt + 1);

            double jitter =
                Random.Shared.NextDouble();

            return TimeSpan.FromSeconds(
                Math.Min(exponential + jitter, 30));
        }

        private static string LimitError(string response)
        {
            if (string.IsNullOrWhiteSpace(response))
                return "No error details returned.";

            return response.Length > 2000
                ? response[..2000]
                : response;
        }
    }
}
