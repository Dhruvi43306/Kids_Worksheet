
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

        // ============================================================
        // GENERATE QUESTIONS
        // ============================================================

        public async Task<List<GeneratedQuestion>> GenerateQuestionsAsync(
            WorksheetTopics topic,
            WorksheetCategory category,
            QuestionType questionType,
            LearningLevel level,
            Difficulty difficulty,
            int questionCount)
        {
            if (questionCount <= 0 || questionCount > 50)
            {
                throw new ArgumentException(
                    "Question count must be between 1 and 50.");
            }

            string? apiKey = _configuration["OpenRouter:ApiKey"];
            string? model = _configuration["AI:Model"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException(
                    "OpenRouter:ApiKey is not configured.");
            }

            if (string.IsNullOrWhiteSpace(model))
            {
                throw new InvalidOperationException(
                    "AI:Model is not configured.");
            }

            // Only free models are allowed.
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
                0,
                3);

            int timeoutSeconds = Math.Clamp(
                _configuration.GetValue<int?>(
                    "AI:RequestTimeoutSeconds") ?? 180,
                15,
                300);

            int batchSize = Math.Clamp(
                _configuration.GetValue<int?>(
                    "AI:QuestionsPerRequest") ?? 3,
                1,
                5);

            int maxOutputTokens = Math.Clamp(
                _configuration.GetValue<int?>(
                    "AI:MaxOutputTokens") ?? 8192,
                2048,
                16384);

            _logger.LogInformation(
                "Configured OpenRouter model: {Model}",
                model);

            _logger.LogInformation(
                "Starting AI worksheet generation. " +
                "QuestionTypeId: {QuestionTypeId}, " +
                "QuestionTypeCode: {QuestionTypeCode}, " +
                "QuestionCount: {QuestionCount}, BatchSize: {BatchSize}",
                questionType.QuestionTypeId,
                questionType.Code,
                questionCount,
                batchSize);

            var allQuestions = new List<GeneratedQuestion>();

            var globallyUniqueQuestions =
                new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            int batchNumber = 0;

            while (allQuestions.Count < questionCount)
            {
                batchNumber++;

                int remainingQuestions =
                    questionCount - allQuestions.Count;

                int currentBatchSize =
                    Math.Min(batchSize, remainingQuestions);

                string originalPrompt = _promptBuilder.BuildPrompt(
                    topic,
                    category,
                    questionType,
                    level,
                    difficulty,
                    currentBatchSize);

                Exception? lastError = null;

                bool batchCompleted = false;

                for (int attempt = 0; attempt <= maxRetries; attempt++)
                {
                    try
                    {
                        string currentPrompt = originalPrompt;

                        if (allQuestions.Count > 0)
                        {
                            currentPrompt += BuildPreviousQuestionsContext(
                                allQuestions,
                                questionType.Code);
                        }

                        if (attempt > 0)
                        {
                            currentPrompt += """

REGENERATION REQUIREMENTS:

Your previous response was incomplete, invalid, or contained duplicate questions.

Previous attempt error:
""" + (lastError?.Message ?? "Unknown generation error") + """

Generate a completely new response.

1. Return the requested number of questions whenever possible.
2. Return only one valid JSON object.
3. Do not return reasoning or explanations.
4. Do not return Markdown.
5. Close every JSON object and array.
6. Every question must contain questionText.
7. Every question must contain questionData as an object.
8. Every question must contain correctAnswer.
9. Every question must contain marks.
10. Keep the response compact.
11. Do not repeat any previously generated question.
12. Do not reuse the same question data or examples from previous batches.
13. For classification activities, use different combinations of items.
14. Ensure the new questions are genuinely different, not just reworded instructions.

Return the complete JSON response.
""";
                        }

                        _logger.LogInformation(
                            "Generating batch {BatchNumber}. " +
                            "Attempt {Attempt}/{MaxAttempts}. " +
                            "QuestionTypeId: {QuestionTypeId}. " +
                            "RequestedBatchCount: {BatchCount}. " +
                            "PreviouslyGenerated: {PreviousCount}",
                            batchNumber,
                            attempt + 1,
                            maxRetries + 1,
                            questionType.QuestionTypeId,
                            currentBatchSize,
                            allQuestions.Count);

                        string outputText = await CallOpenRouterAsync(
                            apiKey,
                            model,
                            currentPrompt,
                            1,
                            timeoutSeconds,
                            maxOutputTokens);

                        List<GeneratedQuestion> batchQuestions =
                            ParseAndValidateQuestions(
                                outputText,
                                currentBatchSize,
                                questionType.QuestionTypeId);

                        // ====================================================
                        // DUPLICATE VALIDATION
                        // ====================================================

                        var batchUniqueQuestions =
                            new HashSet<string>(
                                StringComparer.OrdinalIgnoreCase);

                        var batchSignatures = new List<string>();

                        foreach (var question in batchQuestions)
                        {
                            string normalized = NormalizeQuestion(
                                question.QuestionText,
                                question.QuestionDataJson);

                            if (globallyUniqueQuestions.Contains(normalized))
                            {
                                throw new InvalidOperationException(
                                    "Duplicate question detected across batches. " +
                                    "QuestionText: " + question.QuestionText +
                                    ". QuestionData: " +
                                    LimitError(
                                        question.QuestionDataJson ?? string.Empty));
                            }

                            if (!batchUniqueQuestions.Add(normalized))
                            {
                                throw new InvalidOperationException(
                                    "Duplicate question detected within the current batch. " +
                                    "QuestionText: " + question.QuestionText +
                                    ". QuestionData: " +
                                    LimitError(
                                        question.QuestionDataJson ?? string.Empty));
                            }

                            batchSignatures.Add(normalized);
                        }

                        // Commit only after the complete batch passes validation.
                        foreach (string signature in batchSignatures)
                        {
                            globallyUniqueQuestions.Add(signature);
                        }

                        foreach (var question in batchQuestions)
                        {
                            question.QuestionNumber =
                                allQuestions.Count + 1;

                            allQuestions.Add(question);
                        }

                        batchCompleted = true;

                        _logger.LogInformation(
                            "Batch {BatchNumber} completed successfully. " +
                            "BatchGenerated: {BatchGenerated}/{BatchRequested}. " +
                            "TotalGenerated: {GeneratedCount}/{TotalCount}",
                            batchNumber,
                            batchQuestions.Count,
                            currentBatchSize,
                            allQuestions.Count,
                            questionCount);

                        break;
                    }
                    catch (InvalidOperationException ex)
                        when (IsRetryableGenerationError(ex.Message))
                    {
                        lastError = ex;

                        _logger.LogWarning(
                            "AI generation failed for batch {BatchNumber}. " +
                            "Attempt: {Attempt}. Error: {Error}",
                            batchNumber,
                            attempt + 1,
                            ex.Message);

                        if (attempt >= maxRetries)
                        {
                            break;
                        }

                        await Task.Delay(GetRetryDelay(attempt, null));
                    }
                }

                if (!batchCompleted)
                {
                    throw new InvalidOperationException(
                        $"AI failed to generate batch {batchNumber} " +
                        $"for QuestionTypeId {questionType.QuestionTypeId}. " +
                        $"Generated {allQuestions.Count}/{questionCount} questions. " +
                        $"Last error: {lastError?.Message}",
                        lastError);
                }
            }

            if (allQuestions.Count != questionCount)
            {
                throw new InvalidOperationException(
                    $"Expected {questionCount} questions, " +
                    $"but generated {allQuestions.Count}.");
            }

            _logger.LogInformation(
                "AI worksheet generation completed successfully. " +
                "QuestionTypeId: {QuestionTypeId}, TotalQuestions: {Count}",
                questionType.QuestionTypeId,
                allQuestions.Count);

            return allQuestions;
        }

        // ============================================================
        // PREVIOUS QUESTION CONTEXT
        // ============================================================

        private static string BuildPreviousQuestionsContext(
            List<GeneratedQuestion> previousQuestions,
            string? questionTypeCode)
        {
            var builder = new StringBuilder();

            builder.AppendLine();
            builder.AppendLine();
            builder.AppendLine("PREVIOUSLY GENERATED QUESTIONS:");
            builder.AppendLine();

            builder.AppendLine(
                "The following questions have already been generated successfully.");

            builder.AppendLine(
                "Use their actual question data to avoid generating duplicates.");

            foreach (var question in previousQuestions)
            {
                builder.AppendLine();
                builder.AppendLine(
                    $"Question {question.QuestionNumber}:");

                builder.AppendLine(
                    "QuestionText: " + question.QuestionText);

                builder.AppendLine(
                    "QuestionData: " +
                    (question.QuestionDataJson ?? "{}"));
            }

            builder.AppendLine();
            builder.AppendLine("IMPORTANT UNIQUENESS RULES:");

            builder.AppendLine(
                "1. Do not repeat any previous question.");

            builder.AppendLine(
                "2. Do not repeat the same question data with only a changed answer.");

            builder.AppendLine(
                "3. Do not generate the same examples or combinations again.");

            builder.AppendLine(
                "4. A common instruction may be reused when the activity type requires it.");

            builder.AppendLine(
                "5. Make the actual question content different.");

            builder.AppendLine(
                "6. For classification activities, generate different item combinations.");

            builder.AppendLine(
                "7. Do not copy the previous question data.");

            if (string.Equals(
                questionTypeCode,
                "CLASSIFY_ANIMALS_BY_FOOD_HABITS",
                StringComparison.OrdinalIgnoreCase))
            {
                builder.AppendLine();
                builder.AppendLine(
                    "SPECIAL RULE FOR CLASSIFY ANIMALS BY FOOD HABITS:");

                builder.AppendLine(
                    "The instruction 'Classify each animal according to what it eats' " +
                    "may be reused because it describes the activity.");

                builder.AppendLine(
                    "However, every new question must contain a different combination " +
                    "of five animals from all previous questions.");

                builder.AppendLine(
                    "Do not copy any previous animals array.");

                builder.AppendLine(
                    "Use scientifically accurate Herbivore, Carnivore and Omnivore answers.");

                builder.AppendLine(
                    "Keep the correct answer order identical to the new animals array.");
            }

            return builder.ToString();
        }

        // ============================================================
        // OPENROUTER API CALL
        // ============================================================

        private async Task<string> CallOpenRouterAsync(
            string apiKey,
            string model,
            string prompt,
            int maxRetries,
            int timeoutSeconds,
            int maxOutputTokens)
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
                            "You are a children's educational worksheet generator. " +
                            "Generate accurate educational questions. " +
                            "Return only complete valid JSON. " +
                            "Never return Markdown, explanations or reasoning. " +
                            "Never stop before completing the JSON response."
                    },
                    new
                    {
                        role = "user",
                        content = prompt
                    }
                },

                temperature = 0.2,

                max_tokens = maxOutputTokens,

                reasoning = new
                {
                    effort = "none"
                },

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
                    new MediaTypeWithQualityHeaderValue("application/json"));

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
                            responseBody,
                            model);
                    }

                    // ====================================================
                    // IMPORTANT: DAILY FREE-MODEL LIMIT
                    // ====================================================

                    // OpenRouter returns HTTP 429 for its daily free-model
                    // limit. This is NOT a temporary rate limit.
                    // Retrying cannot fix it, so stop immediately.
                    if (IsDailyFreeModelLimit(responseBody))
                    {
                        string resetInformation = string.Empty;

                        if (response.Headers.TryGetValues(
                            "X-RateLimit-Reset",
                            out var resetValues))
                        {
                            resetInformation =
                                " Rate limit reset timestamp (Unix milliseconds): " +
                                resetValues.FirstOrDefault();
                        }

                        _logger.LogError(
                            "OpenRouter daily free-model limit exhausted. " +
                            "No retries will be attempted. Response: {Response}",
                            LimitError(responseBody));

                        throw new InvalidOperationException(
                            "OPENROUTER_DAILY_FREE_LIMIT: " +
                            "The daily OpenRouter free-model request limit " +
                            "has been exhausted. Wait until the provider resets " +
                            "the limit or add credits to your OpenRouter account." +
                            resetInformation);
                    }

                    // Other quota/account restrictions also stop immediately.
                    if (response.StatusCode ==
                            HttpStatusCode.PaymentRequired ||
                        IsQuotaExhausted(responseBody))
                    {
                        throw new InvalidOperationException(
                            "OPENROUTER_QUOTA_EXHAUSTED: " +
                            "OpenRouter account quota or credits are insufficient. " +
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

        // ============================================================
        // EXTRACT OPENROUTER RESPONSE
        // ============================================================

        private string ExtractOpenRouterOutput(
            string responseBody,
            string requestedModel)
        {
            if (string.IsNullOrWhiteSpace(responseBody))
            {
                throw new InvalidOperationException(
                    "OpenRouter returned an empty response body.");
            }

            using JsonDocument document =
                JsonDocument.Parse(responseBody);

            JsonElement root = document.RootElement;

            string actualModel = "Unknown";

            if (root.TryGetProperty(
                "model",
                out JsonElement modelElement))
            {
                actualModel = modelElement.GetString() ?? "Unknown";
            }

            _logger.LogInformation(
                "OpenRouter model routing. Requested: {RequestedModel}, " +
                "Actual: {ActualModel}",
                requestedModel,
                actualModel);

            if (!root.TryGetProperty(
                    "choices",
                    out JsonElement choices) ||
                choices.ValueKind != JsonValueKind.Array ||
                choices.GetArrayLength() == 0)
            {
                throw new InvalidOperationException(
                    "OpenRouter returned no choices. Response: " +
                    LimitError(responseBody));
            }

            JsonElement choice = choices[0];

            string finishReason = "unknown";

            if (choice.TryGetProperty(
                "finish_reason",
                out JsonElement finishElement))
            {
                finishReason = finishElement.ToString();
            }

            if (string.Equals(
                finishReason,
                "length",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "AI output token limit reached. " +
                    "The model stopped before completing the JSON response. " +
                    "Actual model: " + actualModel);
            }

            if (!choice.TryGetProperty(
                    "message",
                    out JsonElement message) ||
                message.ValueKind != JsonValueKind.Object)
            {
                throw new InvalidOperationException(
                    "OpenRouter response does not contain a valid message.");
            }

            if (!message.TryGetProperty(
                "content",
                out JsonElement content))
            {
                throw new InvalidOperationException(
                    "OpenRouter message does not contain content.");
            }

            if (content.ValueKind == JsonValueKind.String)
            {
                string? result = content.GetString();

                if (!string.IsNullOrWhiteSpace(result))
                    return result;

                throw new InvalidOperationException(
                    "OpenRouter returned empty text content.");
            }

            if (content.ValueKind == JsonValueKind.Array)
            {
                var builder = new StringBuilder();

                foreach (JsonElement item in content.EnumerateArray())
                {
                    if (item.ValueKind == JsonValueKind.String)
                    {
                        builder.Append(item.GetString());
                        continue;
                    }

                    if (item.ValueKind != JsonValueKind.Object)
                        continue;

                    if (item.TryGetProperty(
                            "text",
                            out JsonElement textElement) &&
                        textElement.ValueKind == JsonValueKind.String)
                    {
                        builder.Append(textElement.GetString());
                    }
                    else if (item.TryGetProperty(
                                "content",
                                out JsonElement contentElement) &&
                             contentElement.ValueKind == JsonValueKind.String)
                    {
                        builder.Append(contentElement.GetString());
                    }
                }

                string result = builder.ToString();

                if (!string.IsNullOrWhiteSpace(result))
                    return result;

                throw new InvalidOperationException(
                    "OpenRouter returned an array without readable text.");
            }

            if (content.ValueKind == JsonValueKind.Object)
            {
                if (content.TryGetProperty(
                        "text",
                        out JsonElement textElement) &&
                    textElement.ValueKind == JsonValueKind.String)
                {
                    string? result = textElement.GetString();

                    if (!string.IsNullOrWhiteSpace(result))
                        return result;
                }

                if (content.TryGetProperty(
                        "content",
                        out JsonElement nestedContent) &&
                    nestedContent.ValueKind == JsonValueKind.String)
                {
                    string? result = nestedContent.GetString();

                    if (!string.IsNullOrWhiteSpace(result))
                        return result;
                }
            }

            string refusal = string.Empty;

            if (message.TryGetProperty(
                "refusal",
                out JsonElement refusalElement))
            {
                refusal = refusalElement.ToString();
            }

            string reasoningInfo = string.Empty;

            if (message.TryGetProperty(
                "reasoning",
                out JsonElement reasoningElement) &&
                reasoningElement.ValueKind == JsonValueKind.String)
            {
                reasoningInfo =
                    $"Reasoning characters: {reasoningElement.GetString()?.Length ?? 0}";
            }

            throw new InvalidOperationException(
                "OpenRouter returned no readable text content. " +
                "Content format: " + content.ValueKind +
                ". Finish reason: " + finishReason +
                ". Actual model: " + actualModel +
                ". " + reasoningInfo +
                ". Refusal: " + refusal);
        }

        // ============================================================
        // QUESTION VALIDATION
        // ============================================================

        private static List<GeneratedQuestion>
            ParseAndValidateQuestions(
                string outputText,
                int questionCount,
                int questionTypeId)
        {
            if (string.IsNullOrWhiteSpace(outputText))
            {
                throw new InvalidOperationException(
                    "AI returned an empty response.");
            }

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
                    $"AI returned invalid question JSON: {ex.Message}",
                    ex);
            }

            if (result?.Questions == null)
            {
                throw new InvalidOperationException(
                    "AI response does not contain a questions array.");
            }

            if (result.Questions.Count == 0)
            {
                throw new InvalidOperationException(
                    "AI returned zero questions. Please regenerate the batch.");
            }

            if (result.Questions.Count > questionCount)
            {
                throw new InvalidOperationException(
                    $"AI returned {result.Questions.Count} questions, " +
                    $"but only {questionCount} were requested.");
            }

            var generatedQuestions =
                new List<GeneratedQuestion>();

            var uniqueQuestions =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < result.Questions.Count; i++)
            {
                var item = result.Questions[i];

                if (item == null ||
                    string.IsNullOrWhiteSpace(item.QuestionText) ||
                    item.QuestionData == null ||
                    item.QuestionData.Value.ValueKind != JsonValueKind.Object ||
                    item.CorrectAnswer == null ||
                    item.CorrectAnswer.Value.ValueKind == JsonValueKind.Null ||
                    item.CorrectAnswer.Value.ValueKind == JsonValueKind.Undefined ||
                    item.Marks <= 0)
                {
                    throw new InvalidOperationException(
                        $"Invalid AI question at position {i + 1}.");
                }

                string correctAnswer =
                    item.CorrectAnswer.Value.ValueKind ==
                        JsonValueKind.String
                        ? item.CorrectAnswer.Value.GetString() ?? string.Empty
                        : item.CorrectAnswer.Value.GetRawText();

                if (string.IsNullOrWhiteSpace(correctAnswer))
                {
                    throw new InvalidOperationException(
                        $"Missing correct answer at position {i + 1}.");
                }

                string questionData =
                    item.QuestionData.Value.GetRawText();

                string normalized = NormalizeQuestion(
                    item.QuestionText,
                    questionData);

                if (!uniqueQuestions.Add(normalized))
                {
                    throw new InvalidOperationException(
                        $"Exact duplicate question detected at position {i + 1}. " +
                        $"QuestionText: {item.QuestionText}. " +
                        $"QuestionData: {LimitError(questionData)}");
                }

                generatedQuestions.Add(new GeneratedQuestion
                {
                    QuestionNumber = i + 1,
                    QuestionTypeId = questionTypeId,
                    QuestionText = item.QuestionText.Trim(),
                    QuestionDataJson = questionData,
                    CorrectAnswer = correctAnswer.Trim(),
                    Marks = item.Marks
                });
            }

            return generatedQuestions;
        }

        // ============================================================
        // DUPLICATE CHECK
        // ============================================================

        private static string NormalizeQuestion(
            string questionText,
            string? questionData)
        {
            string combined =
                (questionText ?? string.Empty) + " " +
                (questionData ?? string.Empty);

            return Regex.Replace(
                combined.ToLowerInvariant(),
                @"[^\p{L}\p{N}]",
                "");
        }

        // ============================================================
        // EXTRACT JSON
        // ============================================================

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

        // ============================================================
        // RETRYABLE GENERATION ERRORS
        // ============================================================

        private static bool IsRetryableGenerationError(string message)
        {
            // Provider quota errors must never enter the outer retry loop.
            if (message.Contains(
                    "OPENROUTER_DAILY_FREE_LIMIT",
                    StringComparison.OrdinalIgnoreCase) ||
                message.Contains(
                    "OPENROUTER_QUOTA_EXHAUSTED",
                    StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            string[] retryableErrors =
            {
                "invalid question JSON",
                "does not contain a questions array",
                "output token limit reached",
                "no readable text content",
                "empty text content",
                "empty response body",
                "without readable text",
                "does not contain content",
                "does not contain a valid message",
                "returned no choices",
                "invalid AI question",
                "missing correct answer",
                "duplicate question detected",
                "exact duplicate question",
                "returned zero questions"
            };

            return retryableErrors.Any(error =>
                message.Contains(
                    error,
                    StringComparison.OrdinalIgnoreCase));
        }

        // ============================================================
        // HTTP HELPERS
        // ============================================================

        private static bool IsDailyFreeModelLimit(string responseBody)
        {
            if (string.IsNullOrWhiteSpace(responseBody))
                return false;

            string message = responseBody.ToLowerInvariant();

            return message.Contains("free-models-per-day") ||
                   message.Contains("openrouter_free_tier_daily") ||
                   message.Contains("free model daily limit") ||
                   message.Contains("free-model daily limit");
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
            if (string.IsNullOrWhiteSpace(responseBody))
                return false;

            string message = responseBody.ToLowerInvariant();

            return message.Contains("daily limit") ||
                   message.Contains("daily quota") ||
                   message.Contains("insufficient credits") ||
                   message.Contains("free model limit exceeded") ||
                   message.Contains("free-models-per-day") ||
                   message.Contains("openrouter_free_tier_daily");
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
                        1,
                        30));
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
