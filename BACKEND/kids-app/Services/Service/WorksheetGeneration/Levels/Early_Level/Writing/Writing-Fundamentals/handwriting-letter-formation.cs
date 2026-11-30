using kids_app.Models;
using kids_app.Services.Configurations.Writing;
using System.Text.Json;

namespace kids_app.Services
{
    public partial class EarlyLevelWorksheetGenerationService
    {

        private GeneratedQuestion GeneratePreWritingQuestion(int questionNumber,int questionTypeId,string questionTypeCode,int levelId,int difficultyId,HashSet<string> usedGameCombinations)
        {
            if (usedGameCombinations == null)
                throw new ArgumentNullException(nameof(usedGameCombinations));

            questionTypeCode = (questionTypeCode ?? string.Empty)
                .Trim()
                .ToUpperInvariant();

            int actualDifficulty = ResolveDifficulty(difficultyId);

            PreWritingSettings settings;

            try
            {
                settings = PreWritingDifficultyConfig.GetSettings(
                    questionTypeCode,
                    levelId,
                    actualDifficulty);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Pre-writing settings not found for Level {levelId}, Difficulty {actualDifficulty}, Type {questionTypeCode}.",
                    ex);
            }

            string questionText;
            object data;
            string correctAnswer;

            switch (questionTypeCode)
            {
                // =========================================================
                // 1. TRACE STRAIGHT LINES
                // =========================================================
                case "TRACE_STRAIGHT_LINES":
                    {
                        var variations = new List<(string Name, string Path)>
            {
                ("HORIZONTAL", "M 20 50 L 280 50"),
                ("VERTICAL", "M 150 10 L 150 90"),
                ("DIAGONAL_UP", "M 20 90 L 280 10"),
                ("DIAGONAL_DOWN", "M 20 10 L 280 90"),
                ("SHORT_HORIZONTAL", "M 40 50 L 260 50"),
                ("SHORT_VERTICAL", "M 150 20 L 150 80"),
                ("DIAGONAL_UP_SHORT", "M 60 80 L 240 20"),
                ("DIAGONAL_DOWN_SHORT", "M 60 20 L 240 80"),
                ("DOUBLE_HORIZONTAL", "M 20 30 L 280 30 M 20 70 L 280 70"),
                ("DOUBLE_VERTICAL", "M 100 10 L 100 90 M 200 10 L 200 90"),
                ("LONG_DIAGONAL_UP", "M 10 95 L 290 5"),
                ("LONG_DIAGONAL_DOWN", "M 10 5 L 290 95")
            };

                        var rows = new List<object>();
                        var selectedVariations = new List<string>();

                        for (int i = 0; i < settings.PathCount; i++)
                        {
                            var available = variations
                                .Where(v => !selectedVariations.Contains(v.Name))
                                .ToList();

                            if (available.Count == 0)
                            {
                                available = variations.ToList();
                                selectedVariations.Clear();
                            }

                            var selected = available[
                                Random.Shared.Next(available.Count)];

                            selectedVariations.Add(selected.Name);

                            rows.Add(new
                            {
                                rowNumber = i + 1,
                                variation = selected.Name,
                                path = selected.Path,
                                guidePath = selected.Path,
                                showGuide = settings.ShowGuide,
                                complexity = settings.Complexity,
                                spacing = settings.Spacing
                            });
                        }

                        string combinationKey =
                            $"STRAIGHT:L{levelId}:D{actualDifficulty}:" +
                            string.Join("-", selectedVariations);

                        if (!usedGameCombinations.Add(combinationKey))
                        {
                            // Try another order to make a new worksheet combination.
                            selectedVariations.Clear();
                            rows.Clear();

                            var shuffled = variations
                                .OrderBy(_ => Random.Shared.Next())
                                .Take(settings.PathCount)
                                .ToList();

                            foreach (var selected in shuffled)
                            {
                                selectedVariations.Add(selected.Name);

                                rows.Add(new
                                {
                                    rowNumber = rows.Count + 1,
                                    variation = selected.Name,
                                    path = selected.Path,
                                    guidePath = selected.Path,
                                    showGuide = settings.ShowGuide,
                                    complexity = settings.Complexity,
                                    spacing = settings.Spacing
                                });
                            }

                            combinationKey =
                                $"STRAIGHT:L{levelId}:D{actualDifficulty}:" +
                                string.Join("-", selectedVariations);

                            if (!usedGameCombinations.Add(combinationKey))
                            {
                                throw new InvalidOperationException(
                                    "Unable to generate a unique straight-line worksheet combination.");
                            }
                        }

                        questionText = "Trace the straight lines carefully.";

                        data = new
                        {
                            renderKey = "TraceStraightLines",
                            questionType = "traceStraightLines",
                            levelId,
                            difficultyId = actualDifficulty,
                            pathCount = settings.PathCount,
                            complexity = settings.Complexity,
                            spacing = settings.Spacing,
                            pointCount = settings.PointCount,
                            showGuide = settings.ShowGuide,
                            isMixed = settings.IsMixed,
                            instruction = questionText,
                            rows
                        };

                        correctAnswer = "Straight lines traced.";
                        break;
                    }

                // =========================================================
                // 2. TRACE CURVED LINES
                // =========================================================
                case "TRACE_CURVED_LINES":
                    {
                        var variations = new List<(string Name, string Path)>
            {
                ("ARC", "M 20 70 Q 150 10 280 70"),
                ("WAVE", "M 10 50 Q 70 10 130 50 T 290 50"),
                ("LOOP", "M 20 50 C 20 10 100 10 100 50 C 100 90 20 90 20 50"),
                ("S_SHAPE", "M 20 20 C 280 20 20 80 280 80"),
                ("C_SHAPE", "M 250 20 C 100 20 100 80 250 80"),
                ("U_SHAPE", "M 20 20 Q 150 100 280 20"),
                ("DOUBLE_WAVE", "M 10 35 Q 70 5 130 35 T 290 35"),
                ("CIRCLE_CURVE", "M 40 50 C 40 10 260 10 260 50"),
                ("SPIRAL_CURVE", "M 150 50 C 250 50 250 90 150 90 C 70 90 70 20 150 20"),
                ("CLOUD_CURVE", "M 20 60 Q 70 10 120 60 T 280 60"),
                ("HILL_CURVE", "M 10 80 Q 150 0 290 80"),
                ("REVERSE_HILL", "M 10 10 Q 150 100 290 10")
            };

                        var rows = new List<object>();
                        var selectedVariations = new List<string>();

                        for (int i = 0; i < settings.PathCount; i++)
                        {
                            var available = variations
                                .Where(v => !selectedVariations.Contains(v.Name))
                                .ToList();

                            if (available.Count == 0)
                            {
                                available = variations.ToList();
                                selectedVariations.Clear();
                            }

                            var selected = available[
                                Random.Shared.Next(available.Count)];

                            selectedVariations.Add(selected.Name);

                            rows.Add(new
                            {
                                rowNumber = i + 1,
                                variation = selected.Name,
                                path = selected.Path,
                                guidePath = selected.Path,
                                showGuide = settings.ShowGuide,
                                complexity = settings.Complexity,
                                spacing = settings.Spacing,
                                pointCount = settings.PointCount
                            });
                        }

                        string combinationKey =
                            $"CURVED:L{levelId}:D{actualDifficulty}:" +
                            string.Join("-", selectedVariations);

                        if (!usedGameCombinations.Add(combinationKey))
                        {
                            selectedVariations.Clear();
                            rows.Clear();

                            var shuffled = variations
                                .OrderBy(_ => Random.Shared.Next())
                                .Take(settings.PathCount)
                                .ToList();

                            foreach (var selected in shuffled)
                            {
                                selectedVariations.Add(selected.Name);

                                rows.Add(new
                                {
                                    rowNumber = rows.Count + 1,
                                    variation = selected.Name,
                                    path = selected.Path,
                                    guidePath = selected.Path,
                                    showGuide = settings.ShowGuide,
                                    complexity = settings.Complexity,
                                    spacing = settings.Spacing,
                                    pointCount = settings.PointCount
                                });
                            }

                            combinationKey =
                                $"CURVED:L{levelId}:D{actualDifficulty}:" +
                                string.Join("-", selectedVariations);

                            if (!usedGameCombinations.Add(combinationKey))
                            {
                                throw new InvalidOperationException(
                                    "Unable to generate a unique curved-line worksheet combination.");
                            }
                        }

                        questionText = "Trace the curved lines carefully.";

                        data = new
                        {
                            renderKey = "TraceCurvedLines",
                            questionType = "traceCurvedLines",
                            levelId,
                            difficultyId = actualDifficulty,
                            pathCount = settings.PathCount,
                            complexity = settings.Complexity,
                            spacing = settings.Spacing,
                            pointCount = settings.PointCount,
                            showGuide = settings.ShowGuide,
                            isMixed = settings.IsMixed,
                            instruction = questionText,
                            rows
                        };

                        correctAnswer = "Curved lines traced.";
                        break;
                    }

                // =========================================================
                // 3. TRACE ZIGZAG LINES
                // =========================================================
                case "TRACE_ZIGZAG_LINES":
                    {
                        var variations = new List<(string Name, string Path)>
            {
                ("ZIGZAG_SMALL", "M 10 50 L 40 20 L 70 50 L 100 20 L 130 50 L 160 20 L 190 50 L 220 20 L 250 50 L 280 20"),
                ("ZIGZAG_MEDIUM", "M 10 80 L 60 20 L 110 80 L 160 20 L 210 80 L 260 20"),
                ("ZIGZAG_LARGE", "M 10 90 L 100 10 L 190 90 L 280 10"),
                ("TRIANGLE_WAVE", "M 10 80 L 50 20 L 90 80 L 130 20 L 170 80 L 210 20 L 250 80 L 290 20"),
                ("SAWTOOTH", "M 10 80 L 40 10 L 70 80 L 100 10 L 130 80 L 160 10 L 190 80 L 220 10 L 250 80 L 280 10"),
                ("DOUBLE_ZIGZAG", "M 10 20 L 60 80 L 110 20 L 160 80 L 210 20 L 260 80"),
                ("WIDE_ZIGZAG", "M 10 50 L 80 10 L 150 90 L 220 10 L 290 90"),
                ("NARROW_ZIGZAG", "M 10 50 L 30 20 L 50 50 L 70 20 L 90 50 L 110 20 L 130 50 L 150 20 L 170 50 L 190 20 L 210 50 L 230 20 L 250 50 L 270 20 L 290 50"),
                ("MOUNTAIN_ZIGZAG", "M 10 80 L 60 20 L 110 80 L 160 20 L 210 80 L 260 20 L 290 80"),
                ("STEEP_ZIGZAG", "M 10 90 L 50 10 L 90 90 L 130 10 L 170 90 L 210 10 L 250 90 L 290 10"),
                ("STEP_ZIGZAG", "M 10 80 L 60 30 L 110 80 L 160 30 L 210 80 L 260 30"),
                ("REVERSE_ZIGZAG", "M 10 10 L 60 80 L 110 10 L 160 80 L 210 10 L 260 80")
            };

                        var rows = new List<object>();
                        var selectedVariations = new List<string>();

                        for (int i = 0; i < settings.PathCount; i++)
                        {
                            var available = variations
                                .Where(v => !selectedVariations.Contains(v.Name))
                                .ToList();

                            if (available.Count == 0)
                            {
                                available = variations.ToList();
                                selectedVariations.Clear();
                            }

                            var selected = available[
                                Random.Shared.Next(available.Count)];

                            selectedVariations.Add(selected.Name);

                            rows.Add(new
                            {
                                rowNumber = i + 1,
                                variation = selected.Name,
                                path = selected.Path,
                                guidePath = selected.Path,
                                showGuide = settings.ShowGuide,
                                complexity = settings.Complexity,
                                spacing = settings.Spacing,
                                pointCount = settings.PointCount
                            });
                        }

                        string combinationKey =
                            $"ZIGZAG:L{levelId}:D{actualDifficulty}:" +
                            string.Join("-", selectedVariations);

                        if (!usedGameCombinations.Add(combinationKey))
                        {
                            selectedVariations.Clear();
                            rows.Clear();

                            var shuffled = variations
                                .OrderBy(_ => Random.Shared.Next())
                                .Take(settings.PathCount)
                                .ToList();

                            foreach (var selected in shuffled)
                            {
                                selectedVariations.Add(selected.Name);

                                rows.Add(new
                                {
                                    rowNumber = rows.Count + 1,
                                    variation = selected.Name,
                                    path = selected.Path,
                                    guidePath = selected.Path,
                                    showGuide = settings.ShowGuide,
                                    complexity = settings.Complexity,
                                    spacing = settings.Spacing,
                                    pointCount = settings.PointCount
                                });
                            }

                            combinationKey =
                                $"ZIGZAG:L{levelId}:D{actualDifficulty}:" +
                                string.Join("-", selectedVariations);

                            if (!usedGameCombinations.Add(combinationKey))
                            {
                                throw new InvalidOperationException(
                                    "Unable to generate a unique zigzag worksheet combination.");
                            }
                        }

                        questionText = "Trace the zigzag lines carefully.";

                        data = new
                        {
                            renderKey = "TraceZigzagLines",
                            questionType = "traceZigzagLines",
                            levelId,
                            difficultyId = actualDifficulty,
                            pathCount = settings.PathCount,
                            complexity = settings.Complexity,
                            spacing = settings.Spacing,
                            pointCount = settings.PointCount,
                            showGuide = settings.ShowGuide,
                            isMixed = settings.IsMixed,
                            instruction = questionText,
                            rows
                        };

                        correctAnswer = "Zigzag lines traced.";
                        break;
                    }

                // =========================================================
                // 4. COMPLETE DRAWING PATTERNS
                // =========================================================
                case "COMPLETE_DROWING_PATTERN":
                    {
                        var patternTemplates = new List<(string Name, string[] Shapes)>
            {
                ("CIRCLE_SQUARE", new[] { "CIRCLE", "SQUARE" }),
                ("TRIANGLE_CIRCLE", new[] { "TRIANGLE", "CIRCLE" }),
                ("SQUARE_TRIANGLE", new[] { "SQUARE", "TRIANGLE" }),
                ("STAR_CIRCLE", new[] { "STAR", "CIRCLE" }),
                ("DIAMOND_SQUARE", new[] { "DIAMOND", "SQUARE" }),
                ("CIRCLE_TRIANGLE_SQUARE", new[] { "CIRCLE", "TRIANGLE", "SQUARE" }),
                ("STAR_TRIANGLE_CIRCLE", new[] { "STAR", "TRIANGLE", "CIRCLE" }),
                ("SQUARE_CIRCLE_DIAMOND", new[] { "SQUARE", "CIRCLE", "DIAMOND" }),
                ("TRIANGLE_STAR_SQUARE", new[] { "TRIANGLE", "STAR", "SQUARE" }),
                ("DIAMOND_CIRCLE_TRIANGLE", new[] { "DIAMOND", "CIRCLE", "TRIANGLE" }),
                ("STAR_SQUARE_CIRCLE", new[] { "STAR", "SQUARE", "CIRCLE" }),
                ("CIRCLE_DIAMOND_STAR", new[] { "CIRCLE", "DIAMOND", "STAR" })
            };

                        var selectedTemplates = patternTemplates
                            .OrderBy(_ => Random.Shared.Next())
                            .ToList();

                        var rows = new List<object>();
                        var missingAnswers = new List<string>();
                        var selectedPatternNames = new List<string>();

                        int patternCount = settings.PathCount;
                        int repeatCount = Math.Max(2, settings.PatternRepeatCount);

                        for (int rowIndex = 0; rowIndex < patternCount; rowIndex++)
                        {
                            var template = selectedTemplates[rowIndex % selectedTemplates.Count];

                            selectedPatternNames.Add(template.Name);

                            var items = new List<object>();
                            var fullSequence = new List<string>();

                            for (int i = 0; i < repeatCount; i++)
                            {
                                string shape = template.Shapes[i % template.Shapes.Length];
                                fullSequence.Add(shape);
                            }

                            // Ensure the worksheet contains at least one missing item.
                            int missingCount = Math.Min(
                                settings.PointCount,
                                Math.Max(1, fullSequence.Count - 1));

                            var missingPositions = Enumerable.Range(0, fullSequence.Count)
                                .OrderBy(_ => Random.Shared.Next())
                                .Take(missingCount)
                                .OrderBy(x => x)
                                .ToList();

                            for (int i = 0; i < fullSequence.Count; i++)
                            {
                                bool isMissing = missingPositions.Contains(i);

                                if (isMissing)
                                {
                                    missingAnswers.Add(
                                        $"R{rowIndex + 1}:{i + 1}={fullSequence[i]}");
                                }

                                items.Add(new
                                {
                                    position = i + 1,
                                    shape = isMissing ? null : fullSequence[i],
                                    isMissing,
                                    expectedShape = isMissing ? fullSequence[i] : null
                                });
                            }

                            rows.Add(new
                            {
                                rowNumber = rowIndex + 1,
                                patternName = template.Name,
                                patternShapes = template.Shapes,
                                items,
                                missingPositions,
                                showGuide = settings.ShowGuide,
                                complexity = settings.Complexity,
                                spacing = settings.Spacing
                            });
                        }

                        string combinationKey =
                            $"DRAWING:L{levelId}:D{actualDifficulty}:" +
                            string.Join("-", selectedPatternNames) +
                            ":" +
                            string.Join("-", missingAnswers);

                        if (!usedGameCombinations.Add(combinationKey))
                        {
                            // Regenerate using a different order of pattern templates.
                            selectedTemplates = patternTemplates
                                .OrderBy(_ => Random.Shared.Next())
                                .ToList();

                            selectedPatternNames.Clear();
                            rows.Clear();
                            missingAnswers.Clear();

                            for (int rowIndex = 0; rowIndex < patternCount; rowIndex++)
                            {
                                var template = selectedTemplates[rowIndex % selectedTemplates.Count];

                                selectedPatternNames.Add(template.Name);

                                var items = new List<object>();
                                var fullSequence = new List<string>();

                                for (int i = 0; i < repeatCount; i++)
                                {
                                    fullSequence.Add(
                                        template.Shapes[i % template.Shapes.Length]);
                                }

                                int missingCount = Math.Min(
                                    settings.PointCount,
                                    Math.Max(1, fullSequence.Count - 1));

                                var missingPositions = Enumerable.Range(0, fullSequence.Count)
                                    .OrderBy(_ => Random.Shared.Next())
                                    .Take(missingCount)
                                    .OrderBy(x => x)
                                    .ToList();

                                for (int i = 0; i < fullSequence.Count; i++)
                                {
                                    bool isMissing = missingPositions.Contains(i);

                                    if (isMissing)
                                    {
                                        missingAnswers.Add(
                                            $"R{rowIndex + 1}:{i + 1}={fullSequence[i]}");
                                    }

                                    items.Add(new
                                    {
                                        position = i + 1,
                                        shape = isMissing ? null : fullSequence[i],
                                        isMissing,
                                        expectedShape = isMissing ? fullSequence[i] : null
                                    });
                                }

                                rows.Add(new
                                {
                                    rowNumber = rowIndex + 1,
                                    patternName = template.Name,
                                    patternShapes = template.Shapes,
                                    items,
                                    missingPositions,
                                    showGuide = settings.ShowGuide,
                                    complexity = settings.Complexity,
                                    spacing = settings.Spacing
                                });
                            }

                            combinationKey =
                                $"DRAWING:L{levelId}:D{actualDifficulty}:" +
                                string.Join("-", selectedPatternNames) +
                                ":" +
                                string.Join("-", missingAnswers);

                            if (!usedGameCombinations.Add(combinationKey))
                            {
                                throw new InvalidOperationException(
                                    "Unable to generate a unique drawing-pattern worksheet combination.");
                            }
                        }

                        questionText = "Complete the missing shapes in each pattern.";

                        data = new
                        {
                            renderKey = "CompleteDrawingPatterns",
                            questionType = "completeDrawingPatterns",
                            levelId,
                            difficultyId = actualDifficulty,
                            pathCount = settings.PathCount,
                            complexity = settings.Complexity,
                            spacing = settings.Spacing,
                            pointCount = settings.PointCount,
                            patternRepeatCount = settings.PatternRepeatCount,
                            showGuide = settings.ShowGuide,
                            isMixed = settings.IsMixed,
                            instruction = questionText,
                            rows
                        };

                        correctAnswer = string.Join(",", missingAnswers);
                        break;
                    }

                // =========================================================
                // DEFAULT
                // =========================================================
                default:
                    throw new InvalidOperationException(
                        $"Unsupported Pre-Writing question type: {questionTypeCode}");
            }

            return CreateQuestion(questionNumber,questionTypeId,questionText,data,correctAnswer);
        }

        private GeneratedQuestion GenerateLetterFormationQuestion(int questionNumber,int questionTypeId,string questionTypeCode,int levelId,int difficultyId,HashSet<string> usedGameCombinations)
        {
            if (usedGameCombinations == null)
                throw new ArgumentNullException(nameof(usedGameCombinations));

            questionTypeCode = (questionTypeCode ?? string.Empty)
                .Trim()
                .ToUpperInvariant();

            int actualDifficulty = ResolveDifficulty(difficultyId);

            if (!WritingFundamentalsDifficultyConfig.DifficultySettings
                .TryGetValue(levelId, out var levelSettings) ||
                !levelSettings.TryGetValue(actualDifficulty, out var settings))
            {
                throw new InvalidOperationException(
                    $"Writing settings not found for Level {levelId}, Difficulty {actualDifficulty}.");
            }

            string questionText;
            object data;
            string correctAnswer;

            var alphabet = Enumerable.Range(0, 26)
                .Select(i => ((char)('a' + i)).ToString())
                .ToList();

            switch (questionTypeCode)
            {
                // =========================================================
                // 1. TRACE AND WRITE LETTERS
                // =========================================================
                case "TRACE_WRITE_LETTERS":
                    {
                        int letterCount = Math.Max(1, settings.TraceLetterCount);

                        string combinationPrefix =
                            $"TRACEWRITE:L{levelId}:D{actualDifficulty}";

                        var availableLetters = alphabet
                            .OrderBy(_ => Random.Shared.Next())
                            .ToList();

                        List<string> letters = null;
                        string combinationKey = null;

                        for (int attempt = 0; attempt < 100; attempt++)
                        {
                            letters = availableLetters
                                .OrderBy(_ => Random.Shared.Next())
                                .Take(Math.Min(letterCount, alphabet.Count))
                                .ToList();

                            combinationKey =
                                $"{combinationPrefix}:{string.Join("-", letters)}";

                            if (!usedGameCombinations.Contains(combinationKey))
                                break;

                            letters = null;
                        }

                        if (letters == null || combinationKey == null)
                        {
                            throw new InvalidOperationException(
                                "Unable to generate a unique trace-and-write-letter worksheet.");
                        }

                        usedGameCombinations.Add(combinationKey);

                        var rows = letters.Select((letter, index) => new
                        {
                            rowNumber = index + 1,
                            letter,
                            uppercaseLetter = letter.ToUpperInvariant(),
                            traceLetter = letter,
                            writeLetter = letter,
                            showTracingGuide = settings.ShowTracingGuide,
                            showLetterHint = settings.ShowLetterHint
                        }).ToList();

                        questionText = "Trace the letters and then write them yourself.";

                        data = new
                        {
                            renderKey = "TraceAndWriteLetters",
                            questionType = "traceAndWriteLetters",
                            levelId,
                            difficultyId = actualDifficulty,
                            letters,
                            rows,
                            showTracingGuide = settings.ShowTracingGuide,
                            showLetterHint = settings.ShowLetterHint,
                            instruction = questionText
                        };

                        correctAnswer = string.Join(",", letters);
                        break;
                    }

                // =========================================================
                // 2. CORRECT INCORRECTLY WRITTEN LETTERS
                // =========================================================
                case "CORRECT_THE_INCORRECTLY_WRITTEN_LETTER":
                    {
                        int letterCount = Math.Max(1, settings.CopyLetterCount);

                        string combinationPrefix =
                            $"CORRECTLETTER:L{levelId}:D{actualDifficulty}";

                        var letters = new List<string>();
                        string combinationKey = null;

                        for (int attempt = 0; attempt < 100; attempt++)
                        {
                            letters = alphabet
                                .OrderBy(_ => Random.Shared.Next())
                                .Take(Math.Min(letterCount, alphabet.Count))
                                .ToList();

                            combinationKey =
                                $"{combinationPrefix}:{string.Join("-", letters)}";

                            if (!usedGameCombinations.Contains(combinationKey))
                                break;

                            letters.Clear();
                        }

                        if (letters.Count == 0 || combinationKey == null)
                        {
                            throw new InvalidOperationException(
                                "Unable to generate a unique letter-correction worksheet.");
                        }

                        usedGameCombinations.Add(combinationKey);

                        var rows = letters.Select((letter, index) =>
                        {
                            // These presentation variants are intentionally used
                            // as incorrect letter-formation examples.
                            var incorrectStyles = new[]
                            {
                    "ROTATE_LEFT",
                    "ROTATE_RIGHT",
                    "MIRROR",
                    "TILT",
                    "STRETCH"
                };

                            string incorrectStyle = incorrectStyles[
                                Random.Shared.Next(incorrectStyles.Length)];

                            return new
                            {
                                rowNumber = index + 1,
                                correctLetter = letter,
                                incorrectLetter = letter,
                                incorrectStyle,
                                showLetterHint = settings.ShowLetterHint
                            };
                        }).ToList();

                        questionText =
                            "Look at the incorrectly written letters and write them correctly.";

                        data = new
                        {
                            renderKey = "CorrectIncorrectlyWrittenLetters",
                            questionType = "correctIncorrectlyWrittenLetters",
                            levelId,
                            difficultyId = actualDifficulty,
                            letters,
                            rows,
                            showLetterHint = settings.ShowLetterHint,
                            instruction = questionText
                        };

                        correctAnswer = string.Join(",", letters);
                        break;
                    }

                // =========================================================
                // 3. CHOOSE CORRECTLY FORMED LETTER
                // =========================================================
                case "CHOOSE_CORRECTLY_FORMED_LETTER":
                    {
                        int letterCount = Math.Max(1, settings.CopyLetterCount);

                        string combinationPrefix =
                            $"CHOOSELETTER:L{levelId}:D{actualDifficulty}";

                        var letters = new List<string>();
                        string combinationKey = null;

                        for (int attempt = 0; attempt < 100; attempt++)
                        {
                            letters = alphabet
                                .OrderBy(_ => Random.Shared.Next())
                                .Take(Math.Min(letterCount, alphabet.Count))
                                .ToList();

                            combinationKey =
                                $"{combinationPrefix}:{string.Join("-", letters)}";

                            if (!usedGameCombinations.Contains(combinationKey))
                                break;

                            letters.Clear();
                        }

                        if (letters.Count == 0 || combinationKey == null)
                        {
                            throw new InvalidOperationException(
                                "Unable to generate a unique correctly-formed-letter worksheet.");
                        }

                        usedGameCombinations.Add(combinationKey);

                        var rows = letters.Select((letter, index) =>
                        {
                            var styles = new[]
                            {
                    "ROTATE_LEFT",
                    "ROTATE_RIGHT",
                    "MIRROR",
                    "TILT",
                    "STRETCH"
                };

                            string correctStyle = "NORMAL";

                            var options = new List<object>
                {
                    new
                    {
                        letter,
                        style = correctStyle,
                        isCorrect = true
                    }
                };

                            // Select two different incorrect visual variations.
                            var incorrectStyles = styles
                                .OrderBy(_ => Random.Shared.Next())
                                .Take(2)
                                .ToList();

                            foreach (var style in incorrectStyles)
                            {
                                options.Add(new
                                {
                                    letter,
                                    style,
                                    isCorrect = false
                                });
                            }

                            var shuffledOptions = options
                                .OrderBy(_ => Random.Shared.Next())
                                .ToList();

                            int correctIndex = shuffledOptions.FindIndex(
                                option => (bool)option.GetType()
                                    .GetProperty("isCorrect")
                                    .GetValue(option));

                            return new
                            {
                                rowNumber = index + 1,
                                targetLetter = letter,
                                options = shuffledOptions,
                                correctOptionIndex = correctIndex,
                                showLetterHint = settings.ShowLetterHint
                            };
                        }).ToList();

                        questionText =
                            "Choose the correctly formed letter in each row.";

                        data = new
                        {
                            renderKey = "ChooseCorrectlyFormedLetter",
                            questionType = "chooseCorrectlyFormedLetter",
                            levelId,
                            difficultyId = actualDifficulty,
                            letters,
                            rows,
                            showLetterHint = settings.ShowLetterHint,
                            instruction = questionText
                        };

                        correctAnswer = string.Join(",", letters);
                        break;
                    }

                // =========================================================
                // 4. WRITE LETTERS ON HANDWRITING LINES
                // =========================================================
                case "WRITE_LETTERS_ON_HANDWRITING_LINES":
                    {
                        int letterCount = Math.Max(1, settings.CopyLetterCount);

                        string combinationPrefix =
                            $"HANDWRITING:L{levelId}:D{actualDifficulty}";

                        var letters = new List<string>();
                        string combinationKey = null;

                        for (int attempt = 0; attempt < 100; attempt++)
                        {
                            letters = alphabet
                                .OrderBy(_ => Random.Shared.Next())
                                .Take(Math.Min(letterCount, alphabet.Count))
                                .ToList();

                            combinationKey =
                                $"{combinationPrefix}:{string.Join("-", letters)}";

                            if (!usedGameCombinations.Contains(combinationKey))
                                break;

                            letters.Clear();
                        }

                        if (letters.Count == 0 || combinationKey == null)
                        {
                            throw new InvalidOperationException(
                                "Unable to generate a unique handwriting-lines worksheet.");
                        }

                        usedGameCombinations.Add(combinationKey);

                        var rows = letters.Select((letter, index) => new
                        {
                            rowNumber = index + 1,
                            letter,
                            uppercaseLetter = letter.ToUpperInvariant(),
                            showLetterHint = settings.ShowLetterHint
                        }).ToList();

                        questionText =
                            "Write each letter neatly on the handwriting lines.";

                        data = new
                        {
                            renderKey = "WriteLettersOnHandwritingLines",
                            questionType = "writeLettersOnHandwritingLines",
                            levelId,
                            difficultyId = actualDifficulty,
                            letters,
                            rows,
                            showLetterHint = settings.ShowLetterHint,
                            instruction = questionText
                        };

                        correctAnswer = string.Join(",", letters);
                        break;
                    }

                // =========================================================
                // DEFAULT
                // =========================================================
                default:
                    throw new InvalidOperationException(
                        $"Unsupported Letter Formation question type: {questionTypeCode}");
            }

            return CreateQuestion(
                questionNumber,
                questionTypeId,
                questionText,
                data,
                correctAnswer);
        }

        private GeneratedQuestion GenerateWordHandwritingQuestion(int questionNumber,int questionTypeId,string questionTypeCode,int levelId,int difficultyId,HashSet<string> usedGameCombinations)
        {
            if (usedGameCombinations == null)
                throw new ArgumentNullException(nameof(usedGameCombinations));

            questionTypeCode = (questionTypeCode ?? string.Empty)
                .Trim()
                .ToUpperInvariant();

            int actualDifficulty = ResolveDifficulty(difficultyId);

            if (!WordHandwritingDifficultyConfig.DifficultySettings
                .TryGetValue(levelId, out var levelSettings) ||
                !levelSettings.TryGetValue(actualDifficulty, out var settings))
            {
                throw new InvalidOperationException(
                    $"Word handwriting settings not found for Level {levelId}, Difficulty {actualDifficulty}.");
            }

            string questionText;
            object data;
            string correctAnswer;

            // Word bank by learning level.
            // These are reusable words, but each question avoids reusing
            // the same selected combination in usedGameCombinations.

            List<string> words = levelId switch
            {
                1 => new List<string>
        {
            "cat", "dog", "sun", "hat", "pen",
            "cup", "bag", "map", "bed", "pig",
            "box", "fox", "jam", "hen", "red",
            "bus", "run", "fun", "top", "leg",
            "fan", "car", "bat", "sit", "pot"
        },

                2 => new List<string>
        {
            "apple", "grape", "plant", "house", "smile",
            "water", "green", "happy", "train", "chair",
            "bread", "cloud", "light", "flower", "brush",
            "table", "dream", "river", "clock", "school",
            "crayon", "orange", "window", "friend", "rabbit"
        },

                3 => new List<string>
        {
            "garden", "animal", "planet", "basket", "market",
            "morning", "picture", "teacher", "rainbow", "pocket",
            "holiday", "kitchen", "library", "blanket", "dolphin",
            "journey", "forest", "chicken", "village", "station",
            "sunshine", "country", "diamond", "butterfly", "birthday"
        },

                4 => new List<string>
        {
            "beautiful", "adventure", "important", "wonderful", "favorite",
            "carefully", "remember", "discover", "elephant", "building",
            "tomorrow", "friendly", "creative", "sentence", "movement",
            "knowledge", "treasure", "complete", "surprise", "together",
            "practice", "exercise", "imagine", "celebrate", "character"
        },

                _ => throw new ArgumentException("Invalid learning level.")
            };

            // =========================================================
            // COPY WORDS NEATLY
            // =========================================================
            switch (questionTypeCode)
            {
                case "COPY_WORDS_NEATLY":
                    {
                        var selectedWords = new List<string>();

                        for (int i = 0; i < settings.WordCount; i++)
                        {
                            var availableWords = words
                                .Where(w => !selectedWords.Contains(w))
                                .ToList();

                            if (availableWords.Count == 0)
                                break;

                            selectedWords.Add(
                                availableWords[Random.Shared.Next(availableWords.Count)]);
                        }

                        string combinationKey =
                            $"COPY_WORDS:L{levelId}:D{actualDifficulty}:" +
                            string.Join("-", selectedWords);

                        if (!usedGameCombinations.Add(combinationKey))
                        {
                            selectedWords = words
                                .OrderBy(_ => Random.Shared.Next())
                                .Take(settings.WordCount)
                                .ToList();

                            combinationKey =
                                $"COPY_WORDS:L{levelId}:D{actualDifficulty}:" +
                                string.Join("-", selectedWords);

                            if (!usedGameCombinations.Add(combinationKey))
                            {
                                throw new InvalidOperationException(
                                    "Unable to generate a unique copy-words worksheet.");
                            }
                        }

                        questionText = "Copy each word neatly on the handwriting lines.";

                        data = new
                        {
                            renderKey = "CopyWordsNeatly",
                            questionType = "copyWordsNeatly",
                            levelId,
                            difficultyId = actualDifficulty,
                            words = selectedWords.Select(word => new
                            {
                                word,
                                referenceWord = word,
                                writingLines = 2,
                                showGuide = settings.ShowGuide
                            }).ToList(),
                            wordCount = selectedWords.Count,
                            showGuide = settings.ShowGuide,
                            isMixed = settings.IsMixed,
                            instruction = questionText
                        };

                        correctAnswer = string.Join(",", selectedWords);
                        break;
                    }

                // =========================================================
                // REWRITE MESSY WORDS NEATLY
                // =========================================================
                case "REWRITE_MESSY_WORDS_NEATLY":
                    {
                        var selectedWords = words
                            .OrderBy(_ => Random.Shared.Next())
                            .Take(settings.WordCount)
                            .ToList();

                        var messyWords = selectedWords.Select(word =>
                        {
                            // Create irregular visual spacing between letters.
                            string messyDisplay = string.Join(
                                "   ",
                                word.ToCharArray().Select(c => c.ToString()));

                            return new
                            {
                                word,
                                messyWord = messyDisplay,
                                correctWord = word,
                                writingLines = 2,
                                showGuide = settings.ShowGuide
                            };
                        }).ToList();

                        string combinationKey =
                            $"MESSY_WORDS:L{levelId}:D{actualDifficulty}:" +
                            string.Join("-", selectedWords);

                        if (!usedGameCombinations.Add(combinationKey))
                        {
                            selectedWords = words
                                .OrderBy(_ => Random.Shared.Next())
                                .Take(settings.WordCount)
                                .ToList();

                            combinationKey =
                                $"MESSY_WORDS:L{levelId}:D{actualDifficulty}:" +
                                string.Join("-", selectedWords);

                            if (!usedGameCombinations.Add(combinationKey))
                            {
                                throw new InvalidOperationException(
                                    "Unable to generate a unique messy-words worksheet.");
                            }

                            messyWords = selectedWords.Select(word =>
                            {
                                string messyDisplay = string.Join(
                                    "   ",
                                    word.ToCharArray().Select(c => c.ToString()));

                                return new
                                {
                                    word,
                                    messyWord = messyDisplay,
                                    correctWord = word,
                                    writingLines = 2,
                                    showGuide = settings.ShowGuide
                                };
                            }).ToList();
                        }

                        questionText = "Rewrite each word neatly with correct letter spacing.";

                        data = new
                        {
                            renderKey = "RewriteMessyWordsNeatly",
                            questionType = "rewriteMessyWordsNeatly",
                            levelId,
                            difficultyId = actualDifficulty,
                            words = messyWords,
                            wordCount = messyWords.Count,
                            showGuide = settings.ShowGuide,
                            isMixed = settings.IsMixed,
                            instruction = questionText
                        };

                        correctAnswer = string.Join(",", selectedWords);
                        break;
                    }

                // =========================================================
                // COMPLETE WORDS USING HANDWRITING LINES
                // =========================================================
                case "COMPLETE_WORDS_USING_HANDWRITING_LINES":
                    {
                        var selectedWords = words
                            .OrderBy(_ => Random.Shared.Next())
                            .Take(settings.WordCount)
                            .ToList();

                        var wordExercises = new List<object>();
                        var missingAnswers = new List<string>();

                        foreach (var word in selectedWords)
                        {
                            if (word.Length < 2)
                                continue;

                            int missingCount = Math.Min(
                                settings.MissingLetterCount,
                                word.Length - 1);

                            var positions = Enumerable.Range(0, word.Length)
                                .OrderBy(_ => Random.Shared.Next())
                                .Take(missingCount)
                                .OrderBy(x => x)
                                .ToList();

                            var displayedLetters = new List<string>();
                            var missingPositions = new List<int>();
                            var answers = new List<string>();

                            for (int i = 0; i < word.Length; i++)
                            {
                                if (positions.Contains(i))
                                {
                                    displayedLetters.Add("_");
                                    missingPositions.Add(i);
                                    answers.Add(word[i].ToString());
                                }
                                else
                                {
                                    displayedLetters.Add(word[i].ToString());
                                }
                            }

                            missingAnswers.Add(
                                $"{word}:{string.Join("", answers)}");

                            wordExercises.Add(new
                            {
                                word,
                                letters = displayedLetters,
                                missingPositions,
                                missingLetters = answers,
                                writingLines = 2,
                                showGuide = settings.ShowGuide
                            });
                        }

                        string combinationKey =
                            $"COMPLETE_WORDS:L{levelId}:D{actualDifficulty}:" +
                            string.Join("-", missingAnswers);

                        if (!usedGameCombinations.Add(combinationKey))
                        {
                            selectedWords = words
                                .OrderBy(_ => Random.Shared.Next())
                                .Take(settings.WordCount)
                                .ToList();

                            wordExercises.Clear();
                            missingAnswers.Clear();

                            foreach (var word in selectedWords)
                            {
                                if (word.Length < 2)
                                    continue;

                                int missingCount = Math.Min(
                                    settings.MissingLetterCount,
                                    word.Length - 1);

                                var positions = Enumerable.Range(0, word.Length)
                                    .OrderBy(_ => Random.Shared.Next())
                                    .Take(missingCount)
                                    .OrderBy(x => x)
                                    .ToList();

                                var displayedLetters = new List<string>();
                                var missingPositions = new List<int>();
                                var answers = new List<string>();

                                for (int i = 0; i < word.Length; i++)
                                {
                                    if (positions.Contains(i))
                                    {
                                        displayedLetters.Add("_");
                                        missingPositions.Add(i);
                                        answers.Add(word[i].ToString());
                                    }
                                    else
                                    {
                                        displayedLetters.Add(word[i].ToString());
                                    }
                                }

                                missingAnswers.Add(
                                    $"{word}:{string.Join("", answers)}");

                                wordExercises.Add(new
                                {
                                    word,
                                    letters = displayedLetters,
                                    missingPositions,
                                    missingLetters = answers,
                                    writingLines = 2,
                                    showGuide = settings.ShowGuide
                                });
                            }

                            combinationKey =
                                $"COMPLETE_WORDS:L{levelId}:D{actualDifficulty}:" +
                                string.Join("-", missingAnswers);

                            if (!usedGameCombinations.Add(combinationKey))
                            {
                                throw new InvalidOperationException(
                                    "Unable to generate a unique complete-words worksheet.");
                            }
                        }

                        questionText = "Complete each word and write it neatly.";

                        data = new
                        {
                            renderKey = "CompleteWordsUsingHandwritingLines",
                            questionType = "completeWordsUsingHandwritingLines",
                            levelId,
                            difficultyId = actualDifficulty,
                            words = wordExercises,
                            wordCount = wordExercises.Count,
                            showGuide = settings.ShowGuide,
                            isMixed = settings.IsMixed,
                            instruction = questionText
                        };

                        correctAnswer = string.Join(",", missingAnswers);
                        break;
                    }

                // =========================================================
                // MAINTAIN CORRECT LETTER SPACING
                // =========================================================
                case "MAINTAIN_CORRECT_LETTER_SPECING":
                    {
                        var selectedWords = words
                            .OrderBy(_ => Random.Shared.Next())
                            .Take(settings.WordCount)
                            .ToList();

                        var spacingExercises = selectedWords.Select(word =>
                        {
                            // Incorrectly spaced reference word.
                            string spacedWord = string.Join(
                                "  ",
                                word.ToCharArray().Select(c => c.ToString()));

                            return new
                            {
                                word,
                                spacedWord,
                                correctWord = word,
                                letters = word.ToCharArray()
                                    .Select(c => c.ToString())
                                    .ToList(),
                                writingLines = 2,
                                showGuide = settings.ShowGuide
                            };
                        }).ToList();

                        string combinationKey =
                            $"LETTER_SPACING:L{levelId}:D{actualDifficulty}:" +
                            string.Join("-", selectedWords);

                        if (!usedGameCombinations.Add(combinationKey))
                        {
                            selectedWords = words
                                .OrderBy(_ => Random.Shared.Next())
                                .Take(settings.WordCount)
                                .ToList();

                            combinationKey =
                                $"LETTER_SPACING:L{levelId}:D{actualDifficulty}:" +
                                string.Join("-", selectedWords);

                            if (!usedGameCombinations.Add(combinationKey))
                            {
                                throw new InvalidOperationException(
                                    "Unable to generate a unique letter-spacing worksheet.");
                            }

                            spacingExercises = selectedWords.Select(word =>
                            {
                                string spacedWord = string.Join(
                                    "  ",
                                    word.ToCharArray().Select(c => c.ToString()));

                                return new
                                {
                                    word,
                                    spacedWord,
                                    correctWord = word,
                                    letters = word.ToCharArray()
                                        .Select(c => c.ToString())
                                        .ToList(),
                                    writingLines = 2,
                                    showGuide = settings.ShowGuide
                                };
                            }).ToList();
                        }

                        questionText = "Write each word with even and correct letter spacing.";

                        data = new
                        {
                            renderKey = "MaintainCorrectLetterSpacing",
                            questionType = "maintainCorrectLetterSpacing",
                            levelId,
                            difficultyId = actualDifficulty,
                            words = spacingExercises,
                            wordCount = spacingExercises.Count,
                            showGuide = settings.ShowGuide,
                            isMixed = settings.IsMixed,
                            instruction = questionText
                        };

                        correctAnswer = string.Join(",", selectedWords);
                        break;
                    }

                // =========================================================
                // DEFAULT
                // =========================================================
                default:
                    throw new InvalidOperationException(
                        $"Unsupported Word Handwriting question type: {questionTypeCode}");
            }

            return CreateQuestion(
                questionNumber,
                questionTypeId,
                questionText,
                data,
                correctAnswer);
        }

    }
}
