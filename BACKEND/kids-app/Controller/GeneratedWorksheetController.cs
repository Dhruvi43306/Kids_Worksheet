
using System.Text.RegularExpressions;
using kids_app.Data;
using kids_app.Dto.GenratedWorkSheet;
using kids_app.Models;
using kids_app.Services;
using kids_app.Services.AI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace kids_app.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GeneratedWorksheetController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly WorksheetQuestionGenerator _fallbackGenerator;
        private readonly EarlyLevelWorksheetGenerationService _earlyLevelGenerator;
        private readonly Grade1WorksheetGenerationService _grade1Generator;
        private readonly Grade2WorksheetGenerationService _grade2Generator;
        private readonly Grade3WorksheetGenerationService _grade3Generator;
        private readonly IAiWorksheetQuestionGenerator _aiWorksheetQuestionGenerator;
        private readonly ILogger<GeneratedWorksheetController> _logger;

        public GeneratedWorksheetController(
            AppDbContext context,
            WorksheetQuestionGenerator fallbackGenerator,
            EarlyLevelWorksheetGenerationService earlyLevelGenerator,
            Grade1WorksheetGenerationService grade1Generator,
            Grade2WorksheetGenerationService grade2Generator,
            Grade3WorksheetGenerationService grade3Generator,
            IAiWorksheetQuestionGenerator aiWorksheetQuestionGenerator,
            ILogger<GeneratedWorksheetController> logger)
        {
            _context = context;
            _fallbackGenerator = fallbackGenerator;
            _earlyLevelGenerator = earlyLevelGenerator;
            _grade1Generator = grade1Generator;
            _grade2Generator = grade2Generator;
            _grade3Generator = grade3Generator;
            _aiWorksheetQuestionGenerator = aiWorksheetQuestionGenerator;
            _logger = logger;
        }

        private ILevelWorksheetGenerationService ResolveLevelGenerator(
            string? levelName)
        {
            string normalized = new string(
                (levelName ?? string.Empty)
                .Where(char.IsLetterOrDigit)
                .ToArray())
                .ToLowerInvariant();

            return normalized switch
            {
                "earlylevel" or "early" => _earlyLevelGenerator,
                "grade1" or "gradeone" or "firstgrade" => _grade1Generator,
                "grade2" or "gradetwo" or "secondgrade" => _grade2Generator,
                "grade3" or "gradethree" or "thirdgrade" => _grade3Generator,
                _ => _fallbackGenerator
            };
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetGeneratedWorksheet(long id)
        {
            try
            {
                var worksheet = await _context.GeneratedWorksheets
                    .AsNoTracking()
                    .Include(x => x.Topic)
                    .Include(x => x.Level)
                    .Include(x => x.Difficulty)
                    .Include(x => x.VisualStyle)
                    .Include(x => x.Questions)
                        .ThenInclude(x => x.QuestionType)
                    .FirstOrDefaultAsync(
                        x => x.GeneratedWorksheetId == id);

                if (worksheet == null)
                {
                    return NotFound(new
                    {
                        message = $"Generated worksheet with ID {id} was not found."
                    });
                }

                var categoryIds = worksheet.Questions
                    .Select(x => x.QuestionType?.WorksheetCategoryId)
                    .Where(x => x.HasValue)
                    .Select(x => x!.Value)
                    .Distinct()
                    .ToList();

                var categoryId = categoryIds.FirstOrDefault();
                var categoryName = string.Empty;

                if (categoryId > 0)
                {
                    categoryName = await _context.worksheetCategories
                        .AsNoTracking()
                        .Where(x => x.WorksheetCategoryId == categoryId)
                        .Select(x => x.categoryName)
                        .FirstOrDefaultAsync() ?? string.Empty;
                }

                var response = new
                {
                    generatedWorksheetId = worksheet.GeneratedWorksheetId,
                    topicId = worksheet.TopicId,
                    topicName = worksheet.Topic?.TopicName,
                    levelId = worksheet.LevelId,
                    levelName = worksheet.Level?.LevelName,
                    categoryId,
                    categoryName,
                    difficultyId = worksheet.DifficultyId,
                    difficultyName = worksheet.Difficulty?.Name,
                    visualStyleId = worksheet.VisualStyleId,
                    visualStyleName = worksheet.VisualStyle?.Name,
                    questionCount = worksheet.QuestionCount,
                    worksheetTitle = worksheet.WorksheetTitle,
                    schoolName = worksheet.SchoolName,
                    studentName = worksheet.StudentName,
                    gradeName = worksheet.GradeName,
                    section = worksheet.Section,
                    teacherName = worksheet.TeacherName,

                    questions = worksheet.Questions
                        .OrderBy(x => x.QuestionNumber)
                        .Select(x => new
                        {
                            generatedQuestionId = x.GeneratedQuestionId,
                            questionNumber = x.QuestionNumber,
                            questionTypeId = x.QuestionTypeId,
                            questionTypeCode = x.QuestionType?.Code,
                            questionTypeName = x.QuestionType?.TypeName,
                            rendererKey = x.QuestionType?.RendererKey,
                            cssClass = ResolveCssClass(x.QuestionType),
                            questionText = x.QuestionText,
                            questionDataJson = x.QuestionDataJson,
                            correctAnswer = x.CorrectAnswer,
                            marks = x.Marks
                        })
                        .ToList()
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unexpected error retrieving worksheet {WorksheetId}.",
                    id);

                return StatusCode(500, new
                {
                    message = "Unexpected error retrieving generated worksheet.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        [HttpPost("generate")]
        public async Task<IActionResult> GenerateWorksheet(
            [FromBody] GenerateWorksheetRequestDto request)
        {
            try
            {
                // 1. Validate request

                if (request == null)
                {
                    return BadRequest(new
                    {
                        message = "Request body is required."
                    });
                }

                if (request.TopicId <= 0 ||
                    request.LevelId <= 0 ||
                    request.WorksheetCategoryId <= 0 ||
                    request.DifficultyId <= 0)
                {
                    return BadRequest(new
                    {
                        message = "Valid topic, level, category and difficulty IDs are required."
                    });
                }

                if (request.QuestionCount <= 0 ||
                    request.QuestionCount > 50)
                {
                    return BadRequest(new
                    {
                        message = "Question count must be between 1 and 50."
                    });
                }

                if (request.QuestionTypeIds == null ||
                    request.QuestionTypeIds.Count == 0)
                {
                    return BadRequest(new
                    {
                        message = "At least one question type is required."
                    });
                }

                var selectedQuestionTypeIds = request.QuestionTypeIds
                    .Where(x => x > 0)
                    .Distinct()
                    .ToList();

                if (selectedQuestionTypeIds.Count == 0)
                {
                    return BadRequest(new
                    {
                        message = "At least one valid question type is required."
                    });
                }

                // 2. Load topic, level, category and difficulty

                var topic = await _context.WorksheetTopics
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.TopicId == request.TopicId);

                if (topic == null)
                {
                    return BadRequest(new
                    {
                        message = $"Invalid topic ID: {request.TopicId}."
                    });
                }

                var level = await _context.LearningLevels
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.LevelId == request.LevelId);

                if (level == null)
                {
                    return BadRequest(new
                    {
                        message = $"Invalid learning level ID: {request.LevelId}."
                    });
                }

                var category = await _context.worksheetCategories
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.WorksheetCategoryId == request.WorksheetCategoryId &&
                        x.TopicId == request.TopicId &&
                        x.isActive);

                if (category == null)
                {
                    return BadRequest(new
                    {
                        message = "Selected category does not belong to the selected topic or is inactive."
                    });
                }

                var difficulty = await _context.Difficulties
                    .AsNoTracking()
                    .FirstOrDefaultAsync(
                        x => x.DifficultyId == request.DifficultyId);

                if (difficulty == null)
                {
                    return BadRequest(new
                    {
                        message = $"Invalid difficulty ID: {request.DifficultyId}."
                    });
                }


                // 3. Load all selected question types
                // 3. Load all selected question types

                var questionTypesFromDatabase = await _context.QuestionTypes
                    .AsNoTracking()
                    .Where(x => selectedQuestionTypeIds.Contains(x.QuestionTypeId))
                    .ToListAsync();

                // Log the actual database records for debugging.
                var diagnosticRows = questionTypesFromDatabase.Select(x => new
                {
                    x.QuestionTypeId,
                    x.Code,
                    x.TypeName,
                    x.WorksheetCategoryId,
                    x.IsActive,
                    x.GenerationMode,
                    x.RendererKey
                }).ToList();

                _logger.LogInformation(
                    "QuestionType validation: CategoryId={CategoryId}, SelectedIds={SelectedIds}, DatabaseRows={DatabaseRows}",
                    request.WorksheetCategoryId,
                    string.Join(",", selectedQuestionTypeIds),
                    System.Text.Json.JsonSerializer.Serialize(diagnosticRows)
                );

                // Check whether the selected IDs exist in the database.
                var foundIds = questionTypesFromDatabase
                    .Select(x => x.QuestionTypeId)
                    .ToHashSet();

                var nonexistentIds = selectedQuestionTypeIds
                    .Where(id => !foundIds.Contains(id))
                    .ToList();

                if (nonexistentIds.Count > 0)
                {
                    return BadRequest(new
                    {
                        message = "One or more selected question types do not exist.",
                        nonexistentQuestionTypeIds = nonexistentIds
                    });
                }

                // Check whether all selected question types belong to the selected category.
                var questionTypes = questionTypesFromDatabase
                    .Where(x => x.WorksheetCategoryId == request.WorksheetCategoryId)
                    .ToList();

                var mismatchedTypes = questionTypesFromDatabase
                    .Where(x => x.WorksheetCategoryId != request.WorksheetCategoryId)
                    .Select(x => new
                    {
                        x.QuestionTypeId,
                        x.TypeName,
                        x.Code,
                        actualCategoryId = x.WorksheetCategoryId,
                        requestedCategoryId = request.WorksheetCategoryId
                    })
                    .ToList();

                if (mismatchedTypes.Count > 0)
                {
                    return BadRequest(new
                    {
                        message = "Some selected question types belong to a different category.",
                        requestedCategoryId = request.WorksheetCategoryId,
                        mismatchedQuestionTypes = mismatchedTypes
                    });
                }

                // Check inactive question types.
                var inactiveTypes = questionTypes
                    .Where(x => !x.IsActive)
                    .Select(x => new
                    {
                        x.QuestionTypeId,
                        x.TypeName,
                        x.Code
                    })
                    .ToList();

                if (inactiveTypes.Count > 0)
                {
                    return BadRequest(new
                    {
                        message = "One or more selected question types are inactive.",
                        inactiveQuestionTypes = inactiveTypes
                    });
                }

                var missingRenderers = questionTypes
                    .Where(x => string.IsNullOrWhiteSpace(x.RendererKey))
                    .Select(x => new
                    {
                        x.QuestionTypeId,
                        x.TypeName,
                        x.Code
                    })
                    .ToList();

                if (missingRenderers.Count > 0)
                {
                    return BadRequest(new
                    {
                        message = "One or more selected question types do not have a RendererKey.",
                        missingRendererQuestionTypes = missingRenderers
                    });
                }

                var unsupportedModes = questionTypes
                    .Where(x =>
                        !string.Equals(
                            x.GenerationMode?.Trim(),
                            "AI",
                            StringComparison.OrdinalIgnoreCase) &&
                        !string.Equals(
                            x.GenerationMode?.Trim(),
                            "CODE",
                            StringComparison.OrdinalIgnoreCase))
                    .Select(x => new
                    {
                        x.QuestionTypeId,
                        x.TypeName,
                        x.GenerationMode
                    })
                    .ToList();

                if (unsupportedModes.Count > 0)
                {
                    return BadRequest(new
                    {
                        message = "Question types must have GenerationMode AI or CODE.",
                        unsupportedModes
                    });
                }

                // 4. Visual style validation

                bool requiredVisualStyle = questionTypes.Any(q =>
                {
                    string code = q.Code?.Trim().ToUpperInvariant()
                        ?? string.Empty;

                    return code switch
                    {
                        "COUNT_OBJECTS" => true,
                        "PATTERN" => true,
                        "ODD_EVEN_PATTERNS" => true,
                        "HOW_MANY_ALTOGETHER" => true,
                        "COUNT_ADD_CHOOSE" => true,
                        "MATCH_OBJECTS_NUMBER" => true,
                        "COMPLETE_ADDITION_SENTENCE" => true,
                        "NUMBER_LINE_ADDITION" => false,
                        _ => false
                    };
                });

                if (requiredVisualStyle && !request.VisualStyleId.HasValue)
                {
                    return BadRequest(new
                    {
                        message = "Visual style is required for the selected question type."
                    });
                }

                VisualStyle? visualStyle = null;

                if (request.VisualStyleId.HasValue &&
                    request.VisualStyleId.Value > 0)
                {
                    visualStyle = await _context.VisualStyles
                        .AsNoTracking()
                        .FirstOrDefaultAsync(
                            x => x.VisualStyleId == request.VisualStyleId.Value);

                    if (visualStyle == null || !visualStyle.IsActive)
                    {
                        return BadRequest(new
                        {
                            message = "Selected visual style does not exist or is inactive."
                        });
                    }
                }

                var visualStyleItems = new List<VisualStyleItem>();
                var visualIcons = new List<string>();

                if (visualStyle != null)
                {
                    visualStyleItems = await _context.VisualStyleItems
                        .AsNoTracking()
                        .Where(x =>
                            x.VisualStyleId == visualStyle.VisualStyleId &&
                            x.IsActive &&
                            x.Icon != null &&
                            x.Icon != "")
                        .OrderBy(x => x.DisplayOrder)
                        .ToListAsync();

                    visualIcons = visualStyleItems
                        .Select(x => x.Icon!)
                        .ToList();

                    if (visualIcons.Count == 0)
                    {
                        return BadRequest(new
                        {
                            message = "Selected visual style has no active icons."
                        });
                    }
                }

                string? visualStyleName = visualStyle?.Name;

                // 5. Create the question sequence

                var questionTypeSequence = BuildQuestionTypeSequence(
                    selectedQuestionTypeIds,
                    request.QuestionCount);

                // 6. Generate AI questions in batches.
                // One AI call per selected AI question type.

                var aiQuestionQueues =
                    new Dictionary<int, Queue<GeneratedQuestion>>();

                foreach (var questionType in questionTypes)
                {
                    bool isAi = string.Equals(
                        questionType.GenerationMode?.Trim(),
                        "AI",
                        StringComparison.OrdinalIgnoreCase);

                    if (!isAi)
                        continue;

                    int requiredCount = questionTypeSequence.Count(
                        id => id == questionType.QuestionTypeId);

                    if (requiredCount == 0)
                        continue;

                    try
                    {
                        _logger.LogInformation(
                            "Generating {Count} AI questions for type {QuestionTypeId}.",
                            requiredCount,
                            questionType.QuestionTypeId);

                        var aiQuestions =
                            await _aiWorksheetQuestionGenerator.GenerateQuestionsAsync(
                                topic,
                                category,
                                questionType,
                                level,
                                difficulty,
                                requiredCount);

                        if (aiQuestions == null ||
                            aiQuestions.Count != requiredCount)
                        {
                            throw new InvalidOperationException(
                                $"AI returned an incorrect number of questions for type {questionType.QuestionTypeId}.");
                        }

                        aiQuestionQueues[questionType.QuestionTypeId] =
                            new Queue<GeneratedQuestion>(aiQuestions);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(
                            ex,
                            "AI generation failed for question type {QuestionTypeId}.",
                            questionType.QuestionTypeId);

                        return StatusCode(500, new
                        {
                            message = "AI question generation failed.",
                            questionTypeId = questionType.QuestionTypeId,
                            questionTypeName = questionType.TypeName,
                            questionTypeCode = questionType.Code,
                            error = ex.Message
                        });
                    }
                }

                // 7. Create worksheet

                var worksheet = new GeneratedWorksheet
                {
                    TopicId = request.TopicId,
                    LevelId = request.LevelId,
                    DifficultyId = request.DifficultyId,
                    VisualStyleId = request.VisualStyleId,
                    QuestionCount = request.QuestionCount,

                    WorksheetTitle =
                        $"{topic.TopicName} - {category.categoryName} Worksheet",

                    SchoolName = request.SchoolName,
                    StudentName = request.StudentName,
                    GradeName = request.GradeName,
                    Section = request.Section,
                    TeacherName = request.TeacherName
                };

                var usedNumbers = new HashSet<int>();
                var usedQuestionKeys = new HashSet<string>();
                var usedGameCombinations = new HashSet<string>();

                // 8. Generate questions in the selected sequence

                for (int i = 0; i < request.QuestionCount; i++)
                {
                    int questionNumber = i + 1;
                    int questionTypeId = questionTypeSequence[i];

                    var questionType = questionTypes.First(
                        x => x.QuestionTypeId == questionTypeId);

                    GeneratedQuestion question;

                    try
                    {
                        bool isAi = string.Equals(
                            questionType.GenerationMode?.Trim(),
                            "AI",
                            StringComparison.OrdinalIgnoreCase);

                        if (isAi)
                        {
                            // AI question: use the OpenRouter AI service.
                            // Do not call the old C# generator.

                            if (!aiQuestionQueues.TryGetValue(
                                questionTypeId,
                                out var queue) ||
                                queue.Count == 0)
                            {
                                throw new InvalidOperationException(
                                    $"No AI questions remain for question type {questionTypeId}.");
                            }

                            question = queue.Dequeue();
                            question.QuestionNumber = questionNumber;
                            question.QuestionTypeId = questionTypeId;
                        }
                        else
                        {
                            // CODE question: use the existing level generator.

                            ILevelWorksheetGenerationService selectedGenerator =
                                ResolveLevelGenerator(level.LevelName);

                            const int maxAttempts = 100;
                            int attempts = 0;

                            while (true)
                            {
                                attempts++;

                                question = selectedGenerator.GenerateQuestion(
                                    questionNumber,
                                    questionType,
                                    request.LevelId,
                                    request.DifficultyId,
                                    visualStyleName,
                                    visualIcons,
                                    usedNumbers,
                                    visualStyleItems,
                                    usedGameCombinations);

                                string questionKey =
                                    $"{question.QuestionTypeId}|{question.QuestionText}|{question.QuestionDataJson}";

                                if (usedQuestionKeys.Add(questionKey))
                                    break;

                                if (attempts >= maxAttempts)
                                {
                                    throw new InvalidOperationException(
                                        $"Could not generate a unique question after {maxAttempts} attempts.");
                                }
                            }
                        }

                        if (question == null)
                        {
                            throw new InvalidOperationException(
                                "Question generator returned null.");
                        }

                        if (string.IsNullOrWhiteSpace(question.QuestionText) ||
                            string.IsNullOrWhiteSpace(question.QuestionDataJson) ||
                            string.IsNullOrWhiteSpace(question.CorrectAnswer) ||
                            question.Marks <= 0)
                        {
                            throw new InvalidOperationException(
                                $"Generated question {questionNumber} has incomplete data.");
                        }

                        worksheet.Questions.Add(question);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(
                            ex,
                            "Question generation failed at question {QuestionNumber}, type {QuestionTypeId}.",
                            questionNumber,
                            questionTypeId);

                        return StatusCode(500, new
                        {
                            message = "Question generation failed.",
                            questionNumber,
                            questionTypeId,
                            questionTypeName = questionType.TypeName,
                            questionTypeCode = questionType.Code,
                            generationMode = questionType.GenerationMode,
                            error = ex.Message
                        });
                    }
                }

                // 9. Verify final question count

                if (worksheet.Questions.Count != request.QuestionCount)
                {
                    return StatusCode(500, new
                    {
                        message = "Generated question count does not match requested count.",
                        expected = request.QuestionCount,
                        actual = worksheet.Questions.Count
                    });
                }

                // 10. Save worksheet and questions

                try
                {
                    _context.GeneratedWorksheets.Add(worksheet);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException ex)
                {
                    _logger.LogError(
                        ex,
                        "Database error while saving worksheet.");

                    return StatusCode(500, new
                    {
                        message = "Worksheet generation succeeded, but saving to database failed.",
                        error = ex.Message,
                        innerError = ex.InnerException?.Message
                    });
                }

                // 11. Return the same response structure used by the frontend

                var questionTypeMap = questionTypes
                    .ToDictionary(q => q.QuestionTypeId);

                var response = new
                {
                    generatedWorksheetId = worksheet.GeneratedWorksheetId,
                    topicId = worksheet.TopicId,
                    topicName = topic.TopicName,
                    levelId = worksheet.LevelId,
                    levelName = level.LevelName,
                    categoryId = category.WorksheetCategoryId,
                    categoryName = category.categoryName,
                    difficultyId = worksheet.DifficultyId,
                    difficultyName = difficulty.Name,
                    visualStyleId = worksheet.VisualStyleId,
                    visualStyleName,
                    questionCount = worksheet.QuestionCount,
                    worksheetTitle = worksheet.WorksheetTitle,
                    schoolName = worksheet.SchoolName,
                    studentName = worksheet.StudentName,
                    gradeName = worksheet.GradeName,
                    section = worksheet.Section,
                    teacherName = worksheet.TeacherName,

                    questions = worksheet.Questions
                        .OrderBy(x => x.QuestionNumber)
                        .Select(x =>
                        {
                            var qt = questionTypeMap.GetValueOrDefault(
                                x.QuestionTypeId);

                            return new
                            {
                                generatedQuestionId = x.GeneratedQuestionId,
                                questionNumber = x.QuestionNumber,
                                questionTypeId = x.QuestionTypeId,
                                questionTypeCode = qt?.Code,
                                questionTypeName = qt?.TypeName,
                                rendererKey = qt?.RendererKey,
                                questionText = x.QuestionText,
                                questionDataJson = x.QuestionDataJson,
                                correctAnswer = x.CorrectAnswer,
                                marks = x.Marks
                            };
                        })
                        .ToList()
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unexpected error generating worksheet.");

                return StatusCode(500, new
                {
                    message = "Unexpected error generating worksheet.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        private static string? ResolveCssClass(
            QuestionType? questionType)
        {
            if (questionType == null ||
                string.IsNullOrWhiteSpace(questionType.RendererKey))
            {
                return null;
            }

            var key = questionType.RendererKey.Trim();

            var kebabKey = Regex.Replace(
                key,
                "([a-z0-9])([A-Z])",
                "$1-$2");

            kebabKey = Regex.Replace(
                kebabKey,
                "[^a-zA-Z0-9]+",
                "-")
                .Trim('-')
                .ToLowerInvariant();

            return string.IsNullOrWhiteSpace(kebabKey)
                ? null
                : $"question-type-{kebabKey}";
        }

        private List<int> BuildQuestionTypeSequence(
            List<int> selectedTypes,
            int questionCount)
        {
            if (selectedTypes == null || selectedTypes.Count == 0)
            {
                throw new ArgumentException(
                    "No question types were selected.");
            }

            if (questionCount <= 0)
            {
                throw new ArgumentException(
                    "Question count must be greater than zero.");
            }

            var sequence = new List<int>();

            for (int i = 0; i < questionCount; i++)
            {
                sequence.Add(selectedTypes[i % selectedTypes.Count]);
            }

            Shuffle(sequence);

            return sequence;
        }

        private void Shuffle(List<int> values)
        {
            if (values == null || values.Count <= 1)
                return;

            for (int i = values.Count - 1; i > 0; i--)
            {
                int j = Random.Shared.Next(i + 1);
                (values[i], values[j]) = (values[j], values[i]);
            }
        }
    }
}
