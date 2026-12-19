using kids_app.Dto.Addition;
using kids_app.Dto.GenratedWorkSheet;
using kids_app.Models;
using kids_app.Services.Configurations;
using kids_app.Services.Configurations.Addition;
using kids_app.Services.Configurations.OddEven;
using Microsoft.Extensions.Options;
using Org.BouncyCastle.Asn1.Cmp;
using System.Configuration;
using System.Text.Json;
using static kids_app.Services.Configurations.OddEven.OddEvenDifficultyConfig.OddEvenContextDifficultyConfig;

namespace kids_app.Services
{
    public partial class Grade2WorksheetGenerationService
    {
        private GeneratedQuestion GenerateIdentifyOddEven(int questionNumber, int questionTypeId, int levelId, int difficultyId, string? visualStyleName, HashSet<string> usedGameCombinations)
        {
            if (usedGameCombinations == null)
            {
                throw new ArgumentNullException(nameof(usedGameCombinations));
            }
            var actualDifficulty = ResolveDifficulty(difficultyId);
            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, actualDifficulty);
            if (range.Min > range.Max)
            {
                throw new InvalidOperationException(
                    $"Invalid range {range.Min}-{range.Max} " +
                    $"for level {levelId}, difficulty {actualDifficulty}.");
            }
            var numbers = Enumerable.Range(range.Min, range.Max - range.Min + 1);

            int number = GetUnusedCandidate(numbers, "IDENTIFY_ODD_EVEN", number => number.ToString(), usedGameCombinations);


            string answer = number % 2 == 0 ? "Even" : "Odd";

            var data = new
            {
                questionType = "identifyOddEven",
                number,
                visualStyle = visualStyleName,
                options = new[]
               {
                    "Odd",
                    "Even"
                },

                selectionMode = "single"
            };

            return CreateQuestion(questionNumber, questionTypeId, "Look at the number. Is it odd or even?", data, answer);
        }
        private GeneratedQuestion GenerateCircleOdd(int questionNumber, int questionTypeId, int levelId, int difficultyId, HashSet<int> usedNumbers)
        {
            var actualDifficulty = ResolveDifficulty(difficultyId);
            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, actualDifficulty);
            const int count = 4;
            var numbers = GenerateNumbersWithRequiredParity(range.Min, range.Max, requireOdd: true, count, usedNumbers);
            int correct = numbers.First(x => x % 2 != 0);
            var data = new
            {
                questionType = "circleOdd",
                numbers,
                selectionMode = "single"
            };

            return CreateQuestion(questionNumber, questionTypeId, "Circle an odd number.", data, correct.ToString());
        }
        private GeneratedQuestion GenerateCircleEven(int questionNumber, int questionTypeId, int levelId, int difficultyId, HashSet<int> usedNumbers)
        {
            var actualDifficulty = ResolveDifficulty(difficultyId);
            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, actualDifficulty);

            const int count = 4;

            var numbers = GenerateNumbersWithRequiredParity(range.Min, range.Max, requireOdd: false, count, usedNumbers);

            int correct = numbers.First(x => x % 2 == 0);

            var data = new
            {
                questionType = "circleEven",
                numbers,
                selectionMode = "single"
            };

            return CreateQuestion(questionNumber, questionTypeId, "Circle an even number.", data, correct.ToString());
        }
        private GeneratedQuestion GenerateTrueFalse(int questionNumber, int questionTypeId, int levelId, int difficultyId, HashSet<int> usedNumbers)
        {
            var actualDifficulty = ResolveDifficulty(difficultyId);
            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, actualDifficulty);
            int number = GetUniqueNumber(range.Max, usedNumbers);

            bool numberIsEven = number % 2 == 0;

            bool statementIsEven = _random.Next(2) == 0;

            string statement = statementIsEven ? $"{number} is an even number." : $"{number} is an odd number.";

            bool correct = statementIsEven ? numberIsEven : !numberIsEven;

            var data = new
            {
                questionType = "trueFalse",

                number,

                statement,

                options = new[]
                {
                    "True",
                    "False"
                },

                selectionMode = "single"
            };

            return CreateQuestion(questionNumber, questionTypeId, "Is the statement true or false?", data, correct ? "True" : "False");
        }
        private GeneratedQuestion GenerateCountObjects(int questionNumber, int questionTypeId, int levelId, int difficultyId, List<string> visualIcons)
        {
            var actualDifficulty = ResolveDifficulty(difficultyId);
            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, actualDifficulty);
            int count = _random.Next(range.Min, range.Max + 1);
            string answer = count % 2 == 0 ? "Even" : "Odd";
            string icon = GetDatabaseVisualIcon(visualIcons, questionNumber);
            var icons = Enumerable.Repeat(icon, count).ToList();
            var data = new
            {
                questionType = "countObjects",
                count,
                icon,
                icons,
                options = new[]
                {
                    "Odd",
                    "Even"
                },

                selectionMode = "single"
            };

            return CreateQuestion(questionNumber, questionTypeId, "Count the objects. Is the number odd or even?", data, answer);
        }
        private GeneratedQuestion GenerateMatchOddEven(int questionNumber,int questionTypeId,int levelId,int difficultyId,HashSet<int> usedNumbers)
        {
            var actualDifficulty = ResolveDifficulty(difficultyId);

            var range = GetDifficultyRange(
                AdditionDifficultyConfig.ByGrade,
                levelId,
                actualDifficulty
            );

            const int count = 3;

            var availableOddNumbers = Enumerable
                .Range(range.Min, range.Max - range.Min + 1)
                .Where(number => number % 2 != 0)
                .ToList();

            var availableEvenNumbers = Enumerable
                .Range(range.Min, range.Max - range.Min + 1)
                .Where(number => number % 2 == 0)
                .ToList();

            if (availableOddNumbers.Count < count ||
                availableEvenNumbers.Count < count)
            {
                throw new InvalidOperationException(
                    $"Range {range.Min}-{range.Max} does not contain " +
                    $"enough odd and even numbers. Required: {count} of each."
                );
            }

            Shuffle(availableOddNumbers);
            Shuffle(availableEvenNumbers);

            var oddNumbers = availableOddNumbers.Take(count).ToList();
            var evenNumbers = availableEvenNumbers.Take(count).ToList();

            var pairs = oddNumbers.Select(number => new NumberAnswerDto
            {
                Number = number,
                Answer = "Odd"
            })
            .Concat(evenNumbers.Select(number => new NumberAnswerDto
            {
                Number = number,
                Answer = "Even"
            }))
            .ToList();

            Shuffle(pairs);

            var answers = pairs.ToDictionary(
                item => item.Number.ToString(),
                item => item.Answer
            );

            var data = new
            {
                questionType = "matchOddEven",
                pairs,
                options = new[]
                {
            "Odd",
            "Even"
        },
                selectionMode = "single"
            };

            return CreateQuestion(
                questionNumber,
                questionTypeId,
                "Match each number with Odd or Even.",
                data,
                JsonSerializer.Serialize(answers)
            );
        }
        private GeneratedQuestion GenerateSorting(int questionNumber, int questionTypeId, int levelId, int difficultyId, HashSet<int> usedNumbers)
        {
            if (usedNumbers == null)
            {
                throw new ArgumentNullException(nameof(usedNumbers));
            }

            int actualDifficulty = ResolveDifficulty(difficultyId);

            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, actualDifficulty);

            if (range.Min > range.Max)
            {
                throw new InvalidOperationException(
                    $"Invalid sorting range {range.Min}-{range.Max} " +
                    $"for level {levelId}, difficulty {actualDifficulty}.");
            }

            int numberCount =
                actualDifficulty switch
                {
                    1 => 4,
                    2 => 5,
                    3 => 6,
                    _ => 6
                };

            var availableNumbers = Enumerable.Range(range.Min, range.Max - range.Min + 1).Where(number => !usedNumbers.Contains(number)).ToList();

            if (availableNumbers.Count < numberCount)
            {
                availableNumbers =
                    Enumerable.Range(range.Min, range.Max - range.Min + 1).ToList();
            }

            if (availableNumbers.Count < numberCount)
            {
                throw new InvalidOperationException(
                    $"Not enough numbers are available for sorting " +
                    $"in range {range.Min}-{range.Max}. " +
                    $"Required: {numberCount}, " +
                    $"Available: {availableNumbers.Count}.");
            }

            Shuffle(availableNumbers);

            var numbers = availableNumbers.Take(numberCount).ToList();

            foreach (var number in numbers)
            {
                usedNumbers.Add(number);
            }

            var answer = numbers.OrderBy(number => number).ToList();

            var data = new
            {
                questionType = "sorting",
                numbers,
                direction = "ascending",
                options = new[]
               {
                   "Smallest to Largest"
               },
                selectionMode = "single",
                answerType = "number-array"
            };

            return CreateQuestion(questionNumber, questionTypeId, "Sort the numbers from smallest to largest.", data, JsonSerializer.Serialize(answer));
        }
        private GeneratedQuestion GeneratePattern(int questionNumber, int questionTypeId, int difficultyId, string? visualStyleName, List<string> visualIcons)
        {
            if (visualIcons.Count == 0 || visualIcons == null)
            {
                throw new ArgumentNullException(nameof(visualIcons));
            }
            List<string> icons = visualIcons.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
            if (icons.Count < 2)
            {
                throw new InvalidOperationException(
                    $"At least 2 unique VisualStyleItems are required " +
                    $"for visual style '{visualStyleName}'.");
            }
            Shuffle(icons);
            string firstIcon = icons[0];
            string secondIcon = icons[1];

            var pattern = new List<string> { firstIcon, secondIcon, firstIcon, secondIcon, "?" };
            var options = new List<string> { firstIcon, secondIcon };
            var data = new
            {
                questionType = "pattern",

                visualStyle = visualStyleName,
                pattern,
                icons = pattern,

                missingIndex = 4,
                options,
                selectionMode = "single",
                answertype = "option"
            };

            return CreateQuestion(questionNumber, questionTypeId, "Complete the pattern.", data, firstIcon);
        }
        private GeneratedQuestion GenerateMissingNumber(int questionNumber, int questionTypeId, int levelId, int difficultyId, HashSet<int> usedNumbers)
        {
            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, difficultyId); // why var not int
            int step = _random.Next(1, 4);
            int maxStart = range.Max - (4 * step);

            if (maxStart < 1)
            {
                step = 1;
                maxStart = range.Max - 4;
            }

            if (maxStart < 1)
            {
                throw new InvalidOperationException("Difficulty range is too small for a missing-number sequence.");
            }

            int start = _random.Next(1, maxStart + 1);

            var sequence = Enumerable.Range(0, 5).Select(i => start + i * step).ToList();

            int missingIndex = _random.Next(sequence.Count);

            int answer = sequence[missingIndex];

            sequence[missingIndex] = -1;

            foreach (var number in sequence)
            {
                if (number > 0)
                {
                    usedNumbers.Add(number);
                }
            }


            var options = new HashSet<int> { answer };
            if (answer + step <= range.Max)
            {
                options.Add(answer + step);
            }
            if (answer - step >= 1)
            {
                options.Add(answer - step);
            }
            if (answer + (2 * step) <= range.Max)
            {
                options.Add(answer + (2 * step));
            }
            int attempts = 0;
            int maxAttempts = 100;

            while (options.Count < 4 && attempts < maxAttempts)
            {
                attempts++;

                int candidate = _random.Next(1, range.Max + 1);

                if (!options.Contains(candidate))
                {
                    options.Add(candidate);
                }
            }
            var optionList = options.ToList();

            Shuffle(optionList);

            var data = new
            {
                questionType = "missingNumber",
                numbers = sequence,
                missingIndex,
                options,
                selectionMode = "single"
            };

            return CreateQuestion(questionNumber, questionTypeId, "Find the missing number.", data, answer.ToString());
        }
        private GeneratedQuestion GenerateReasoning(int questionNumber, int questionTypeId, int levelId, int difficultyId, HashSet<int> usedNumbers)
        {
            var actualDifficulty = ResolveDifficulty(difficultyId);
            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, actualDifficulty);

            int number = GetUniqueNumber(range.Max, usedNumbers);

            bool canDivide = number % 2 == 0;

            string questionText = $"Riya has {number} pencils. " + "Can she divide them equally into two groups?";

            string answer = canDivide ? "Yes" : "No";

            var data = new
            {
                questionType = "reasoning",
                number,
                options = new[]
               {
                   "Yes",
                   "No"
               },
                selectionMode = "single"
            };

            return CreateQuestion(questionNumber, questionTypeId, questionText, data, answer);
        }
        private GeneratedQuestion GenerateShapeCornerParity(int questionNumber,int questionTypeId,int levelId,int difficultyId,HashSet<string> usedGameCombinations)
        {
            if (levelId != 3)
            {
                throw new InvalidOperationException(
                    "Shape Corner Parity is currently supported for Grade 2 only.");
            }

            var range = GetDifficultyRange(
                OddEvenDifficultyConfig.ShapeCornerParityByLevel,
                levelId,
                difficultyId);

            var shapes = new List<ShapeDefinition>
    {
        new() { Name = "Triangle", ShapeType = "triangle", Corners = 3 },
        new() { Name = "Square", ShapeType = "square", Corners = 4 },
        new() { Name = "Rectangle", ShapeType = "rectangle", Corners = 4 },
        new() { Name = "Pentagon", ShapeType = "pentagon", Corners = 5 },
        new() { Name = "Hexagon", ShapeType = "hexagon", Corners = 6 }
    };

            var candidates = new List<ShapeCornerCandidate>();

            for (int count = range.Min; count <= range.Max; count++)
            {
                var combinations = GenerateShapeCombinations(shapes, count);

                foreach (var combination in combinations)
                {
                    int totalCorners = combination.Sum(x => x.Corners);

                    string uniqueKey =
                        $"ODD_EVEN_SHAPE_CORNER_PARITY:L{levelId}:D{difficultyId}:" +
                        string.Join("-", combination.Select(x => x.ShapeType));

                    candidates.Add(new ShapeCornerCandidate
                    {
                        Shapes = combination,
                        TotalCorners = totalCorners,
                        UniqueKey = uniqueKey
                    });
                }
            }

            var available = candidates
                .Where(x => !usedGameCombinations.Contains(x.UniqueKey))
                .ToList();

            if (available.Count == 0)
            {
                throw new InvalidOperationException(
                    "No unused Shape Corner Parity combinations remain for this difficulty.");
            }

            var selected = available[_random.Next(available.Count)];

            usedGameCombinations.Add(selected.UniqueKey);

            string answer =
                selected.TotalCorners % 2 == 0 ? "Even" : "Odd";

            // Send shape information to the frontend.
            // The frontend will draw the shapes using CSS.
            var shapeData = selected.Shapes.Select(shape => new
            {
                name = shape.Name,
                shapeType = shape.ShapeType
            }).ToArray();

            string questionText =
                "Count all the corners of the shapes. Is the total number of corners odd or even?";

            var data = new
            {
                renderKey = "OddEvenLittleObjectWithParity",
                questionType = "ODD_EVEN_SHAPE_CORNER_PARITY",
                title = "Shape Corner Parity",
                shapes = shapeData,
                shapeCount = shapeData.Length,
                options = new[]
                {
            "Odd",
            "Even"
        },
                answerMode = "choice",
                answerType = "parity"
            };

            return CreateQuestion(
                questionNumber,
                questionTypeId,
                questionText,
                data,
                answer);
        }



        private GeneratedQuestion GenerateOddEvenWithRuleChecker(
            int questionNumber,
            QuestionType questionType,
            int levelId,
            int difficultyId,
            HashSet<string> usedGameCombinations)
        {
            if (questionType == null)
                throw new ArgumentNullException(nameof(questionType));

            if (usedGameCombinations == null)
                throw new ArgumentNullException(nameof(usedGameCombinations));

            if (levelId != OddEvenWithRuleCheckerConfig.Grade2LevelId)
            {
                throw new InvalidOperationException(
                    "OddEvenWithRuleChecker supports Grade 2 only.");
            }

            int actualDifficulty = ResolveDifficulty(difficultyId);

            if (actualDifficulty < 1 || actualDifficulty > 4)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(difficultyId),
                    "Difficulty must resolve to a value between 1 and 4.");
            }

            string code = questionType.Code?
                .Trim()
                .ToUpperInvariant() ?? string.Empty;

            var rangeConfig = code switch
            {
                "ODD_EVEN_RULE_VALIDATION" =>
                    OddEvenWithRuleCheckerConfig.RuleValidationByLevel,

                "ODD_EVEN_OPERATION_TABLE" =>
                    OddEvenWithRuleCheckerConfig.OperationTableByLevel,

                "ODD_EVEN_CONSECUTIVE_PAIR_REASONING" =>
                    OddEvenWithRuleCheckerConfig.ConsecutivePairByLevel,

                "ODD_EVEN_SAME_PARITY_PAIR" =>
                    OddEvenWithRuleCheckerConfig.SameParityPairByLevel,

                _ => throw new ArgumentException(
                    $"Unsupported Odd/Even question code: {code}")
            };

            var range = GetDifficultyRange(
                rangeConfig,
                levelId,
                actualDifficulty);

            if (range.Min < 1 || range.Min > range.Max)
            {
                throw new InvalidOperationException(
                    $"Invalid number range: {range.Min}-{range.Max}");
            }

            const int maxAttempts = 500;

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                GeneratedQuestion generated;

                switch (code)
                {
                    // ------------------------------------------------
                    // 242 - ODD EVEN RULE VALIDATION
                    // ------------------------------------------------
                    case "ODD_EVEN_RULE_VALIDATION":
                        {
                            int a = _random.Next(range.Min, range.Max + 1);
                            int b = _random.Next(range.Min, range.Max + 1);

                            bool makeCorrect = _random.Next(2) == 0;

                            string[] correctRules =
                            {
                    "Adding two even numbers gives an even number.",
                    "Adding two odd numbers gives an even number.",
                    "Adding an odd and an even number gives an odd number.",
                    "Subtracting two even numbers gives an even number.",
                    "Subtracting two odd numbers gives an even number."
                };

                            string[] incorrectRules =
                            {
                    "Adding two even numbers gives an odd number.",
                    "Adding two odd numbers gives an odd number.",
                    "Adding an odd and an even number gives an even number.",
                    "Subtracting two even numbers gives an odd number.",
                    "Subtracting two odd numbers gives an odd number."
                };

                            string rule = makeCorrect
                                ? correctRules[_random.Next(correctRules.Length)]
                                : incorrectRules[_random.Next(incorrectRules.Length)];

                            var data = new
                            {
                                renderKey = "OddEvenWithRuleChecker",
                                questionType = code,
                                title = "Odd/Even Rule Checker",
                                numberA = a,
                                numberB = b,
                                rule,
                                options = new[] { "True", "False" },
                                answerMode = "choice",
                                answerType = "boolean"
                            };

                            generated = CreateQuestion(
                                questionNumber,
                                questionType.QuestionTypeId,
                                "Read the odd and even rule. Is it correct?",
                                data,
                                makeCorrect ? "True" : "False");

                            break;
                        }

                    // ------------------------------------------------
                    // 243 - COMPLETE THE PARITY OPERATION TABLE
                    // ------------------------------------------------
                    case "ODD_EVEN_OPERATION_TABLE":
                        {
                            int a = _random.Next(range.Min, range.Max + 1);
                            int b = _random.Next(range.Min, range.Max + 1);

                            string operation = _random.Next(2) == 0 ? "+" : "-";

                            if (operation == "-" && b > a)
                            {
                                (a, b) = (b, a);
                            }

                            int result = operation == "+"
                                ? a + b
                                : a - b;

                            string answer = result % 2 == 0
                                ? "Even"
                                : "Odd";

                            var rows = new[]
                            {
                    new
                    {
                        numberA = a,
                        numberB = b,
                        operation,
                        resultParity = "?",
                        isMissing = true
                    }
                };

                            var data = new
                            {
                                renderKey = "OddEvenWithRuleChecker",
                                questionType = code,
                                title = "Complete the Parity Operation Table",
                                columns = new[]
                                {
                        "Number A",
                        "Number B",
                        "Operation",
                        "Parity"
                    },
                                rows,
                                options = new[] { "Odd", "Even" },
                                answerMode = "choice",
                                answerType = "parity"
                            };

                            generated = CreateQuestion(
                                questionNumber,
                                questionType.QuestionTypeId,
                                "Complete the table. Is the result odd or even?",
                                data,
                                answer);

                            break;
                        }

                    // ------------------------------------------------
                    // 244 - CONSECUTIVE NUMBER PAIR CHALLENGE
                    // ------------------------------------------------
                    case "ODD_EVEN_CONSECUTIVE_PAIR_REASONING":
                        {
                            if (range.Max <= range.Min)
                            {
                                throw new InvalidOperationException(
                                    "Consecutive pair range must contain at least two numbers.");
                            }

                            int first = _random.Next(
                                range.Min,
                                range.Max);

                            int second = first + 1;

                            string oddNumber = first % 2 != 0
                                ? first.ToString()
                                : second.ToString();

                            var data = new
                            {
                                renderKey = "OddEvenWithRuleChecker",
                                questionType = code,
                                title = "Consecutive Number Pair Challenge",
                                firstNumber = first,
                                secondNumber = second,
                                statement = "Which number is odd?",
                                options = new[]
                                {
                        first.ToString(),
                        second.ToString()
                    },
                                answerMode = "choice",
                                answerType = "number"
                            };

                            generated = CreateQuestion(
                                questionNumber,
                                questionType.QuestionTypeId,
                                "Look at the consecutive numbers. Select the odd number.",
                                data,
                                oddNumber);

                            break;
                        }

                    // ------------------------------------------------
                    // 245 - SAME PARITY PAIR FINDER
                    // ------------------------------------------------
                    case "ODD_EVEN_SAME_PARITY_PAIR":
                        {
                            if (range.Max - range.Min < 2)
                            {
                                throw new InvalidOperationException(
                                    "Same parity pair requires at least three candidate numbers.");
                            }

                            // Find two different odd numbers.
                            int odd1 = 0;
                            int odd2 = 0;
                            int even = 0;

                            var oddNumbers = new List<int>();

                            for (int number = range.Min; number <= range.Max; number++)
                            {
                                if (number % 2 != 0)
                                    oddNumbers.Add(number);
                            }

                            var evenNumbers = new List<int>();

                            for (int number = range.Min; number <= range.Max; number++)
                            {
                                if (number % 2 == 0)
                                    evenNumbers.Add(number);
                            }

                            if (oddNumbers.Count < 2 || evenNumbers.Count < 1)
                            {
                                throw new InvalidOperationException(
                                    "Range must contain at least two odd numbers and one even number.");
                            }

                            odd1 = oddNumbers[_random.Next(oddNumbers.Count)];

                            var remainingOddNumbers = oddNumbers
                                .Where(x => x != odd1)
                                .ToList();

                            odd2 = remainingOddNumbers[
                                _random.Next(remainingOddNumbers.Count)];

                            even = evenNumbers[
                                _random.Next(evenNumbers.Count)];

                            var numbers = new List<int>
                {
                    odd1,
                    odd2,
                    even
                };

                            Shuffle(numbers);

                            var data = new
                            {
                                renderKey = "OddEvenWithRuleChecker",
                                questionType = code,
                                title = "Same-Parity Pair Finder",
                                numbers,
                                selectionMode = "multiple",
                                answerMode = "multiple",
                                answerType = "number-array",
                                minSelections = 2,
                                maxSelections = 2
                            };

                            var answer = new[]
                            {
                    odd1.ToString(),
                    odd2.ToString()
                };

                            generated = CreateQuestion(
                                questionNumber,
                                questionType.QuestionTypeId,
                                "Select the two numbers that have the same parity.",
                                data,
                                JsonSerializer.Serialize(answer));

                            break;
                        }

                    default:
                        throw new ArgumentException(
                            $"Unsupported Odd/Even question code: {code}");
                }

                string uniqueKey =
                    $"{code}:L{levelId}:D{actualDifficulty}:" +
                    generated.QuestionDataJson;

                if (usedGameCombinations.Add(uniqueKey))
                    return generated;
            }

            throw new InvalidOperationException(
                $"Unable to generate a unique question for {code} " +
                $"at difficulty {actualDifficulty}.");
        }

        // -------------------------------------------------------
        // HELPERS
        // -------------------------------------------------------

        }
    }
