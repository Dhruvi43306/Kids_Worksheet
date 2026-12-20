using Google.Protobuf.WellKnownTypes;
using kids_app.Dto.Addition;
using kids_app.Migrations;
using kids_app.Models;
using kids_app.Services.Configurations.Addition;
using System.Text.Json;
using ZstdSharp.Unsafe;
using static Mysqlx.Notice.Warning.Types;

namespace kids_app.Services
{
    public partial class EarlyLevelWorksheetGenerationService
    {
        private readonly HashSet<int> _usedMatchObjectAnswers = new();

        private GeneratedQuestion GenerateHowManyAltogether(int questionNumber, int questionTypeId, int levelId, int difficultyId, List<string> visualIcons)
        {
            var actualDifficulty = ResolveDifficulty(difficultyId);
            var values = GenrateAdditionValues(levelId, actualDifficulty);
            var visual = CreateAdditionVisual(visualIcons, questionNumber, values.first, values.second);

            var data = new
            {
                QuestionType = "howManyAltogether",
                visualType = visual.VisualType,
                firstGroup = visual.FirstGroup,
                secondGroup = visual.SecondGroup,
                selectionMode = "input"
            };
            return CreateQuestion(questionNumber, questionTypeId, "How many objects are there altogether?", data, values.total.ToString());

        }
        private GeneratedQuestion GenerateAdditionOptions(int questionNumber, int questionTypeId, int levelId, int difficultyId, List<string> visualIcon)
        {
            var values = GenrateAdditionValues(levelId, difficultyId);
            var visual = CreateAdditionVisual(visualIcon, questionNumber, values.first, values.second);

            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, difficultyId);
            var options = CreateAdditionOptions(values.total, range.Max);
            var data = new
            {
                QuestionType = "countAndAddChoose",
                visualType = visual.VisualType,
                firstGroup = visual.FirstGroup,
                secondGroup = visual.SecondGroup,
                firstcount = values.first,
                secondcount = values.second,
                operatorSymbol = "+",
                options = options,
                selectionMode = "single"
            };

            Console.WriteLine($"Options: {string.Join(", ", options)}");
            return CreateQuestion(questionNumber, questionTypeId, $"Count the objects and choose the correct answer.", data, values.total.ToString());

        }
        private GeneratedQuestion GenerateMatchObjectsNumber(int questionNumber, int questionTypeId,int levelId, int difficultyId, List<string> visualIcons)
        {
            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, difficultyId);
            int count;
            do
            {
                count = _random.Next(range.Min, range.Max + 1);
            }
            while (_usedMatchObjectAnswers.Contains(count));

            _usedMatchObjectAnswers.Add(count);
            var visual = CreateAdditionVisual(visualIcons, questionNumber, count, 0);
            var options = CreateAdditionOptions(count, range.Max);
            var data = new
            {
                QuestionType = "matchObjectsNumber",
                firstGroup = visual.FirstGroup,
                count,
                options,
                selectionMode = "input"
            };
            return CreateQuestion(questionNumber, questionTypeId, $"How many objects are there?", data, count.ToString());
        }
        private GeneratedQuestion GenerateCompleteAdditionSentence(int questionNumber, int questionTypeId, int levelId, int difficultyId, List<string> visualIcons)
        {
            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, difficultyId);
            var values = GenrateAdditionValues(levelId, difficultyId);

            int total = values.total;
            int knowncount = values.first;
            int missingcount = values.second;
            string icon = GetDatabaseVisualIcon(visualIcons, questionNumber);
            var objects = Enumerable.Repeat(icon, total).ToList();
            var data = new
            {
                questionType = "completeAdditionSentence",
                knowncount,
                totalcount = total,
                missingcount,
                objects,
                operatorSymbol = "+",
                selectionMode = "color",
                sentence = $"{knowncount} + ___ = {total}"
            };
            return CreateQuestion(questionNumber, questionTypeId, $"Color the remaining objects and complete the addition sentence.", data, missingcount.ToString());

        }
        private GeneratedQuestion GenratedNumberLineAddition(int questionNumber, int questionTypeId, int difficultyId)
        {
            var values = GenrateNumberLineAdditionValues();
            int first = values.first;
            int second = values.second;
            int total = values.total;

            int actualDifficulty = difficultyId == 4 ? _random.Next(1, 4) : difficultyId;

            string questionText;
            string answer;
            string questionMode;
            switch (actualDifficulty)
            {
                case 1:
                    questionMode = "findTotal";
                    questionText = $"{first} + {second} = ___________";
                    answer = total.ToString();
                    break;
                case 2:
                    questionMode = "findStart";
                    questionText = $"________ + {second} = {total}";
                    answer = first.ToString();
                    break;
                case 3:
                    questionMode = "findHops";
                    questionText = $"{first} + ____________ = {total}";
                    answer = second.ToString();
                    break;
                default:
                    questionMode = "findTotal";
                    questionText = $"{first} + {second} = ___________";
                    answer = total.ToString();
                    break;
            }
            bool isExampleQuestion = questionNumber == 1;
            var data = new
            {
                questionType = "numberLineAddition",
                numberLine = new
                {
                    min = 1,
                    max = 10
                },
                firstNumber = first,
                secondNumber = second,
                total,
                questionMode = questionMode,
                showPath = isExampleQuestion,
                allowDrawing = !isExampleQuestion,
                drawingType = "hops",
                selectionMode = "input",
                answerType = "number"
            };
            string question;

            if (isExampleQuestion)
            {
                question =
                    "Look at the example path and solve the addition.";
            }
            else
            {
                question =
                    "Draw the hops on the number line and write the answer.";
            }
            return CreateQuestion(questionNumber, questionTypeId, question, data, answer);

        }
        private GeneratedQuestion GenrateTwoJumpAddition(int questionNumber, int questionTypeId, int levelId, int difficultyId)
        {
            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, difficultyId);
            int min = range.Min;
            int max = range.Max;
            int firstNumber;
            int firstJump;
            int secondJump = 0;
            int intermediate;
            int total = 0;
            int attempts = 0;
            do
            {
                attempts++;
                firstNumber = _random.Next(1, max - 2);
                firstJump = _random.Next(1, Math.Min(5, max - firstNumber) + 1);
                intermediate = firstNumber + firstJump;
                if (intermediate >= max)
                {
                    continue;
                }
                secondJump = _random.Next(1, Math.Min(5, max - intermediate) + 1);
                total = intermediate + secondJump;

            } while (total > max);

            var data = new
            {
                questionType = "twoJumpAddition",
                numberLine = new
                {
                    min = min,
                    max = max
                },
                firstNumber,
                firstJump,
                intermediate,
                secondJump,
                total,
                jumps = new[]
                {
                    new
                    {
                        start = firstNumber,
                        end = intermediate,
                        size = firstJump
                    },
                    new
                    {
                        start = intermediate,
                        end = total,
                        size = secondJump
                    }
                },
                operatorSymbol = "+",

                selectionMode = "input",

                answerType = "number"
            };

            string questionText = $"Start at {firstNumber}. " +
                                 $"Jump +{firstJump}, then jump +{secondJump}. " +
                                "Where do you land?";
            return CreateQuestion(questionNumber, questionTypeId, questionText, data, total.ToString());

        }
        //duplicate possible
        private GeneratedQuestion GenerateChooseCorrectNumberLine(int questionNumber, int questionTypeId, int levelId, int difficultyId, HashSet<string> usedCombinations)
        {
            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, difficultyId);
            int max = range.Max;

            int min = range.Min;
            int firstNumber;
            int secondNumber;
            int total;
            string combinationKey;
            int attempts = 0;
            const int maxAttempts = 100;

            do
            {
                if (++attempts > maxAttempts)
                {
                    throw new InvalidOperationException(
                        "Unable to generate a unique addition combination.");
                }
                firstNumber = _random.Next(min, max - 2);

                secondNumber = _random.Next(
                    1,
                    Math.Min(5, max - firstNumber) + 1
                );

                total = firstNumber + secondNumber;

                combinationKey =
                    $"{Math.Min(firstNumber, secondNumber)}+" +
                    $"{Math.Max(firstNumber, secondNumber)}";

            }
            while (total > max || !usedCombinations.Add(combinationKey));

            var correctPath = new List<int> { firstNumber };
            for (int i = 1; i <= secondNumber; i++)
            {
                correctPath.Add(firstNumber + i);
            }
           


            int optionB = Math.Min(total + 1, max);
            if (optionB == total)
            {
                optionB = total - 1;
            }
            var optionBPath = new List<int> { firstNumber };
            for (int i = firstNumber + 1; i < optionB; i++)
            {
                optionBPath.Add(i);
            }
            optionBPath.Add(optionB);
            

            int optionC;
            var possibleWrongAnswer = Enumerable.Range(firstNumber + 1, max - firstNumber)
                                                .Where(x => x != total && x != optionB)
                                                .ToList();

            if (possibleWrongAnswer.Count == 0)
            {
                throw new InvalidOperationException("Could not generate a third number-line option.");

            }
            int optionCFinal = possibleWrongAnswer[_random.Next(possibleWrongAnswer.Count)];

            var optionCPath = new List<int> { firstNumber };
            for (int i = firstNumber + 1; i <= optionCFinal; i++)
            {
                optionCPath.Add(i);
            }

         

            var options = new List<NumberLineOptionDto>
            {
                new NumberLineOptionDto
                {
                    Label = "A",
                    Path = correctPath,
                    FinalNumber = total,
                    IsCorrect = true
                },
                new NumberLineOptionDto
                {
                    Label = "B",
                    Path = optionBPath,
                    FinalNumber = optionB,
                    IsCorrect = false
                },
                new NumberLineOptionDto
                {
                    Label = "C",
                    Path = optionCPath,
                    FinalNumber = optionCFinal,
                    IsCorrect = false

                }
            };

            ShuffleLineOption(options);
            string[] labels = { "A", "B", "C" };
            for (int i = 0; i < options.Count; i++)
            {
                options[i].Label = labels[i];
            }
            string correctAnswer = options
                                        .First(x => x.IsCorrect)
                                        .Label;
            var data = new
            {
                questionType = "chooseCorrectNumberLine",
                numberLine = new
                {
                    min = min,
                    max = max
                },
                firstNumber,
                secondNumber,
                total,
                equation = $"{firstNumber}+{secondNumber} = {total}",
                numberLineOptions = options,
                selectionMode = "single",
                answerType = "option"
            };
            return CreateQuestion(questionNumber, questionTypeId, $"Which number line correctly shows {firstNumber} + {secondNumber} = ?", data, correctAnswer);

        }
        private GeneratedQuestion GenerateMissingNumberBond(int questionNumber, int questionTypeId, int levelId, int difficultyId)
        {
            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, difficultyId);

            int whole = _random.Next(range.Min, range.Max + 1);
            int leftPart = _random.Next(1, whole);
            int rightPart = whole - leftPart;
            bool missingLeft = _random.Next(2) == 0;
            int missingAnswer = missingLeft ? leftPart : rightPart;
            var options = Enumerable.Range(1, whole - 1)
                                    //Randomly rearranges the numbers.
                                    .OrderBy(_ => _random.Next())
                                    .Take(4)
                                    .ToList();
            if (!options.Contains(missingAnswer))
            {
                options[0] = missingAnswer;
            }
            Shuffle(options);
            int? showLeft = missingLeft ? null : leftPart;
            int? showRight = missingLeft ? rightPart : null;
            string equation = missingLeft ? $" ? + {rightPart} = {whole}" : $"{leftPart} + ? = {whole}";

            var data = new
            {
                questionType = "numberBondMissing",
                visualType = "numberBond",
                whole,
                leftPart = showLeft,
                rightPart = showRight,
                missingPosition = missingLeft ? "left" : "right",
                options,
                equation,
                selectionMode = "single",
                answerType = "option"
            };
            return CreateQuestion(questionNumber, questionTypeId, "Find the missing number in the number bond.", data, missingAnswer.ToString());
        }
        private GeneratedQuestion GenrateTrueOrFalseAddition(int questionNumber, int questionTypeId, int levelId, int difficultyId)
        {
            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, difficultyId);
            int firstNumber = _random.Next(range.Min, range.Max);
            int secondNumber = _random.Next(1, (range.Max - firstNumber) + 1);
            int correctTotal = firstNumber + secondNumber;
            bool isTrue = _random.Next(2) == 0;
            int displayTotal;
            if (isTrue)
            {
                displayTotal = correctTotal;
            }
            else
            {
                do
                {
                    displayTotal = _random.Next(1, range.Max + 1);

                } while (displayTotal == correctTotal);
            }
            string equation = $"{firstNumber} + {secondNumber} = {displayTotal}";
            string answer = isTrue ? "True" : "False";
            var data = new
            {
                questionType = "trueOrFalseAddition",
                firstNumber,
                secondNumber,
                correctTotal,
                displayTotal,
                equation,
                options = new[] { "True", "False" },
                selectionMode = "single",
                answerType = "option"
            };
            return CreateQuestion(questionNumber, questionTypeId, "Is the addition equation true or false?", data, answer);

        }
        private GeneratedQuestion GenerateDiceGameAdditionQuestions(int questionNumber, int questionTypeId, int difficultyId, HashSet<string> usedGameCombinations)
        {
            var combinations = GenerateUniqueGameCombinations(firstMin: 1, firstMax: 6, secondMin: 1, secondMax: 6, difficultyId,
                (difficulty, first, second) =>
            {
                int total = first + second;
                return difficulty switch
                {
                    1 => total >= 2 && total <= 7,
                    2 => total >= 4 && total <= 9,
                    3 => total >= 4 && total <= 12,
                    4 => true,
                    _ => false
                };
            });
            var item = GetUnusedCandidate(combinations, "DICE", x => $"{x.first}:{x.second}", usedGameCombinations);
            var data = new
            {
                questionType = "diceGameAddition",
                firstDice = item.first,
                secondDice = item.second,
                total = item.total,
                operationSymbol = "+",
                selectionMode = "input",
                answerType = "number"
            };
            return CreateQuestion(questionNumber, questionTypeId, $"{item.first} + {item.second} = ____", data, item.total.ToString());

        }
        private GeneratedQuestion GenerateFingerGameAdditionQuestions(int questionNumber, int questionTypeId, int difficultyId, HashSet<string> usedGameCombinations)
        {
            var combinations = GenerateUniqueGameCombinations(firstMin: 0, firstMax: 5, secondMin: 1, secondMax: 5, difficultyId,
                (difficulty, first, second) =>
                {
                    int total = first + second;
                    return difficulty switch
                    {
                        1 => total >= 0 && total <= 5,
                        2 => total >= 5 && total <= 10,
                        3 => first > 0 && second > 0,
                        _ => false
                    };
                });
            var item = GetUnusedCandidate(combinations, "FINGER", x => $"{x.first}:{x.second}", usedGameCombinations);

            var data = new
            {
                questionType = "fingerGameAddition",
                firstHand = item.first,
                secondHand = item.second,
                total = item.total,
                operatorSymbol = "+",
                selectionMode = "input",
                answerType = "number"
            };
            return CreateQuestion(questionNumber, questionTypeId, $"{item.first} + {item.second} = ____", data, item.total.ToString());


        }
       
    }
}
