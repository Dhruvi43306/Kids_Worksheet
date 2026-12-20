using kids_app.Models;
using kids_app.Services.Configurations;
using kids_app.Services.Configurations.Addition;
using System.Text.Json;

namespace kids_app.Services
{
    public partial class EarlyLevelWorksheetGenerationService
    {
        private GeneratedQuestion GenerateSubtractionWithObjects(int questionNumber, int questionTypeId, int levelId, int difficultyId, QuestionType questionType, List<string> visualIcons, HashSet<string> usedGameCombinations)
        {
            if (questionType == null)
            {
                throw new ArgumentNullException(nameof(questionType));
            }

            if (usedGameCombinations == null)
            {
                throw new ArgumentNullException(nameof(usedGameCombinations));
            }

            int actualDifficulty = ResolveDifficulty(difficultyId);
            var range = GetDifficultyRange(SubtractionDifficultyConfig.ByGrade, levelId, actualDifficulty);
            string code = questionType.Code?.Trim().ToUpperInvariant() ?? string.Empty;
            string icon = GetDatabaseVisualIcon(visualIcons, questionNumber);
            var combinations = GenerateUniqueGameCombinations(firstMin: range.Min, firstMax: range.Max, secondMin: range.Min, secondMax: range.Max, difficultyId: actualDifficulty,
            isvalid: (difficulty, first, second) =>
            {
                int difference = first - second;

                return first > second && difference > 0;
            });
            var item = GetUnusedCandidate(combinations, "SUBTRACTION_OBJECTS", x => $"{x.first}:{x.second}", usedGameCombinations);
            int firstNumber = item.first;

            int secondNumber = item.second;

            int difference = firstNumber - secondNumber;

            var firstGroup = Enumerable.Repeat(icon, firstNumber).ToList();
            var removedGroup = Enumerable.Repeat(icon, secondNumber).ToList();
            var remainingGroup = Enumerable.Repeat(icon, difference).ToList();

            object data;
            string questionText;
            string answer;

            switch (code)
            {
                case "OBJECT_SUBTRACTION_RESULT":

                    questionText =
                        "Take away the objects and find how many are left.";

                    answer =
                        difference.ToString();

                    data = new
                    {
                        questionType = "objectSubtractionResult",
                        icon,
                        firstGroup,
                        removedGroup,
                        remainingGroup,

                        firstCount = firstNumber,
                        removedCount = secondNumber,
                        remainingCount = difference,

                        operatorSymbol = "-",

                        equation =
                            $"{firstNumber} - {secondNumber} = ?",

                        selectionMode = "input",
                        answerType = "number"
                    };
                    break;
                case "OBJECT_SUBTRACTION_MISSING_TAKEAWAY":

                    questionText =
                        "How many objects were taken away?";

                    answer =
                        secondNumber.ToString();

                    data = new
                    {
                        questionType = "objectSubtractionMissingTakeaway",

                        icon,

                        firstGroup,
                        remainingGroup,

                        firstCount = firstNumber,
                        remainingCount = difference,

                        operatorSymbol = "-",

                        equation =
                            $"{firstNumber} - ? = {difference}",

                        selectionMode = "input",
                        answerType = "number"
                    };

                    break;

                case "OBJECT_SUBTRACTION_MISSING_START":

                    questionText =
                        "How many objects were there at the start?";

                    answer =
                        firstNumber.ToString();

                    data = new
                    {
                        questionType = "objectSubtractionMissingStart",

                        icon,

                        removedGroup,
                        remainingGroup,

                        removedCount = secondNumber,
                        remainingCount = difference,

                        operatorSymbol = "-",

                        equation =
                            $"? - {secondNumber} = {difference}",

                        selectionMode = "input",
                        answerType = "number"
                    };

                    break;
                case "OBJECT_GROUP_DIFFERENCE":

                    questionText =
                        "Compare the two groups. How many more objects are in the first group?";

                    answer =
                        difference.ToString();

                    data = new
                    {
                        questionType = "objectGroupDifference",

                        icon,

                        firstGroup,
                        secondGroup = removedGroup,

                        firstCount = firstNumber,
                        secondCount = secondNumber,

                        difference,

                        operatorSymbol = "-",

                        equation =
                            $"{firstNumber} - {secondNumber} = ?",

                        selectionMode = "input",
                        answerType = "number"
                    };
                    break;
                case "OBJECT_SUBTRACTION_EQUALIZE":

                    questionText =
                        "How many objects should be removed from the larger group to make both groups equal?";

                    answer =
                        difference.ToString();

                    data = new
                    {
                        questionType = "objectSubtractionEqualize",

                        icon,

                        firstGroup,
                        secondGroup = removedGroup,

                        firstCount = firstNumber,
                        secondCount = secondNumber,

                        targetCount = secondNumber,
                        removeCount = difference,

                        equation =
                            $"{firstNumber} - ? = {secondNumber}",

                        selectionMode = "input",
                        answerType = "number"
                    };
                    break;
                case "OBJECT_SUBTRACTION_CHOOSE_RESULT":

                    questionText = "Take away the objects. Choose the group that shows how many are left.";

                    answer = difference.ToString();

                    var options = new HashSet<int> { difference };

                    int attempts = 0;

                    while (options.Count < 4 && attempts < 100)
                    {
                        attempts++;

                        int candidate = _random.Next(range.Min, range.Max + 1);

                        options.Add(candidate);
                    }
                    var optionList = options.ToList();

                    Shuffle(optionList);

                    var optionGroups = optionList
                            .Select(option => new
                            {
                                value = option,
                                objects = Enumerable
                                        .Repeat(icon, option)
                                        .ToList()
                            })
                            .ToList();

                    data = new
                    {
                        questionType = "objectSubtractionChooseResult",

                        icon,

                        firstGroup,
                        removedGroup,
                        firstCount = firstNumber,
                        removedCount = secondNumber,

                        equation = $"{firstNumber} - {secondNumber} = ?",

                        options = optionGroups,

                        selectionMode = "single",
                        answerType = "number"
                    };

                    break;
                default:
                    throw new ArgumentException($"Unsupported subtraction object question type: {code}");

            }

            return CreateQuestion(questionNumber, questionTypeId, questionText, data, answer);
        }
        private GeneratedQuestion GenerateSubtractionNumberLine(int questionNumber, int questionTypeId, int levelId, int difficultyId, QuestionType questionType, HashSet<string> usedGameCombinations)
        {
            if (questionType == null)
            {
                throw new ArgumentNullException(nameof(questionType));
            }

            if (usedGameCombinations == null)
            {
                throw new ArgumentNullException(nameof(usedGameCombinations));
            }

            int actualDifficulty = ResolveDifficulty(difficultyId);
            var range = GetDifficultyRange(SubtractionDifficultyConfig.ByGrade, levelId, actualDifficulty);
            string code = questionType.Code?.Trim().ToUpperInvariant() ?? string.Empty;
            int min = range.Min;
            int max = range.Max;
            object data;
            string questionText;
            string answer;

            List<(int first, int second, int total)>? subtractionCombinations = null;

            if (code == "NUMBER_LINE_WRONG_LANDING" ||
                code == "NUMBER_LINE_MISSING_START" ||
                code == "NUMBER_LINE_MISSING_JUMPS" ||
                code == "NUMBER_LINE_FIND_DISTANCE")
            {
                subtractionCombinations =
                    GenerateUniqueGameCombinations(
                        firstMin: min,
                        firstMax: max,
                        secondMin: min,
                        secondMax: max,
                        difficultyId,
                        isvalid: (difficulty, first, second) =>
                        {
                            return first > second;
                        });
            }
            switch (code)
            {

                case "NUMBER_LINE_WRONG_LANDING":
                    {
                        var selected = GetUnusedCandidate(subtractionCombinations!, "SUBTRACTION_NUMBER_LINE_WRONG_LANDING", x => $"{x.first}:{x.second}", usedGameCombinations);

                        int startNumber = selected.first;
                        int endNumber = selected.second;
                        int backwardSteps = startNumber - endNumber;
                        var optionValues = Enumerable.Range(min, max - min + 1).Where(x => x != endNumber).ToList();
                        Shuffle(optionValues);
                        var options = new List<int> { endNumber };
                        options.AddRange(optionValues.Take(3));
                        Shuffle(options);

                        questionText =
                            $"Start at {startNumber} and move backward " +
                            $"{backwardSteps} steps. Which point is the correct landing point?";

                        answer = endNumber.ToString();
                        data = new
                        {
                            questionType = code,
                            numberLine = new
                            {
                                min,
                                max
                            },
                            startNumber,
                            backwardSteps,
                            endNumber,
                            options = options.Select(value => new { value, isCorrect = value == endNumber }).ToList(),
                            direction = "backward",
                            selectionMode = "single",
                            answerType = "number"
                        };

                        break;
                    }

                case "NUMBER_LINE_MISSING_START":
                    {
                        var selected =
                            GetUnusedCandidate(
                                subtractionCombinations!,
                                "SUBTRACTION_NUMBER_LINE_MISSING_START",
                                x => $"{x.first}:{x.second}",
                                usedGameCombinations);

                        int startNumber = selected.first;
                        int endNumber = selected.second;

                        int backwardSteps =
                            startNumber - endNumber;

                        questionText =
                            $"Find the starting number. Move backward " +
                            $"{backwardSteps} steps to land on {endNumber}.";

                        answer =
                            startNumber.ToString();

                        data = new
                        {
                            questionType = code,
                            numberLine = new
                            {
                                min,
                                max
                            },

                            startNumber = (int?)null,

                            endNumber,

                            backwardSteps,

                            direction = "backward",

                            equation = $"? - {backwardSteps} = {endNumber}",

                            selectionMode = "input",

                            answerType = "number"
                        };

                        break;
                    }


                case "NUMBER_LINE_MISSING_JUMPS":
                    {
                        var selected = GetUnusedCandidate(
                                subtractionCombinations!,
                                "SUBTRACTION_NUMBER_LINE_MISSING_JUMPS",
                                x => $"{x.first}:{x.second}",
                                usedGameCombinations);

                        int startNumber = selected.first;
                        int endNumber = selected.second;

                        int backwardSteps = startNumber - endNumber;

                        questionText =
                            $"Start at {startNumber}. How many steps backward " +
                            $"will take you to {endNumber}?";

                        answer = backwardSteps.ToString();
                        data = new
                        {
                            questionType = code,

                            numberLine = new
                            {
                                min,
                                max
                            },

                            startNumber,

                            endNumber,

                            backwardSteps = (int?)null,

                            direction = "backward",

                            equation = $"{startNumber} - ? = {endNumber}",

                            selectionMode = "input",

                            answerType = "number"
                        };

                        break;
                    }
                case "NUMBER_LINE_FIND_DISTANCE":
                    {
                        var selected =
                            GetUnusedCandidate(
                                subtractionCombinations!,
                                "SUBTRACTION_NUMBER_LINE_FIND_DISTANCE",
                                x => $"{x.first}:{x.second}",
                                usedGameCombinations);

                        int startNumber = selected.first;
                        int endNumber = selected.second;

                        int distance = startNumber - endNumber;

                        questionText =
                            "How many steps backward are there " +
                            $"from {startNumber} to {endNumber}?";

                        answer =
                            distance.ToString();

                        data = new
                        {
                            questionType = code,
                            numberLine = new
                            {
                                min,
                                max
                            },

                            startNumber,
                            endNumber,
                            distance,

                            direction = "backward",

                            selectionMode = "input",
                            answerType = "number"
                        };

                        break;
                    }
                case "NUMBER_LINE_SUBTRACTION_SEQUENCE":
                    {
                        var jumpCombinations = GenerateUniqueGameCombinations(
                                firstMin: 1,
                                firstMax: Math.Min(5, max),
                                secondMin: 1,
                                secondMax: Math.Min(5, max),
                                difficultyId,
                                isvalid: (difficulty, first, second) =>
                                {
                                    return first + second <= (max - min);
                                });
                        var sequenceCandidates = jumpCombinations.SelectMany(jump => Enumerable
                           .Range(min + jump.total, max - (min + jump.total) + 1)
                           .Select(start => new
                           {
                               start,
                               firstJump = jump.first,
                               secondJump = jump.second,
                               intermediate = start - jump.first,
                               finalNumber = start - jump.total
                           })).ToList();
                        var selected = GetUnusedCandidate(
                                           sequenceCandidates,
                                           "SUBTRACTION_NUMBER_LINE_SEQUENCE",
                                           x => $"{x.start}:{x.firstJump}:{x.secondJump}",
                                           usedGameCombinations);

                        int startNumber = selected.start;
                        int firstJump = selected.firstJump;
                        int intermediate = selected.intermediate;
                        int secondJump = selected.secondJump;
                        int finalNumber = selected.finalNumber;

                        questionText =
                            $"Start at {startNumber}. Move backward " +
                            $"{firstJump} steps, then move backward " +
                            $"{secondJump} steps. Where do you finish?";
                        answer = finalNumber.ToString();

                        data = new
                        {
                            questionType = code,

                            numberLine = new
                            {
                                min,
                                max
                            },

                            startNumber,
                            firstJump,
                            intermediate,
                            secondJump,
                            finalNumber,

                            jumps = new[]
                            {
                    new
                    {
                        start = startNumber,
                        end = intermediate,
                        size = firstJump,
                        direction = "backward"
                    }, new
                    {
                        start = intermediate,
                        end = finalNumber,
                        size = secondJump,
                        direction = "backward"
                    }
                },

                            equation = $"{startNumber} - {firstJump} - {secondJump} = ?",

                            selectionMode = "input",
                            answerType = "number"
                        };

                        break;
                    }
                default:
                    throw new ArgumentException($"Unsupported subtraction number-line question type: {code}");

            }
            return CreateQuestion(questionNumber, questionTypeId, questionText, data, answer);

        }
        private GeneratedQuestion GenerateSubtractionFactFamily(int questionNumber, int questionTypeId, int levelId, int difficultyId, QuestionType questionType, HashSet<string> usedGameCombinations)
        {
            if (questionType == null)
            {
                throw new ArgumentNullException(nameof(questionType));
            }

            if (usedGameCombinations == null)
            {
                throw new ArgumentNullException(nameof(usedGameCombinations));
            }

            string code = questionType.Code?.Trim().ToUpperInvariant() ?? string.Empty;

            if (code != "FACT_FAMILY_CHOOSE_CORRECT" &&
                code != "FACT_FAMILY_ODD_ONE_OUT" &&
                code != "FACT_FAMILY_TRUE_FALSE" &&
                code != "FACT_FAMILY_MISSING_EQUATION")
            {
                throw new ArgumentException(
                    $"Unsupported subtraction fact-family question type: {code}");
            }

            DifficultyRange range = GetDifficultyRange(SubtractionDifficultyConfig.ByGrade, levelId, difficultyId);

            int min = range.Min;
            int max = range.Max;

            if (min >= max)
            {
                throw new InvalidOperationException($"Invalid subtraction fact-family range {min}-{max}.");
            }


            var familyCombinations = GenerateUniqueGameCombinations(firstMin: 1, firstMax: max, secondMin: 1, secondMax: max, difficultyId,
                    isvalid: (difficulty, first, second) =>
                    {
                        int total = first + second;

                        return first > 0 &&
                               second > 0 &&
                               first != second &&
                               total >= min &&
                               total <= max;
                    });

            var selectedFamily = GetUnusedCandidate(familyCombinations, "SUBTRACTION_FACT_FAMILY", x =>
                        $"{Math.Min(x.first, x.second)}:" +
                        $"{Math.Max(x.first, x.second)}", usedGameCombinations);

            int smaller = Math.Min(selectedFamily.first, selectedFamily.second);

            int larger = Math.Max(selectedFamily.first, selectedFamily.second);

            int whole = selectedFamily.total;

            var validEquations = new List<string>{
            $"{smaller} + {larger} = {whole}",
            $"{larger} + {smaller} = {whole}",
            $"{whole} - {larger} = {smaller}",
            $"{whole} - {smaller} = {larger}"
           };

            string questionText;
            string answer;
            object data;

            switch (code)
            {

                case "FACT_FAMILY_CHOOSE_CORRECT":
                    {

                        int incorrectResult = smaller == 1 ? smaller + 1 : smaller - 1;


                        var correctOption = new List<string>{
                    $"{smaller} + {larger} = {whole}",
                    $"{larger} + {smaller} = {whole}",
                    $"{whole} - {larger} = {smaller}",
                    $"{whole} - {smaller} = {larger}"
                    };

                        var wrongOption1 = new List<string>{
                    $"{smaller} + {larger} = {incorrectResult}",
                    $"{larger} + {smaller} = {whole}",
                    $"{whole} - {larger} = {smaller}",
                    $"{whole} - {smaller} = {larger}"
                     };

                        var wrongOption2 = new List<string>{
                    $"{smaller} + {larger} = {whole}",
                    $"{larger} + {smaller} = {whole}",
                    $"{whole} - {larger} = {incorrectResult}",
                    $"{whole} - {smaller} = {larger}"
                     };

                        var wrongOption3 = new List<string>{
                    $"{smaller} + {larger} = {whole}",
                    $"{larger} - {smaller} = {whole}",
                    $"{whole} - {larger} = {smaller}",
                    $"{whole} - {smaller} = {larger}"
                      };

                        var options = new List<(List<string> equations, bool isCorrect)>
                        {
                            (correctOption, true),
                            (wrongOption1, false),
                            (wrongOption2, false),
                            (wrongOption3, false)
                        };


                        foreach (var option in options)
                        {
                            Shuffle(option.equations);
                        }

                        Shuffle(options);


                        var shuffledOptions = options
                                .Select((x, index) => new
                                {
                                    label = ((char)('A' + index)).ToString(),

                                    equations = x.equations,

                                    isCorrect = x.isCorrect
                                })
                                .ToList();

                        string correctLabel = shuffledOptions
                                .First(x => x.isCorrect)
                                .label;

                        questionText = "Which group of equations shows a correct fact family?";

                        answer = correctLabel;


                        data = new
                        {
                            questionType = code,
                            numbers =
                              new
                              {
                                  whole,
                                  larger,
                                  smaller
                              },
                            options = shuffledOptions,
                            selectionMode = "single",
                            answerType = "option"
                        };

                        break;
                    }

                case "FACT_FAMILY_ODD_ONE_OUT":
                    {
                        int incorrectResult = smaller == 1 ? smaller + 1 : smaller - 1;

                        var options = new List<(string label, string equation, bool isCorrect)>
                            {
                    (
                        "A",
                        $"{whole} - {larger} = {smaller}",
                        true
                    ),

                    (
                        "B",
                        $"{whole} - {smaller} = {larger}",
                        true
                    ),

                    (
                        "C",
                        $"{smaller} + {larger} = {whole}",
                        true
                    ),

                    (
                        "D",
                        $"{whole} - {larger} = {incorrectResult}",
                        false
                    )
                            };

                        Shuffle(options);

                        string correctLabel = options
                                .First(x => !x.isCorrect)
                                .label;

                        questionText = "Which equation does NOT belong to the fact family?";

                        answer = correctLabel;

                        data = new
                        {
                            questionType = code,
                            numbers = new
                            {
                                whole,
                                larger,
                                smaller
                            },
                            options = options
                                   .Select(x => new
                                   {
                                       label = x.label,
                                       equation = x.equation,
                                       isCorrect = x.isCorrect
                                   })
                                   .ToList(),
                            selectionMode = "single",
                            answerType = "option"
                        };

                        break;
                    }

                case "FACT_FAMILY_TRUE_FALSE":
                    {
                        bool statementIsCorrect = _random.Next(2) == 0;

                        string statement;

                        if (statementIsCorrect)
                        {
                            statement = validEquations[_random.Next(validEquations.Count)];
                        }
                        else
                        {
                            int incorrectResult = smaller == 1 ? smaller + 1 : smaller - 1;

                            var invalidEquations = new List<string> {
                        $"{whole} - {larger} = {incorrectResult}",
                        $"{whole} - {smaller} = {incorrectResult}",
                        $"{smaller} + {larger} = {incorrectResult}"
                         };

                            statement = invalidEquations[_random.Next(invalidEquations.Count)];
                        }

                        questionText = "Is this equation part of the correct fact family?";

                        answer = statementIsCorrect ? "True" : "False";

                        data = new
                        {
                            questionType = code,
                            numbers =
                               new
                               {
                                   whole,
                                   larger,
                                   smaller
                               },
                            statement,
                            options = new[]
                           {
                               "True",
                               "False"
                           },
                            statementIsCorrect,
                            selectionMode = "single",
                            answerType = "option"
                        };

                        break;
                    }

                case "FACT_FAMILY_MISSING_EQUATION":
                    {
                        var equations = new[] {
                    new
                    {
                       position = 1,
                       equation = $"{larger} + {smaller} = {whole}",
                       isMissing = false,
                       answer = (int?)null
                    },

                    new
                    {
                       position = 2,
                       equation = $"{whole} - {larger} = ?",
                       isMissing = true,
                       answer = (int?)smaller
                    },

                    new
                    {
                       position = 3,
                       equation =$"? - {smaller} = {larger}",
                       isMissing = true,
                       answer = (int?)whole
                    }
                 };

                        var missingAnswers = new[] { smaller, whole };

                        questionText = "Complete the missing numbers in the fact family.";

                        answer = JsonSerializer.Serialize(missingAnswers);

                        data = new
                        {
                            questionType = code,
                            numbers =
                               new
                               {
                                   whole,
                                   larger,
                                   smaller
                               },
                            equations,
                            missingAnswers,
                            selectionMode = "input",
                            answerType = "number-array"
                        };

                        break;
                    }


                default:
                    throw new ArgumentException(
                        $"Unsupported subtraction fact-family question type: {code}");
            }


            return CreateQuestion(questionNumber, questionTypeId, questionText, data, answer);
        }
        private GeneratedQuestion GenerateSubtractionActionQuestion(int questionNumber, int questionTypeId, int levelId, int difficultyId, QuestionType questionType, List<string> visualIcons, HashSet<string> usedGameCombinations)
        {
            if (questionType == null)
            {
                throw new ArgumentNullException(nameof(questionType));
            }

            if (visualIcons == null)
            {
                throw new ArgumentNullException(nameof(visualIcons));
            }

            if (usedGameCombinations == null)
            {
                throw new ArgumentNullException(nameof(usedGameCombinations));
            }

            string code = questionType.Code?.Trim().ToUpperInvariant() ?? string.Empty;

            if (code != "CROSS_OUT_OBJECTS" &&
                code != "DRAW_AND_CROSS_OUT" &&
                code != "CHOOSE_TAKE_AWAY" &&
                code != "MISSING_NUMBER_SUBTRACTION")
            {
                throw new ArgumentException(
                    $"Unsupported subtraction action question type: {code}");
            }

            DifficultyRange range = GetDifficultyRange(SubtractionDifficultyConfig.ByGrade, levelId, difficultyId);

            int min = range.Min;
            int max = range.Max;

            if (min > max)
            {
                throw new InvalidOperationException($"Invalid subtraction range {min}-{max}.");
            }

            string icon = GetDatabaseVisualIcon(visualIcons, questionNumber);


            var combinations = GenerateUniqueGameCombinations(
                    firstMin: min,
                    firstMax: max,
                    secondMin: min,
                    secondMax: max,
                    difficultyId,
                    isvalid: (difficulty, first, second) =>
                    {
                        int remaining = first - second;

                        return first > second &&
                               remaining > 0 &&
                               first <= max;
                    });

            var selected = GetUnusedCandidate(combinations, $"SUBTRACTION_ACTION_{code}", x => $"{x.first}:{x.second}", usedGameCombinations);

            int startCount = selected.first;

            int takeAwayCount = selected.second;

            int remainingCount = startCount - takeAwayCount;

            var objects = Enumerable.Repeat(icon, startCount).ToList();

            string questionText;
            string answer;
            object data;
            switch (code)
            {
                case "CROSS_OUT_OBJECTS":
                    {
                        questionText = $"There are {startCount} objects. " + $"Cross out {takeAwayCount} objects. " + "How many are left?";

                        answer = remainingCount.ToString();

                        data = new
                        {
                            questionType = code,
                            icon,
                            objects,
                            startCount,
                            crossOutCount = takeAwayCount,
                            remainingCount,
                            equation = $"{startCount} - {takeAwayCount} = ?",
                            interaction = "crossOut",
                            selectionMode = "input",
                            answerType = "number"
                        };

                        break;
                    }

                case "DRAW_AND_CROSS_OUT":
                    {
                        questionText =
                            $"There are {startCount} objects. " +
                            $"Draw a line through {takeAwayCount} objects. " +
                            "How many are left?";

                        answer = remainingCount.ToString();

                        data = new
                        {
                            questionType = code,
                            icon,
                            objects,
                            startCount,
                            crossOutCount = takeAwayCount,
                            remainingCount,
                            equation = $"{startCount} - {takeAwayCount} = ?",
                            interaction = "drawCrossOut",
                            allowDrawing = true,
                            drawingType = "crossOut",
                            selectionMode = "draw",
                            answerType = "number"
                        };

                        break;
                    }

                case "CHOOSE_TAKE_AWAY":
                    {
                        if (startCount < 5)
                        {
                            throw new InvalidOperationException("Choose-take-away question requires at least 5 starting objects.");
                        }

                        int targetCount = remainingCount;

                        int correctTakeAway = startCount - targetCount;

                        var possibleOptions = Enumerable.Range(1, startCount - 1).Where(value => value != correctTakeAway).ToList();

                        Shuffle(possibleOptions);

                        var optionValues = new List<int> { correctTakeAway };

                        optionValues.AddRange(possibleOptions.Take(3));

                        Shuffle(optionValues);

                        var options = optionValues.Select(value => new
                        {
                            value,

                            objects = Enumerable.Repeat(icon, value).ToList(),

                            isCorrect = value == correctTakeAway
                        })
                                .ToList();

                        questionText =
                            $"There are {startCount} objects. " +
                            $"We want {targetCount} objects left. " +
                            "Which should we take away?";

                        answer =
                            correctTakeAway.ToString();

                        data = new
                        {
                            questionType = code,
                            icon,
                            objects,
                            startCount,
                            targetCount,
                            takeAwayCount = correctTakeAway,
                            options,
                            equation = $"{startCount} - ? = {targetCount}",
                            selectionMode = "single",
                            answerType = "option"
                        };

                        break;
                    }

                case "MISSING_NUMBER_SUBTRACTION":
                    {
                        bool missingTakeAway = _random.Next(2) == 0;

                        if (missingTakeAway)
                        {
                            questionText = "Find the missing number in the subtraction.";

                            answer = takeAwayCount.ToString();

                            data = new
                            {
                                questionType = code,
                                icon,
                                objects,
                                startCount,
                                takeAwayCount = (int?)null,
                                remainingCount,
                                missingPosition = "takeAway",
                                equation = $"{startCount} - ? = {remainingCount}",
                                selectionMode = "input",
                                answerType = "number"
                            };
                        }
                        else
                        {
                            questionText =
                                "Find the missing starting number.";

                            answer = startCount.ToString();

                            data = new
                            {
                                questionType = code,
                                icon,
                                objects = Enumerable.Repeat(icon, remainingCount).ToList(),
                                startCount = (int?)null,
                                takeAwayCount,
                                remainingCount,
                                missingPosition = "start",
                                equation = $"? - {takeAwayCount} = {remainingCount}",
                                selectionMode = "input",
                                answerType = "number"
                            };
                        }

                        break;
                    }

                default:
                    throw new ArgumentException($"Unsupported subtraction action question type: {code}");
            }

            return CreateQuestion(questionNumber, questionTypeId, questionText, data, answer);
        }
        private GeneratedQuestion GenerateSubtractionWithNumbers(int questionNumber, int questionTypeId, int levelId, int difficultyId, QuestionType questionType, HashSet<string> usedGameCombinations)
        {
            if (questionType == null)
            {
                throw new ArgumentNullException(nameof(questionType));
            }

            if (usedGameCombinations == null)
            {
                throw new ArgumentNullException(nameof(usedGameCombinations));
            }
            string code = questionType.Code?.Trim().ToUpperInvariant() ?? string.Empty;

            if (code != "NUMBER_SUBTRACTION_RESULT" &&
                code != "NUMBER_SUBTRACTION_MISSING_TAKEAWAY" &&
                code != "NUMBER_SUBTRACTION_MISSING_START" &&
                code != "NUMBER_SUBTRACTION_CHOOSE_RESULT")
            {
                throw new ArgumentException($"Unsupported subtraction question type: {code}");
            }


            DifficultyRange range = GetDifficultyRange(SubtractionDifficultyConfig.ByGrade, levelId, difficultyId);
            int min = range.Min;
            int max = range.Max;
            if (min < 1 || min >= max)
            {
                throw new InvalidOperationException($"Invalid subtraction range {min}-{max} " + $"for level {levelId}.");
            }
            var candidates = new List<(int first, int second, int difference)>();
            for (int first = min; first <= max; first++)
            {
                for (int second = min; second < first; second++)
                {
                    if (!CanSubtractWithoutBorrowing(first, second))
                    {
                        continue;
                    }
                    int candidateDifference = first - second;
                    candidates.Add((first, second, candidateDifference));
                }
            }
            if (candidates.Count == 0)
            {
                throw new InvalidOperationException(
                    $"No valid subtraction combinations are available " +
                    $"for level {levelId}, range {min}-{max}, " +
                    "without borrowing.");
            }
            var selected = GetUnusedCandidate(candidates, $"SUBTRACTION_WITH_NUMBERS_{code}", x => $"{x.first}:{x.second}", usedGameCombinations);
            int firstNumber = selected.first;
            int secondNumber = selected.second;
            int difference = selected.difference;

            string questionText;
            string answer;
            object data;

            switch (code)
            {
                case "NUMBER_SUBTRACTION_RESULT":
                    {
                        questionText = $"Subtract {secondNumber} from {firstNumber}. " + "What is the difference?";

                        answer = difference.ToString();

                        data = new
                        {
                            questionType = code,
                            firstNumber,
                            secondNumber,
                            difference = selected.difference,
                            operatorSymbol = "-",
                            equation = $"{firstNumber} - {secondNumber} = ?",
                            selectionMode = "input",
                            answerType = "number"
                        };
                        break;
                    }
                case "NUMBER_SUBTRACTION_MISSING_START":
                    {
                        questionText = "Find the missing starting number.";

                        answer = firstNumber.ToString();

                        data = new
                        {
                            questionType = code,
                            firstNumber = (int?)null,
                            secondNumber,
                            difference,
                            missingPosition = "start",
                            operatorSymbol = "-",
                            equation = $"? - {secondNumber} = {difference}",
                            selectionMode = "input",
                            answerType = "number"
                        };
                        break;
                    }
                case "NUMBER_SUBTRACTION_MISSING_TAKEAWAY":
                    {
                        questionText = "Find the missing number being subtracted.";

                        answer = secondNumber.ToString();

                        data = new
                        {
                            questionType = code,
                            firstNumber,
                            secondNumber = (int?)null,
                            difference,
                            missingPosition = "takeAway",
                            operatorSymbol = "-",
                            equation = $"{firstNumber} - ? = {difference}",
                            selectionMode = "input",
                            answerType = "number"
                        };
                        break;
                    }
                case "NUMBER_SUBTRACTION_CHOOSE_RESULT":
                    {
                        var distractors = Enumerable.Range(min, max - min + 1).Where(value => value != difference).ToList();
                        Shuffle(distractors);
                        var options = new List<int> { difference };
                        options.AddRange(distractors.Take(3));
                        Shuffle(options);

                        questionText = $"Solve {firstNumber} - {secondNumber}. " + "Choose the correct difference.";

                        answer = difference.ToString();

                        data = new
                        {
                            questionType = code,
                            firstNumber,
                            secondNumber,
                            difference,
                            operatorSymbol = "-",
                            equation = $"{firstNumber} - {secondNumber} = ?",
                            options,
                            selectionMode = "single",
                            answerType = "option"
                        };
                        break;
                    }
                default:
                    throw new ArgumentException($"Unsupported subtraction question type: {code}");
            }
            return CreateQuestion(questionNumber, questionTypeId, questionText, data, answer);
        }
        private GeneratedQuestion GenerateCountdownLoopTrack(int questionNumber,int questionTypeId,string code,int levelId,int difficultyId,HashSet<string> usedGameCombinations)
        {
            if (usedGameCombinations == null)
            {
                throw new ArgumentNullException(nameof(usedGameCombinations));
            }

           
            int actualDifficulty = ResolveDifficulty(difficultyId);

            if (!SubtractionDifficultyConfig.ByGrade.TryGetValue(levelId,out var difficultyRanges))
            {
                throw new InvalidOperationException($"Subtraction difficulty configuration not found " +$"for level {levelId}.");
            }

            if (actualDifficulty < 1 || actualDifficulty > difficultyRanges.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(difficultyId),difficultyId,$"Resolved difficulty {actualDifficulty} is not configured " +$"for level {levelId}.");
            }

            var range = difficultyRanges[actualDifficulty - 1];

            var (minSteps, maxSteps) = actualDifficulty switch
            {
                1 => (3, 6),
                2 => (4, 8),
                3 => (5, 10),

                _ => throw new ArgumentOutOfRangeException(
                    nameof(actualDifficulty))
            };

            for (int attempt = 0; attempt < 500; attempt++)
            {
                int startNumber = _random.Next(range.Min,range.Max + 1);

                int maxAllowedSteps = Math.Min(maxSteps,startNumber);

                if (maxAllowedSteps < minSteps)
                {
                    continue;
                }

                int stepsBack = _random.Next(minSteps,maxAllowedSteps + 1);

                int landingNumber = startNumber - stepsBack;

                var trackNumbers = Enumerable
                    .Range(0, stepsBack + 1)
                    .Select(i => startNumber - i)
                    .ToList();

                string combinationKey =
                    $"{code}:{startNumber}:{stepsBack}:{landingNumber}";

                if (usedGameCombinations.Contains(combinationKey))
                {
                    continue;
                }

                string questionText;
                object data;
                string answer = landingNumber.ToString();

                switch (code)
                {

                    case "BROKEN_FUSE_COUNTDOWN_TRACK":
                        {
                            int breakPosition = stepsBack;

                            var displayedTrackNumbers = trackNumbers
                                .Select((number, index) =>
                                    index == breakPosition
                                        ? (int?)null
                                        : number)
                                .ToList();

                            questionText =
                                $"The countdown fuse starts at {startNumber}. " +
                                $"It counts backward {stepsBack} places. " +
                                "Which number completes the broken fuse track?";

                            data = new
                            {
                                brokenFuseCountdownTrack = new
                                {
                                    startNumber,
                                    trackNumbers = displayedTrackNumbers,
                                    breakMarker = breakPosition,
                                    trackStyle = "broken-fuse",
                                    equation = $"{startNumber} - {stepsBack} = ?"
                                }
                            };

                            break;
                        }

                    case "DUAL_EXIT_COUNTDOWN_SPLIT":
                        {
                            int decoyExit = landingNumber == 0
                                ? landingNumber + 1
                                : landingNumber - 1;

                            bool correctOnA = _random.Next(0, 2) == 0;

                            int branchA = correctOnA
                                ? landingNumber
                                : decoyExit;

                            int branchB = correctOnA
                                ? decoyExit
                                : landingNumber;

                            questionText =
                                $"A vehicle starts at {startNumber} and moves " +
                                $"{stepsBack} places backward. " +
                                "Which exit shows the correct landing number?";

                            data = new
                            {
                                dualExitCountdownSplit = new
                                {
                                    startNumber,
                                    branchA,
                                    branchB,
                                    trackStyle = "dual-exit",
                                    equation = $"{startNumber} - {stepsBack} = ?"
                                }
                            };

                            break;
                        }


                    case "TARGET_LANDMARK_BRAKING_TRACK":
                        {
                            questionText =
                                $"A racing car starts at {startNumber}. " +
                                $"It brakes and moves backward {stepsBack} places. " +
                                "Which landmark will it reach?";

                            data = new
                            {
                                targetLandmarkBrakingTrack = new
                                {
                                    startNumber,
                                    targetLandmark = landingNumber,
                                    footprints = trackNumbers,
                                    trackStyle = "landmark-braking",
                                    equation = $"{startNumber} - {stepsBack} = ?"
                                }
                            };

                            break;
                        }

                    case "LOOP_DE_LOOP_PORTAL_WARP":
                        {
                            questionText =
                                $"Enter the portal at {startNumber}. " +
                                $"Travel backward {stepsBack} positions. " +
                                "Which number is on the landing pad?";

                            data = new
                            {
                                loopDeLoopPortalWarp = new
                                {
                                    trackNumbers,
                                    portalEntry = startNumber,
                                    backwardSlots = stepsBack,
                                    landingPad = landingNumber,
                                    portalStyle = "loop-portal",
                                    equation = $"{startNumber} - {stepsBack} = ?"
                                }
                            };

                            break;
                        }

                    default:
                        throw new ArgumentException(
                            $"Unsupported countdown question type: {code}",
                            nameof(code));
                }
                if (!usedGameCombinations.Add(combinationKey))
                {
                    continue;
                }

                return CreateQuestion(questionNumber,questionTypeId,questionText,data,answer);
            }

            throw new InvalidOperationException(
                $"Could not generate a unique question for {code}. " +
                "The available combinations may be exhausted.");
        }



    }
}
