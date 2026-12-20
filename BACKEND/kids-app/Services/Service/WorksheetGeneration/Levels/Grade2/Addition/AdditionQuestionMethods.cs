using kids_app.Dto.Addition;
using kids_app.Dto.GenratedWorkSheet;
using kids_app.Models;
using kids_app.Services.Configurations;
using kids_app.Services.Configurations.Addition;
using Microsoft.Extensions.Options;
using Org.BouncyCastle.Asn1.Cmp;
using System.Configuration;
using System.Text.Json;

namespace kids_app.Services
{
    public partial class Grade2WorksheetGenerationService
    {
     
        private GeneratedQuestion GenerateCompleteAdditionSentence(int questionNumber, int questionTypeId, int levelId, int difficultyId, List<string> visualIcons)
        {
            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, difficultyId);

            int total = _random.Next(range.Min, range.Max + 1);
            int knowncount = _random.Next(1, total);
            int missingcount = total - knowncount;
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
        private GeneratedQuestion GenerateSolveDouble(int questionNumber, int questionTypeId, int levelId, int difficultyId, int? extraValue, List<string> visualIcons)
        {

            int actualDifficulty = difficultyId == 4 ? _random.Next(1, 4) : difficultyId;
            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, actualDifficulty);

            int extra = extraValue ?? 0;
            int minNumber = Math.Max(1, (int)Math.Ceiling((range.Min - extra) / 2.0));
            int maxNumber = (range.Max - extra) / 2;
            if (maxNumber < minNumber)
            {
                throw new InvalidOperationException($"No valid Double + {extra} question can be generated for level {levelId} and difficulty {actualDifficulty}. " +
            $"Range: {range.Min}-{range.Max}.");
            }
            int number = _random.Next(minNumber, maxNumber + 1);


            int doubleValue = number * 2;
            int total = extraValue.HasValue ? doubleValue + extraValue.Value : doubleValue;
            string icon = GetDatabaseVisualIcon(visualIcons, questionNumber);
            if (actualDifficulty == 1 || actualDifficulty == 2)
            {

                var firstGroup = Enumerable.Repeat(icon, number).ToList();
                var secondGroup = Enumerable.Repeat(icon, number).ToList();
                var extraGroup = extraValue.HasValue ? Enumerable.Repeat(icon, extraValue.Value).ToList() : new List<string>();
                var data = new
                {
                    questionType = extraValue.HasValue ? $"DOUBLE_PLUS_{extraValue.Value}" : "SOLVE_THE_DOUBLE",
                    firstNumber = number,
                    secondNumber = number,
                    doubleValue,
                    extraValue,
                    total,
                    firstGroup,
                    secondGroup,
                    extraGroup,
                    equation = extraValue.HasValue ? $"{number} + {number} + {extraValue.Value} = ?" : $"{number} + {number} = ?",
                    options = CreateAdditionOptions(total, range.Max),
                    selectMode = "single",
                    answerType = "options"

                };
                return CreateQuestion(questionNumber, questionTypeId, extraValue.HasValue ? $"Double the number first, then add  + {extraValue.Value}"
                : "Count the two equal groups. What is the double?", data, total.ToString());
            }

            if (actualDifficulty == 3)
            {
                var options = new List<int>
              {
                  number,
                  Math.Max(1,number-1),
                  number+1,
                  number+2
              };
                Shuffle(options);

                var data = new
                {
                    questionType = extraValue.HasValue ? $"DOUBLE_PLUS_{extraValue.Value}" : "SOLVE_THE_DOUBLE",
                    total,
                    extraValue,
                    equation = extraValue.HasValue ? $"? + ? + {extraValue.Value} = {total}" : $"? + ? = {total}",
                    correctDouble = number,
                    options,
                    selectMode = "single",
                    answerType = "number"
                };
                return CreateQuestion(questionNumber, questionTypeId, extraValue.HasValue ? $"Which double makes {total}?" : $"Which double makes {total}?", data, number.ToString());
            }
            throw new ArgumentException(nameof(difficultyId), "Invalid DifficultyId");

        }
        private GeneratedQuestion GenerateAddTensAndOnes(int questionNumber, int questionTypeId, int levelId, int difficultyId, string? visualStyleName, List<string> visualIcons, HashSet<string> usedGameCombinations)
        {
            int actualDifficulty = ResolveDifficulty(difficultyId);

            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, actualDifficulty);

            var combinations = GenerateUniqueGameCombinations(firstMin: 10, firstMax: 99, secondMin: 10, secondMax: 99, difficultyId: actualDifficulty,
                isvalid: (difficulty, first, second) =>
                {
                    int firstTens = first / 10;
                    int firstOnes = first % 10;

                    int secondTens = second / 10;
                    int secondOnes = second % 10;

                    int total = first + second;

                    return
                        total >= range.Min &&
                        total <= range.Max &&
                        firstOnes + secondOnes <= 9 &&
                        firstTens + secondTens <= 9;
                });

            var item = GetUnusedCandidate(combinations, "ADD_TENS_ONES", x => $"{x.first}:{x.second}", usedGameCombinations);

            int firstNumber = item.first;
            int secondNumber = item.second;
            int total = item.total;
            int firstTens = firstNumber / 10;
            int firstOnes = firstNumber % 10;
            int secondTens = secondNumber / 10;
            int secondOnes = secondNumber % 10;
            int tensAnswer = firstTens + secondTens;
            int onesAnswer = firstOnes + secondOnes;
            bool useVisual = actualDifficulty == 1 || actualDifficulty == 2;
            string? icon = null;

            List<string>? firstTensGroup = null;
            List<string>? firstOnesGroup = null;
            List<string>? secondTensGroup = null;
            List<string>? secondOnesGroup = null;

            if (useVisual)
            {
                icon = GetDatabaseVisualIcon(
                    visualIcons,
                    questionNumber);

                firstTensGroup = Enumerable
                    .Repeat(icon, firstTens)
                    .ToList();

                firstOnesGroup = Enumerable
                    .Repeat(icon, firstOnes)
                    .ToList();

                secondTensGroup = Enumerable
                    .Repeat(icon, secondTens)
                    .ToList();

                secondOnesGroup = Enumerable
                    .Repeat(icon, secondOnes)
                    .ToList();
            }

            var data = new
            {
                questionType = "ADD_TENS_ONES",

                visualStyle = useVisual ? visualStyleName : null,

                icon,
                firstNumber,
                secondNumber,
                firstTens,
                firstOnes,
                secondTens,
                secondOnes,
                firstTensGroup,
                firstOnesGroup,
                secondTensGroup,
                secondOnesGroup,
                tens = new
                {
                    first = firstTens,
                    second = secondTens,
                    answer = tensAnswer
                },
                ones = new
                {
                    first = firstOnes,
                    second = secondOnes,
                    answer = onesAnswer
                },
                total,
                equation = $"{firstNumber} + {secondNumber} = ?",
                columnEquation = new
                {
                    tens = $"{firstTens} + {secondTens} = ?",
                    ones = $"{firstOnes} + {secondOnes} = ?"
                },
                selectMode = "input",
                answerType = "number"
            };

            return CreateQuestion(questionNumber, questionTypeId, "Add the Ones first, then add the Tens to find the total cargo.", data, total.ToString());
        }
        private GeneratedQuestion GenerateCrossGridAddition(int questionNumber, int questionTypeId, int levelId, int difficultyId, HashSet<string> usedGameCombinations)
        {
            int actualDifficulty = ResolveDifficulty(difficultyId);
            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, difficultyId);

            Console.WriteLine($"CROSS GRID FIRST ROW => " + $"Level: {levelId}, " + $"Difficulty: {difficultyId}, " + $"ActualDifficulty: {actualDifficulty}, " + $"Range: {range.Min}-{range.Max}");

            var firstRowCombinatation = GenerateUniqueGameCombinations(firstMin: range.Min, firstMax: range.Max, secondMin: range.Min,
                 secondMax: range.Max, difficultyId: actualDifficulty, isvalid: (difficulty, first, second) =>
                {
                    int total = first + second;
                    return total >= range.Min && total <= range.Max;
                });
            Shuffle(firstRowCombinatation);
            Console.WriteLine($"CROSS GRID FIRST ROW COUNT => {firstRowCombinatation.Count}");
            foreach (var firstRow in firstRowCombinatation)
            {
                int topLeft = firstRow.first;
                int topRight = firstRow.second;
                int topRowTotal = firstRow.total;
                var secondRowCombinatation = GenerateUniqueGameCombinations(firstMin: range.Min, firstMax: range.Max, secondMin: range.Min,
                    secondMax: range.Max, difficultyId: actualDifficulty, isvalid: (difficulty, first, second) =>
                    {
                        int bottomRowTotal = first + second;
                        if (bottomRowTotal < range.Min || bottomRowTotal > range.Max)
                        {
                            return false;
                        }
                        int leftColumnTotal = topLeft + first;
                        int rightColumnTotal = topRight + second;
                        if (leftColumnTotal < range.Min || leftColumnTotal > range.Max)
                        {
                            return false;
                        }

                        if (rightColumnTotal < range.Min || rightColumnTotal > range.Max)
                        {
                            return false;
                        }
                        if (first == topLeft || first == topRight || second == topLeft || second == topRight || first == second)
                        {
                            return false;
                        }
                        return true;
                    });
                Shuffle(secondRowCombinatation);

                foreach (var secondRow in secondRowCombinatation)
                {
                    int bottomLeft = secondRow.first;
                    int bottomRight = secondRow.second;
                    int bottomRowTotal = bottomLeft + bottomRight;
                    int leftColumnTotal = topLeft + bottomLeft;
                    int rightColumnTotal = topRight + bottomRight;
                    int grandTotal = topRowTotal + bottomRowTotal;
                    int columnGrandTotal = leftColumnTotal + rightColumnTotal;
                    if (grandTotal != columnGrandTotal)
                    {
                        continue;
                    }
                    string key = $"CROSS_GRID_ADDITION:" + $"{topLeft}:" + $"{topRight}:" + $"{bottomLeft}4:" + $"{bottomRight}";
                    if (!usedGameCombinations.Add(key))
                    {
                        continue;
                    }
                    var data = new
                    {
                        questionType = "CROSS_GRID_ADDITION",
                        grid = new
                        {
                            topLeft,
                            topRight,
                            bottomLeft,
                            bottomRight
                        },
                        rows = new
                        {
                            top = new
                            {
                                first = topLeft,
                                second = topRight,
                                total = topRowTotal,
                                equation = $"{topLeft} + {topRight} = ?"
                            },
                            bottom = new
                            {
                                first = bottomLeft,
                                second = bottomRight,
                                total = bottomRowTotal,
                                equation = $"{bottomLeft} + {bottomRight} = ?"
                            },

                        },
                        columns = new
                        {
                            left = new
                            {
                                first = topLeft,
                                second = bottomLeft,
                                total = leftColumnTotal,
                                equation = $"{topLeft} + {bottomLeft} = ?"
                            },
                            right = new
                            {
                                first = topRight,
                                second = bottomRight,
                                total = rightColumnTotal,
                                equation = $"{topRight} + {bottomRight} = ?"
                            },

                        },
                        grandTotal = new
                        {
                            rowTotal = topRowTotal + bottomRowTotal,
                            columnTotal = leftColumnTotal + rightColumnTotal,
                            answer = grandTotal,
                            equation = $"{topRowTotal} + {bottomRowTotal} = ?",
                            verification = $"{leftColumnTotal} + {rightColumnTotal} = ?"
                        },

                        verification = new
                        {
                            rowsEqualColumns = grandTotal == columnGrandTotal,
                            rowGrandTotal = grandTotal,
                            columnGrandTotal,
                            equation = $"{topRowTotal} + {bottomRowTotal} = " + $"{leftColumnTotal} + {rightColumnTotal}"
                        },
                        selectionMode = "input",
                        answerType = "number"
                    };
                    return CreateQuestion(questionNumber, questionTypeId, "Add across the rows and down the columns.\r\nWrite each row and column total, then find the grand total.", data, grandTotal.ToString());
                }

            }

            throw new InvalidOperationException("No unused cross-grid addition question remains " + "for the selected level and difficulty.");


        }
        private GeneratedQuestion GenerateMissingOperationSwitch(int questionNumber, int questionTypeId, int levelId, int difficultyId, HashSet<string> usedGameCombinations)
        {
            int actualDifficulty = ResolveDifficulty(difficultyId);

            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, actualDifficulty);

            string operation = _random.Next(0, 2) == 0 ? "+" : "-";

            var combinations = GenerateUniqueGameCombinations(firstMin: 10, firstMax: 99, secondMin: 10, secondMax: 99, difficultyId: actualDifficulty,
                isvalid: (difficulty, first, second) =>
                {

                    if (operation == "+")
                    {
                        int result = first + second;

                        return result >= range.Min &&
                               result <= range.Max;
                    }

                    int subtractionResult = first - second;

                    if (subtractionResult < 0)
                    {
                        return false;
                    }

                    return subtractionResult >= range.Min &&
                           subtractionResult <= range.Max;
                });


            var item = GetUnusedCandidate(
                combinations,
                "MISSING_OPERATION_SWITCH",
                x => $"{operation}:{x.first}:{x.second}",
                usedGameCombinations
            );

            int firstNumber = item.first;
            int secondNumber = item.second;


            int answer =
                operation == "+"
                    ? firstNumber + secondNumber
                    : firstNumber - secondNumber;

            if (answer < range.Min ||
                answer > range.Max)
            {
                throw new InvalidOperationException(
                    $"Invalid MISSING_OPERATION_SWITCH answer {answer} " +
                    $"for range {range.Min}-{range.Max}."
                );
            }

            var options = new List<string>
    {
        "+",
        "-"
    };

            Shuffle(options);

            var data = new
            {
                questionType = "MISSING_OPERATION_SWITCH",
                difficulty = actualDifficulty,
                firstNumber,
                secondNumber,
                operation,
                operationSymbol = operation,
                completedEquation = $"{firstNumber} {operation} {secondNumber} = {answer}",
                equation = $"{firstNumber} ◯ {secondNumber} = {answer}",
                result = answer,
                options,
                selectionMode = "single",
                answerType = "option"
            };

            return CreateQuestion(questionNumber, questionTypeId, "Look at the starting number and final number. Choose + or - to complete the number sentence.", data, operation
            );
        }
        private GeneratedQuestion GenerateMentalAdditionTwo(int questionNumber, int questionTypeId, int levelId, int difficultyId, bool missingAddend, HashSet<string> usedGameCombinations)
        {
            int actualDifficulty = ResolveDifficulty(difficultyId);

            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, actualDifficulty);
            int minTotal = Math.Max(10, range.Min);
            int maxTotal = Math.Min(18, range.Max);

            if (minTotal > maxTotal)
            {
                minTotal = 10;
                maxTotal = 18;
            }

            var combinations = GenerateUniqueGameCombinations(firstMin: 1, firstMax: 9, secondMin: 1, secondMax: 9, difficultyId: actualDifficulty,
                    isvalid: (difficulty, first, second) =>
                    {
                        int total = first + second;

                        if (total < 10)
                        {
                            return false;
                        }

                        return total >= minTotal && total <= maxTotal;
                    });


            var item = GetUnusedCandidate(combinations, missingAddend ? "MENTAL_ADDITION_TWO_MISSING" : "MENTAL_ADDITION_TWO", x => $"{x.first}:{x.second}", usedGameCombinations);

            int first = item.first;
            int second = item.second;
            int total = item.total;

            int missingIndex = -1;
            int answer;

            string equation;

            if (missingAddend)
            {
                missingIndex = _random.Next(0, 2);
                answer = missingIndex == 0 ? first : second;
                equation = missingIndex == 0 ? $"__ + {second} = {total}" : $"{first} + __ = {total}";
            }
            else
            {
                answer = total;
                equation = $"{first} + {second} = ?";
            }

            var data = new
            {
                questionType = missingAddend ? "ADD_TWO_SINGLE_DIGIT_MISSING" : "ADD_TWO_SINGLE_DIGIT",
                difficulty = actualDifficulty,
                numbers = new[] { first, second },
                firstNumber = first,
                secondNumber = second,
                total,
                missingAddend,
                missingIndex,
                equation,
                operatorSymbol = "+",
                selectionMode = "input",
                answerType = "number"
            };

            string questionText = missingAddend ? "Find the missing addend." : "Add the two numbers.";

            return CreateQuestion(questionNumber, questionTypeId, questionText, data, answer.ToString());
        }
        private GeneratedQuestion GenerateMentalAdditionMultiple(int questionNumber, int questionTypeId, int levelId, int difficultyId, int numberCount, bool missingAddend, HashSet<string> usedGameCombinations)
        {
            if (numberCount != 3 && numberCount != 4)
            {
                throw new ArgumentException(
                    "Mental addition multiple generator supports only 3 or 4 numbers.",
                    nameof(numberCount)
                );
            }

            int actualDifficulty = ResolveDifficulty(difficultyId);
            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, actualDifficulty);
            int naturalMax = numberCount * 9;
            int naturalMin = 10;
            int minTotal = Math.Max(naturalMin, range.Min);
            int maxTotal = Math.Min(naturalMax, range.Max);

            if (minTotal > maxTotal)
            {
                minTotal = naturalMin;
                maxTotal = naturalMax;
            }

            IEnumerable<int[]> candidates;

            if (numberCount == 3)
            {
                candidates =
                    //Take each value from this collection and use that value as a while evaluating the query.
                    from a in Enumerable.Range(1, 9)
                    from b in Enumerable.Range(1, 9)
                    from c in Enumerable.Range(1, 9)
                    let numbers = new[] { a, b, c }
                    let total = numbers.Sum()
                    where total >= minTotal
                    where total <= maxTotal
                    where total >= 10
                    select numbers;
            }
            else
            {
                candidates =
                    from a in Enumerable.Range(1, 9)
                    from b in Enumerable.Range(1, 9)
                    from c in Enumerable.Range(1, 9)
                    from d in Enumerable.Range(1, 9)
                    let numbers = new[] { a, b, c, d }
                    let total = numbers.Sum()
                    where total >= minTotal
                    where total <= maxTotal
                    where total >= 10
                    select numbers;
            }


            var candidateList = candidates.ToList();

            Shuffle(candidateList);

            var selected = GetUnusedCandidate(
                    candidateList,
                    missingAddend
                        ? $"MENTAL_ADDITION_{numberCount}_MISSING"
                        : $"MENTAL_ADDITION_{numberCount}",
                    numbers => string.Join(":", numbers),
                    usedGameCombinations
                );

            int totalValue = selected.Sum();
            int missingIndex = -1;
            int answer;
            string equation;

            if (missingAddend)
            {
                missingIndex = _random.Next(0, numberCount);
                answer = selected[missingIndex];
                var displayParts = selected.Select((number, index) => index == missingIndex ? "__" : number.ToString()).ToList();
                equation = string.Join(" + ", displayParts) + $" = {totalValue}";
            }
            else
            {
                answer = totalValue;
                equation = string.Join(" + ", selected) + " = ?";
            }


            string questionType = (numberCount, missingAddend) switch
            {
                (3, false) =>
                    "ADD_THREE_SINGLE_DIGIT",

                (3, true) =>
                    "ADD_THREE_SINGLE_DIGIT_MISSING",

                (4, false) =>
                    "ADD_FOUR_SINGLE_DIGIT",

                (4, true) =>
                    "ADD_FOUR_SINGLE_DIGIT_MISSING",

                _ =>
                    "MENTAL_ADDITION"
            };
            var data = new
            {
                questionType,
                difficulty = actualDifficulty,
                numberCount,
                numbers = selected,
                total = totalValue,
                missingAddend,
                missingIndex,
                equation,
                operatorSymbol = "+",
                selectionMode = "input",
                answerType = "number"
            };

            string questionText = missingAddend
                    ? $"Find the missing addend in the {numberCount}-number addition."
                    : $"Add the {numberCount} numbers.";

            return CreateQuestion(questionNumber, questionTypeId, questionText, data, answer.ToString()
            );
        }
        private GeneratedQuestion GenerateWholeTensAddition(int questionNumber,int questionTypeId,int levelId,int difficultyId,QuestionType questionType,HashSet<string> usedGameCombinations)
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

            if (!AdditionDifficultyConfig.ByGrade.TryGetValue(
                    levelId,
                    out var difficultyRanges))
            {
                throw new InvalidOperationException(
                    $"Addition difficulty configuration not found for level {levelId}.");
            }

            if (actualDifficulty < 1 ||
                actualDifficulty > difficultyRanges.Length)
            {
                throw new InvalidOperationException(
                    $"Invalid difficulty {actualDifficulty} for level {levelId}.");
            }

            var range = difficultyRanges[actualDifficulty - 1];

            string code =
                questionType.Code?.Trim().ToUpperInvariant() ?? string.Empty;

            bool isTwoAddends =
                code == "ADD_WHOLE_TENS" ||
                code == "ADD_WHOLE_TENS_MISSING";

            bool isThreeAddends =
                code == "ADD_WHOLE_TENS_THREE" ||
                code == "ADD_WHOLE_TENS_THREE_MISSING";

            bool isFourAddends =
                code == "ADD_WHOLE_TENS_FOUR" ||
                code == "ADD_WHOLE_TENS_FOUR_MISSING";

            bool isMissingAddend =
                code == "ADD_WHOLE_TENS_MISSING" ||
                code == "ADD_WHOLE_TENS_THREE_MISSING" ||
                code == "ADD_WHOLE_TENS_FOUR_MISSING";

            if (isTwoAddends || isThreeAddends || isFourAddends)
            {
                int numberCount =
                    isTwoAddends ? 2 :
                    isThreeAddends ? 3 : 4;

                int maxPossibleOperand =
                    Math.Min(
                        90,
                        range.Max - ((numberCount - 1) * 10));

                if (maxPossibleOperand < 10)
                {
                    throw new InvalidOperationException(
                        $"The range {range.Min}-{range.Max} is too small " +
                        $"for {numberCount} whole-tens addends.");
                }

                var wholeTens = Enumerable.Range(1, maxPossibleOperand / 10)
                        .Select(x => x * 10)
                        .ToList();

                int minTotal = Math.Max(range.Min,numberCount * wholeTens.Min());

                int maxTotal = Math.Min(range.Max,numberCount * wholeTens.Max());

                if (minTotal > maxTotal)
                {
                    throw new InvalidOperationException(
                        $"No valid whole-tens total exists for " +
                        $"level {levelId}, difficulty {actualDifficulty}.");
                }

                Func<int[], bool>? specialValidation = null;

                // Three-addend friendly-pair validation.
                if (code == "ADD_WHOLE_TENS_THREE")
                {
                    bool HasFriendlyPair(int[] numbers)
                    {
                        return numbers[0] + numbers[1] == 100 ||
                               numbers[0] + numbers[2] == 100 ||
                               numbers[1] + numbers[2] == 100;
                    }

                    bool hasFriendlyCombination =
                        wholeTens
                            .SelectMany(first =>
                                wholeTens.SelectMany(second =>
                                    wholeTens.Select(third =>
                                        new[] { first, second, third })))
                            .Any(numbers =>
                                numbers.Sum() >= minTotal &&
                                numbers.Sum() <= maxTotal &&
                                HasFriendlyPair(numbers));

                    if (hasFriendlyCombination)
                    {
                        specialValidation = HasFriendlyPair;
                    }
                }

                // Four-addend friendly-pair validation.
                // Enforce this rule only when valid combinations exist
                // within the selected grade and difficulty range.
                if (code == "ADD_WHOLE_TENS_FOUR")
                {
                    bool IsFriendlyPair(int first, int second)
                    {
                        int pairTotal = first + second;

                        return pairTotal == 50 || pairTotal == 100;
                    }

                    bool hasFriendlyCombination =
                        wholeTens
                            .SelectMany(first =>
                                wholeTens.SelectMany(second =>
                                    wholeTens.SelectMany(third =>
                                        wholeTens.Select(fourth =>
                                            new[]
                                            {
                                        first,
                                        second,
                                        third,
                                        fourth
                                            }))))
                            .Any(numbers =>
                                numbers.Sum() >= minTotal &&
                                numbers.Sum() <= maxTotal &&
                                IsFriendlyPair(numbers[0], numbers[1]) &&
                                IsFriendlyPair(numbers[2], numbers[3]));

                    if (hasFriendlyCombination)
                    {
                        specialValidation =
                            numbers =>
                                IsFriendlyPair(numbers[0], numbers[1]) &&
                                IsFriendlyPair(numbers[2], numbers[3]);
                    }
                }

                var candidateList = GenerateUniqueGameCombinations(wholeTens,numberCount,minTotal,maxTotal,specialValidation);

                var selected = GetUnusedCandidate(
                        candidateList,
                        isMissingAddend
                            ? $"WHOLE_TENS_{numberCount}_MISSING"
                            : $"WHOLE_TENS_{numberCount}",
                        numbers =>
                            string.Join(":", numbers.OrderBy(x => x)),
                        usedGameCombinations);

                int total = selected.Sum();

                if (code == "ADD_WHOLE_TENS")
                {
                    bool useUnitNotation = _random.Next(2) == 0;

                    int first = selected[0];
                    int second = selected[1];

                    int firstTens = first / 10;
                    int secondTens = second / 10;
                    int totalTens = total / 10;

                    if (useUnitNotation)
                    {
                        var data = new
                        {
                            questionType = code,
                            format = "unitNotation",
                            firstNumber = first,
                            secondNumber = second,
                            firstTens,
                            secondTens,
                            totalTens,
                            total,
                            equation =
                                $"{firstTens} tens + " +
                                $"{secondTens} tens = " +
                                "___ tens = ___",
                            unitNotation = new
                            {
                                firstTens,
                                secondTens,
                                totalTens,
                                total
                            },
                            selectionMode = "input",
                            answerType = "number-array"
                        };

                        string answer =
                            JsonSerializer.Serialize(
                                new[] { totalTens, total });

                        return CreateQuestion(questionNumber,questionTypeId,"Add the whole tens and complete the unit notation.",data,answer);
                    }

                    var verticalData = new
                    {
                        questionType = code,
                        format = "vertical",
                        firstNumber = first,
                        secondNumber = second,
                        total,
                        vertical = new
                        {
                            top = first,
                            bottom = second,
                            answer = (int?)null
                        },
                        equation =
                            $"{first}\n" +
                            $"+ {second}\n" +
                            "────\n" +
                            "___",
                        selectionMode = "input",
                        answerType = "number"
                    };

                    return CreateQuestion(questionNumber,questionTypeId,"Add the whole tens using vertical alignment.",verticalData,total.ToString());
                }

                if (code == "ADD_WHOLE_TENS_MISSING")
                {
                    int missing = selected[0];
                    int known = selected[1];

                    int rightFirst = _random.Next(1, total / 10);
                    rightFirst *= 10;

                    int rightSecond = total - rightFirst;

                    bool useBalance = _random.Next(2) == 0;

                    if (useBalance)
                    {
                        var data = new
                        {
                            questionType = code,
                            format = "balanceScale",
                            missingNumber = missing,
                            knownPart = known,
                            total,
                            equation =
                                $"___ + {known} = " +
                                $"{rightFirst} + {rightSecond}",
                            balanceScale = new
                            {
                                left = new
                                {
                                    missing = true,
                                    known
                                },
                                right = new
                                {
                                    first = rightFirst,
                                    second = rightSecond,
                                    total
                                }
                            },
                            selectionMode = "input",
                            answerType = "number"
                        };

                        return CreateQuestion(
                            questionNumber,
                            questionTypeId,
                            "Complete the balanced whole-tens equation.",
                            data,
                            missing.ToString());
                    }

                    var partWholeData = new
                    {
                        questionType = code,
                        format = "partWhole",
                        total,
                        knownPart = known,
                        missingPart = missing,
                        equation =
                            $"Total = {total}. " +
                            $"Known Part = {known}. " +
                            "Missing Part = ___",
                        partWhole = new
                        {
                            total,
                            knownPart = known,
                            missingPart = (int?)null
                        },
                        selectionMode = "input",
                        answerType = "number"
                    };

                    return CreateQuestion(questionNumber,questionTypeId,"Find the missing whole-tens part.",partWholeData,missing.ToString());
                }

                if (code == "ADD_WHOLE_TENS_THREE")
                {
                    int first = selected[0];
                    int second = selected[1];
                    int third = selected[2];

                    bool hasFriendlyPair =
                        first + second == 100 ||
                        first + third == 100 ||
                        second + third == 100;

                    bool useGroup =
                        hasFriendlyPair && _random.Next(2) == 0;

                    if (useGroup)
                    {
                        int pairFirst;
                        int pairSecond;
                        int remaining;

                        if (first + second == 100)
                        {
                            pairFirst = first;
                            pairSecond = second;
                            remaining = third;
                        }
                        else if (first + third == 100)
                        {
                            pairFirst = first;
                            pairSecond = third;
                            remaining = second;
                        }
                        else
                        {
                            pairFirst = second;
                            pairSecond = third;
                            remaining = first;
                        }

                        var data = new
                        {
                            questionType = code,
                            format = "groupTo100",
                            numbers = selected,
                            groupTo100 = new
                            {
                                first = pairFirst,
                                second = pairSecond,
                                pairTotal = 100,
                                remaining,
                                equation =
                                    $"({pairFirst} + {pairSecond}) + " +
                                    $"{remaining} = ?"
                            },
                            total,
                            equation =
                                $"({pairFirst} + {pairSecond}) + " +
                                $"{remaining} = ?",
                            selectionMode = "input",
                            answerType = "number"
                        };

                        return CreateQuestion(questionNumber,questionTypeId,"Group the friendly pair to make 100, then add the remaining tens.",data,total.ToString());
                    }

                    int intermediate = first + second;

                    var sequentialData = new
                    {
                        questionType = code,
                        format = "sequentialJumps",
                        numbers = selected,
                        sequentialJumps = new[]
                        {
                    new
                    {
                        start = first,
                        jump = second,
                        end = intermediate
                    },
                    new
                    {
                        start = intermediate,
                        jump = third,
                        end = total
                    }
                },
                        firstNumber = first,
                        secondNumber = second,
                        thirdNumber = third,
                        intermediate,
                        total,
                        equation =
                            $"Start at {first} " +
                            $"→ +{second} → ___ " +
                            $"→ +{third} → ___",
                        selectionMode = "input",
                        answerType = "number-array"
                    };

                    string sequentialAnswer = JsonSerializer.Serialize(new[]{ intermediate, total});

                    return CreateQuestion(questionNumber,questionTypeId,"Follow the sequential whole-tens jumps.",sequentialData,sequentialAnswer);
                }

                if (code == "ADD_WHOLE_TENS_THREE_MISSING")
                {
                    int missingIndex = _random.Next(0, 3);

                    int missing = selected[missingIndex];

                    var knownNumbers =
                        selected
                            .Where((value, index) => index != missingIndex)
                            .ToArray();

                    int knownSum = knownNumbers.Sum();

                    bool useSubTotal = _random.Next(2) == 0;

                    if (useSubTotal)
                    {
                        var data = new
                        {
                            questionType = code,
                            format = "subTotalStep",
                            numbers = selected,
                            missingIndex,
                            missingNumber = missing,
                            knownNumbers,
                            knownSum,
                            total,
                            equation =
                                $"{knownNumbers[0]} + ___ + " +
                                $"{knownNumbers[1]} = {total}",
                            subTotalEquation =
                                $"{knownSum} + ___ = {total}",
                            selectionMode = "input",
                            answerType = "number"
                        };

                        return CreateQuestion(questionNumber,questionTypeId,"Combine the known tens first, then find the missing tens.",data,missing.ToString());
                    }

                    var targetData = new
                    {
                        questionType = code,
                        format = "targetSum",
                        target = total,
                        knownNumbers,
                        knownSum,
                        missingNumber = missing,
                        missingIndex,
                        equation =
                            $"Target = {total}. " +
                            $"You have {knownNumbers[0]} " +
                            $"and {knownNumbers[1]}. " +
                            "You need ___ more.",
                        selectionMode = "input",
                        answerType = "number"
                    };

                    return CreateQuestion(questionNumber,questionTypeId,"Find how many more whole tens are needed to reach the target.",targetData,missing.ToString());
                }

                if (code == "ADD_WHOLE_TENS_FOUR")
                {
                    int first = selected[0];
                    int second = selected[1];
                    int third = selected[2];
                    int fourth = selected[3];

                    int pairOneTotal = first + second;
                    int pairTwoTotal = third + fourth;

                    bool canUseFriendlyPairs =
                        (pairOneTotal == 50 || pairOneTotal == 100) &&
                        (pairTwoTotal == 50 || pairTwoTotal == 100);

                    bool useFriendlyPairs =
                        canUseFriendlyPairs && _random.Next(2) == 0;

                    if (useFriendlyPairs)
                    {
                        var data = new
                        {
                            questionType = code,
                            format = "friendlyPairs",
                            numbers = selected,
                            friendlyPairs = new
                            {
                                firstPair = new
                                {
                                    first,
                                    second,
                                    total = pairOneTotal
                                },
                                secondPair = new
                                {
                                    first = third,
                                    second = fourth,
                                    total = pairTwoTotal
                                },
                                equation =
                                    $"({first} + {second}) + " +
                                    $"({third} + {fourth}) = " +
                                    "___ + ___ = ___",
                                total
                            },
                            selectionMode = "input",
                            answerType = "number-array"
                        };

                        string answer = JsonSerializer.Serialize(new[]{ pairOneTotal, pairTwoTotal, total});

                        return CreateQuestion(questionNumber,questionTypeId,"Group the whole tens into friendly pairs and find the total.",data,answer);
                    }

                    var chainData = new
                    {
                        questionType = code,
                        format = "chainAddition",
                        numbers = selected,
                        total,
                        equation =
                            $"{first} + {second} + " +
                            $"{third} + {fourth} = ?",
                        selectionMode = "input",
                        answerType = "number"
                    };

                    return CreateQuestion(questionNumber,questionTypeId,"Add the four whole tens.",chainData,total.ToString());
                }

                if (code == "ADD_WHOLE_TENS_FOUR_MISSING")
                {
                    int missingIndex = _random.Next(0, 4);

                    int missing = selected[missingIndex];

                    var knownNumbers =
                        selected
                            .Where((value, index) => index != missingIndex)
                            .ToArray();

                    int knownSum = knownNumbers.Sum();

                    int rightFirst = _random.Next(1, total / 10);
                    rightFirst *= 10;

                    int rightSecond = total - rightFirst;

                    bool useSimplified = _random.Next(2) == 0;

                    if (useSimplified)
                    {
                        var data = new
                        {
                            questionType = code,
                            format = "simplifiedEquation",
                            numbers = selected,
                            missingIndex,
                            missingNumber = missing,
                            knownNumbers,
                            knownSum,
                            total,
                            equation =
                                $"Combine knowns " +
                                $"({string.Join(" + ", knownNumbers)} = {knownSum}) " +
                                $"→ {knownSum} + ___ = {total}",
                            simplifiedEquation =
                                $"{knownSum} + ___ = {total}",
                            selectionMode = "input",
                            answerType = "number"
                        };

                        return CreateQuestion(questionNumber,questionTypeId,"Combine the known whole tens, then find the missing tens.",data,missing.ToString());
                    }

                    var displayParts =
                        selected
                            .Select((value, index) =>
                                index == missingIndex ? "___" : value.ToString())
                            .ToArray();

                    var balanceData = new
                    {
                        questionType = code,
                        format = "balanceEquation",
                        numbers = selected,
                        missingIndex,
                        missingNumber = missing,
                        total,
                        rightSide = new
                        {
                            first = rightFirst,
                            second = rightSecond,
                            total
                        },
                        equation =
                            $"{displayParts[0]} + " +
                            $"{displayParts[1]} + " +
                            $"{displayParts[2]} + " +
                            $"{displayParts[3]} = " +
                            $"{rightFirst} + {rightSecond}",
                        selectionMode = "input",
                        answerType = "number"
                    };

                    return CreateQuestion(questionNumber,questionTypeId,"Complete the balanced whole-tens equation.",balanceData,missing.ToString());
                }
            }

            if (code == "COMPLETE_NEXT_TEN")
            {
                var candidates =
                    (
                        from number in Enumerable.Range(11, 88)
                        let nextTen = ((number / 10) + 1) * 10
                        let gap = nextTen - number
                        where number % 10 != 0
                        where nextTen <= range.Max
                        where number >= range.Min
                        where gap >= 1
                        where gap <= 9
                        select new
                        {
                            number,
                            nextTen,
                            gap
                        }
                    ).ToList();

                if (candidates.Count == 0)
                {
                    throw new InvalidOperationException(
                        $"No Complete Next Ten questions are available " +
                        $"for range {range.Min}-{range.Max}.");
                }

                Shuffle(candidates);

                var selected =
                    GetUnusedCandidate(
                        candidates,
                        "COMPLETE_NEXT_TEN",
                        x => $"{x.number}:{x.nextTen}",
                        usedGameCombinations);

                bool useDistanceFormat = _random.Next(2) == 0;

                if (useDistanceFormat)
                {
                    var data = new
                    {
                        questionType = code,
                        format = "distanceToBenchmark",
                        currentNumber = selected.number,
                        benchmark = selected.nextTen,
                        gap = selected.gap,
                        equation =
                            $"How far is {selected.number} " +
                            $"from {selected.nextTen}? " +
                            $"{selected.number} + ___ = {selected.nextTen}",
                        selectionMode = "input",
                        answerType = "number"
                    };

                    return CreateQuestion(questionNumber,questionTypeId,"Complete the next ten.",data,selected.gap.ToString());
                }

                var tenFrameData = new
                {
                    questionType = code,
                    format = "tenFrameGap",
                    currentNumber = selected.number,
                    target = selected.nextTen,
                    gap = selected.gap,
                    unitsNeeded = selected.gap,
                    equation =
                        $"You have {selected.number}. " +
                        $"To reach {selected.nextTen}, " +
                        "add ___ units.",
                    selectionMode = "input",
                    answerType = "number"
                };

                return CreateQuestion(questionNumber,questionTypeId,"Find the gap to the next ten.",tenFrameData,selected.gap.ToString());
            }

            if (code == "ADD_BY_COMPLETING_WHOLE_TENS")
            {
                var candidates =
                    (
                        from first in Enumerable.Range(11, 88)
                        from second in Enumerable.Range(2, 8)
                        let nextTen = ((first / 10) + 1) * 10
                        let bridgeAmount = nextTen - first
                        let remainingAmount = second - bridgeAmount
                        let total = first + second
                        where first % 10 != 0
                        where bridgeAmount > 0
                        where remainingAmount > 0
                        where total >= range.Min
                        where total <= range.Max
                        select new
                        {
                            first,
                            second,
                            nextTen,
                            bridgeAmount,
                            remainingAmount,
                            total
                        }
                    ).ToList();

                if (candidates.Count == 0)
                {
                    throw new InvalidOperationException(
                        $"No Add By Completing Whole Tens questions are " +
                        $"available for range {range.Min}-{range.Max}.");
                }

                Shuffle(candidates);

                var selected =
                    GetUnusedCandidate(
                        candidates,
                        "ADD_BY_COMPLETING_WHOLE_TENS",
                        x => $"{x.first}:{x.second}",
                        usedGameCombinations);

                bool useDecomposition = _random.Next(2) == 0;

                if (useDecomposition)
                {
                    var data = new
                    {
                        questionType = code,
                        format = "decomposition",
                        firstNumber = selected.first,
                        secondNumber = selected.second,
                        nextTen = selected.nextTen,
                        bridgeAmount = selected.bridgeAmount,
                        remainingAmount = selected.remainingAmount,
                        total = selected.total,
                        split = new
                        {
                            original = selected.second,
                            first = selected.bridgeAmount,
                            second = selected.remainingAmount,
                            equation =
                                $"{selected.second} = " +
                                $"{selected.bridgeAmount} + " +
                                $"{selected.remainingAmount}"
                        },
                        steps = new[]
                        {
                    new
                    {
                        step = 1,
                        equation =
                            $"{selected.first} + " +
                            $"{selected.bridgeAmount} = " +
                            $"{selected.nextTen}"
                    },
                    new
                    {
                        step = 2,
                        equation =
                            $"{selected.nextTen} + " +
                            $"{selected.remainingAmount} = ___"
                    }
                },
                        selectionMode = "input",
                        answerType = "number"
                    };

                    return CreateQuestion(questionNumber,questionTypeId,$"Break {selected.second} into two parts, make {selected.nextTen}, then finish the addition.",data,selected.total.ToString());
                }

                var fillData = new
                {
                    questionType = code,
                    format = "fillInSteps",
                    firstNumber = selected.first,
                    secondNumber = selected.second,
                    nextTen = selected.nextTen,
                    bridgeAmount = selected.bridgeAmount,
                    remainingAmount = selected.remainingAmount,
                    total = selected.total,
                    equation =
                        $"{selected.first} + {selected.second} = " +
                        $"{selected.first} + ___ + ___ = " +
                        $"{selected.nextTen} + {selected.remainingAmount} = ___",
                    splitEquation =
                        $"{selected.second} = ___ + ___",
                    step1 =
                        $"{selected.first} + ___ = " +
                        $"{selected.nextTen}",
                    step2 =
                        $"{selected.nextTen} + " +
                        $"{selected.remainingAmount} = ___",
                    selectionMode = "input",
                    answerType = "number-array"
                };

                string fillAnswer =
                    JsonSerializer.Serialize(
                        new[]
                        {
                    selected.bridgeAmount,
                    selected.remainingAmount,
                    selected.total
                        });

                return CreateQuestion(questionNumber,questionTypeId,"Fill in each step of the whole-tens addition.",fillData,fillAnswer);
            }

            throw new ArgumentException(
                $"Unsupported Whole Tens question type: {code}");
        }
        private GeneratedQuestion GenerateWholeHundredsAddition(int questionNumber, int questionTypeId, int levelId, int difficultyId, QuestionType questionType, HashSet<string> usedGameCombinations)
        {
            if (questionType == null)
            {
                throw new ArgumentNullException(nameof(questionType));
            }

            if (usedGameCombinations == null)
            {
                throw new ArgumentNullException(nameof(usedGameCombinations));
            }

            string code =
                questionType.Code?
                    .Trim()
                    .ToUpperInvariant()
                ?? string.Empty;

            if (code != "ADD_WHOLE_HUNDREDS" &&
                code != "ADD_WHOLE_HUNDREDS_THREE" &&
                code != "ADD_WHOLE_HUNDREDS_MISSING" &&
                code != "ADD_WHOLE_HUNDREDS_TO_THOUSAND")
            {
                throw new ArgumentException(
                    $"Unsupported whole-hundreds question type: {code}");
            }

            int actualDifficulty = ResolveDifficulty(difficultyId);

            if (!WholeHundredsAdditionDifficultyConfig.ByLevel.TryGetValue(levelId, out var difficultyRanges))
            {
                throw new ArgumentException($"Whole-hundreds difficulty is not configured for level {levelId}.");

            }
            if (actualDifficulty < 1 || actualDifficulty > difficultyRanges.Length)
            {
                throw new ArgumentException($"Difficulty {difficultyId} is not configured " + $"for level {levelId}.");
            }
            DifficultyRange range = difficultyRanges[actualDifficulty - 1];
            int firstWholeHundred = ((range.Min + 99) / 100) * 100;
            int lastWholeHunndred = (range.Max / 100) * 100;

            var wholeHundreds = Enumerable.Range(firstWholeHundred / 100, (lastWholeHunndred / 100) - (firstWholeHundred / 100) + 1).Select(x => x * 100).ToList();
            if (wholeHundreds.Count == 0)
            {
                throw new InvalidOperationException($"Difficulty {difficultyId} is not configured " + $"for level {levelId}.");
            }

            bool isTwoAddends = code == "ADD_WHOLE_HUNDREDS";

            bool isThreeAddends = code == "ADD_WHOLE_HUNDREDS_THREE";

            bool isMissingAddend = code == "ADD_WHOLE_HUNDREDS_MISSING";

            bool isCompleteThousand = code == "ADD_WHOLE_HUNDREDS_TO_THOUSAND";

            int numberCount = isThreeAddends ? 3 : 2;

            int minTotal;
            int maxTotal;

            if (isCompleteThousand)
            {
                minTotal = 1000;
                maxTotal = 1000;
            }

            else
            {
                minTotal = wholeHundreds.Min() * numberCount;
                maxTotal = wholeHundreds.Max() * numberCount;

            }

            Func<int[], bool>? specialValidation =
                null;

            if (isThreeAddends)
            {
                specialValidation =
                    numbers =>
                        numbers[0] + numbers[1] == 1000 ||
                        numbers[0] + numbers[2] == 1000 ||
                        numbers[1] + numbers[2] == 1000;
            }

            if (isCompleteThousand)
            {
                specialValidation =
                    numbers =>
                        numbers.Length == 2 &&
                        numbers[0] + numbers[1] == 1000;
            }

            var candidateList = GenerateUniqueGameCombinations(wholeHundreds, numberCount, minTotal, maxTotal, specialValidation);

            string keyPrefix = isMissingAddend ? "WHOLE_HUNDREDS_MISSING" : code;

            var selected = GetUnusedCandidate(candidateList, keyPrefix, numbers => isCompleteThousand ? string.Join(":", numbers) : string.Join(":", numbers.OrderBy(x => x)), usedGameCombinations);

            int total = selected.Sum();

            if (code == "ADD_WHOLE_HUNDREDS")
            {
                int first = selected[0];
                int second = selected[1];
                int firstHundreds = first / 100;
                int secondHundreds = second / 100;
                int totalHundreds = total / 100;
                int format = _random.Next(4);

                if (format == 0)
                {
                    var data = new
                    {
                        questionType = code,
                        difficulty = actualDifficulty,
                        format = "unitNotation",
                        firstNumber = first,
                        secondNumber = second,
                        firstHundreds,
                        secondHundreds,
                        totalHundreds,
                        total,
                        equation =
                            $"{firstHundreds} hundreds + " +
                            $"{secondHundreds} hundreds = " +
                            "___ hundreds = ___",
                        selectionMode = "input",
                        answerType = "number-array"
                    };

                    string answer =
                        JsonSerializer.Serialize(
                            new[]
                            {
                        totalHundreds,
                        total
                            });

                    return CreateQuestion(questionNumber, questionTypeId, "Add the whole hundreds and complete the unit notation.", data, answer);
                }

                if (format == 1)
                {
                    var data = new
                    {
                        questionType = code,
                        difficulty = actualDifficulty,
                        format = "placeValueBlocks",
                        firstNumber = first,
                        secondNumber = second,
                        firstHundreds,
                        secondHundreds,
                        totalHundreds,
                        total,
                        equation =
                            $"{firstHundreds} hundred-flats + " +
                            $"{secondHundreds} hundred-flats = " +
                            "___ total flats",
                        selectionMode = "input",
                        answerType = "number-array"
                    };

                    string answer =
                        JsonSerializer.Serialize(
                            new[]
                            {
                        totalHundreds,
                        total
                            });

                    return CreateQuestion(
                        questionNumber,
                        questionTypeId,
                        "Stack the hundred blocks and find the total value.",
                        data,
                        answer);
                }

                if (format == 2)
                {
                    var data = new
                    {
                        questionType = code,
                        difficulty = actualDifficulty,
                        format = "currencyVault",
                        firstNumber = first,
                        secondNumber = second,
                        total,
                        firstBills = first / 100,
                        secondBills = second / 100,
                        equation =
                            $"Stack A: {first / 100} $100 bills | " +
                            $"Stack B: {second / 100} $100 bills",
                        question =
                            "What is the total money in the vault?",
                        selectionMode = "input",
                        answerType = "number"
                    };

                    return CreateQuestion(questionNumber, questionTypeId, "Add the two stacks of $100 bills.", data, total.ToString());
                }

                var storyData = new
                {
                    questionType = code,
                    difficulty = actualDifficulty,
                    format = "mysteryChest",
                    story =
                        $"Chest A contains {first} gold coins. " +
                        $"Chest B contains {second} gold coins.",
                    firstNumber = first,
                    secondNumber = second,
                    total,
                    equation =
                        $"Chest A ({first}) + Chest B ({second}) = ___",
                    question =
                        "What is the total loot inside the vault?",
                    selectionMode = "input",
                    answerType = "number"
                };

                return CreateQuestion(questionNumber, questionTypeId, "Open the Mystery Chest and find the total loot.", storyData, total.ToString());
            }

            if (code == "ADD_WHOLE_HUNDREDS_THREE")
            {
                int first = selected[0];
                int second = selected[1];
                int third = selected[2];
                int format = _random.Next(4);

                int friendlyFirst = 0;
                int friendlySecond = 0;
                int friendlyRemaining = 0;

                if (first + second == 1000)
                {
                    friendlyFirst = first;
                    friendlySecond = second;
                    friendlyRemaining = third;
                }
                else if (first + third == 1000)
                {
                    friendlyFirst = first;
                    friendlySecond = third;
                    friendlyRemaining = second;
                }
                else
                {
                    friendlyFirst = second;
                    friendlySecond = third;
                    friendlyRemaining = first;
                }

                if (format == 0)
                {
                    int friendlyTotal =
                        friendlyFirst + friendlySecond;

                    var data = new
                    {
                        questionType = code,
                        difficulty = actualDifficulty,
                        format = "friendlyThousandBridge",
                        numbers = selected,
                        firstPair = new
                        {
                            first = friendlyFirst,
                            second = friendlySecond,
                            total = friendlyTotal
                        },
                        remaining = friendlyRemaining,
                        total,
                        equation =
                            $"({friendlyFirst} + {friendlySecond}) + " +
                            $"{friendlyRemaining} = ___ + " +
                            $"{friendlyRemaining} = ___",
                        selectionMode = "input",
                        answerType = "number-array"
                    };

                    string answer =
                        JsonSerializer.Serialize(
                            new[]
                            {
                        friendlyTotal,
                        total
                            });

                    return CreateQuestion(questionNumber, questionTypeId, "Group friendly hundreds to make 1,000, then add the remaining hundreds.", data, answer);
                }

                if (format == 1)
                {
                    int stepOne =
                        first + second;

                    var data = new
                    {
                        questionType = code,
                        difficulty = actualDifficulty,
                        format = "sequentialStepMap",
                        numbers = selected,
                        first,
                        second,
                        third,
                        stepOne,
                        total,
                        equation =
                            $"{first} → +{second} → ___ → +{third} → ___",
                        selectionMode = "input",
                        answerType = "number-array"
                    };

                    string answer =
                        JsonSerializer.Serialize(
                            new[]
                            {
                        stepOne,
                        total
                            });

                    return CreateQuestion(questionNumber, questionTypeId, "Follow the hundreds step by step and find the final total.", data, answer);
                }

                if (format == 2)
                {
                    var data = new
                    {
                        questionType = code,
                        difficulty = actualDifficulty,
                        format = "targetScoreboard",
                        levels = new[]
                        {
                    first,
                    second,
                    third
                },
                        total,
                        equation =
                            $"{first} + {second} + {third} = ___",
                        question =
                            "Can you combine all three power boosters to hit the target?",
                        selectionMode = "input",
                        answerType = "number"
                    };

                    return CreateQuestion(questionNumber, questionTypeId, "Combine all three hundreds and find the grand total score.", data, total.ToString());
                }

                var storyData = new
                {
                    questionType = code,
                    difficulty = actualDifficulty,
                    format = "spaceRocketMission",
                    fuelLevelOne = first,
                    fuelLevelTwo = second,
                    boosterPower = third,
                    total,
                    story =
                        $"Fuel Level 1 gives {first} km. " +
                        $"Fuel Level 2 gives {second} km. " +
                        $"The booster adds {third} km.",
                    equation =
                        $"({first} + {third}) + {second} = ___",
                    question =
                        "Can you combine all three power boosters to hit the galaxy target?",
                    selectionMode = "input",
                    answerType = "number"
                };

                return CreateQuestion(questionNumber, questionTypeId, "Combine the three rocket power sources.", storyData, total.ToString());
            }

            if (code == "ADD_WHOLE_HUNDREDS_MISSING")
            {
                int missingIndex = _random.Next(0, 2);
                int missing = selected[missingIndex];
                int known = selected[missingIndex == 0 ? 1 : 0];
                int format = _random.Next(4);

                if (format == 0)
                {
                    var data = new
                    {
                        questionType = code,
                        difficulty = actualDifficulty,
                        format = "balanceScale",
                        knownNumber = known,
                        missingNumber = missing,
                        total,
                        equation =
                            $"{known} + ___ = {total}",
                        question =
                            "What weight is needed to balance the scale?",
                        selectionMode = "input",
                        answerType = "number"
                    };

                    return CreateQuestion(questionNumber, questionTypeId, "Find the missing hundreds needed to balance the scale.", data, missing.ToString());
                }

                if (format == 1)
                {
                    var data = new
                    {
                        questionType = code,
                        difficulty = actualDifficulty,
                        format = "digitalProgressMeter",
                        currentProgress = known,
                        goal = total,
                        missingNumber = missing,
                        equation =
                            $"{known} + ___ = {total}",
                        question =
                            "How many more points are needed to reach the goal?",
                        selectionMode = "input",
                        answerType = "number"
                    };

                    return CreateQuestion(
                        questionNumber,
                        questionTypeId,
                        "Find the remaining points needed to reach the goal.",
                        data,
                        missing.ToString());
                }

                if (format == 2)
                {
                    int knownHundreds = known / 100;
                    int totalHundreds = total / 100;
                    int missingHundreds = missing / 100;

                    var data = new
                    {
                        questionType = code,
                        difficulty = actualDifficulty,
                        format = "hundredsCountGap",
                        known,
                        total,
                        knownHundreds,
                        totalHundreds,
                        missingHundreds,
                        equation =
                            $"{knownHundreds} hundreds + ___ hundreds = " +
                            $"{totalHundreds} hundreds",
                        selectionMode = "input",
                        answerType = "number-array"
                    };

                    string answer =
                        JsonSerializer.Serialize(
                            new[]
                            {
                        missingHundreds,
                        missing
                            });

                    return CreateQuestion(questionNumber, questionTypeId, "Count the missing hundreds needed to reach the target.", data, answer);
                }

                var storyData = new
                {
                    questionType = code,
                    difficulty = actualDifficulty,
                    format = "secretCodeLock",
                    currentEnergy = known,
                    targetEnergy = total,
                    missingEnergy = missing,
                    story =
                        $"The door needs {total} energy points. " +
                        $"The generator already has {known} points.",
                    equation =
                        $"{known} + ___ = {total}",
                    question =
                        "How many more energy points must you inject to escape?",
                    selectionMode = "input",
                    answerType = "number"
                };

                return CreateQuestion(
                    questionNumber,
                    questionTypeId,
                    "Find the missing energy needed to unlock the secret code.",
                    storyData,
                    missing.ToString());
            }

            if (code == "ADD_WHOLE_HUNDREDS_TO_THOUSAND")
            {
                int current = selected[0];
                int missing = selected[1];
                int currentHundreds = current / 100;
                int missingHundreds = missing / 100;
                int format = _random.Next(4);

                if (format == 0)
                {
                    var data = new
                    {
                        questionType = code,
                        difficulty = actualDifficulty,
                        format = "thousandMilestoneBridge",
                        current,
                        target = 1000,
                        missing,
                        currentHundreds,
                        missingHundreds,
                        equation =
                            $"{current} + ___ = 1000",
                        hundredsEquation =
                            $"({currentHundreds} + ___) hundreds = 10 hundreds",
                        selectionMode = "input",
                        answerType = "number-array"
                    };

                    string answer =
                        JsonSerializer.Serialize(
                            new[]
                            {
                        missingHundreds,
                        missing
                            });

                    return CreateQuestion(
                        questionNumber,
                        questionTypeId,
                        "Build the 1,000 milestone by completing the missing hundreds.",
                        data,
                        answer);
                }

                if (format == 1)
                {
                    var data = new
                    {
                        questionType = code,
                        difficulty = actualDifficulty,
                        format = "thousandPointGauge",
                        score = current,
                        target = 1000,
                        distance = missing,
                        equation =
                            $"{current} + ___ = 1000",
                        question =
                            "How far are you from the 1,000-point target?",
                        selectionMode = "input",
                        answerType = "number"
                    };

                    return CreateQuestion(
                        questionNumber,
                        questionTypeId,
                        "Find the distance needed to reach 1,000.",
                        data,
                        missing.ToString());
                }

                if (format == 2)
                {
                    var data = new
                    {
                        questionType = code,
                        difficulty = actualDifficulty,
                        format = "tenFrameHundreds",
                        totalBlocks = 10,
                        filledBlocks = currentHundreds,
                        emptyBlocks = missingHundreds,
                        blockValue = 100,
                        current,
                        target = 1000,
                        missing,
                        equation =
                            $"{currentHundreds} blocks + ___ blocks = 10 blocks",
                        selectionMode = "input",
                        answerType = "number-array"
                    };

                    string answer =
                        JsonSerializer.Serialize(
                            new[]
                            {
                        missingHundreds,
                        missing
                            });

                    return CreateQuestion(
                        questionNumber,
                        questionTypeId,
                        "Fill the empty hundred blocks until the frame reaches 1,000.",
                        data,
                        answer);
                }

                var storyData = new
                {
                    questionType = code,
                    difficulty = actualDifficulty,
                    format = "bossLevel1000",
                    currentHP = current,
                    targetHP = 1000,
                    missingPower = missing,
                    story =
                        $"The Final Dragon Boss requires 1,000 HP. " +
                        $"Your magic shield currently has {current} HP.",
                    equation =
                        $"{current} + ___ = 1000",
                    question =
                        "How much power mana must you absorb to trigger the 1,000 HP Super Shield?",
                    selectionMode = "input",
                    answerType = "number"
                };

                return CreateQuestion(
                    questionNumber,
                    questionTypeId,
                    "Complete the magic shield to reach 1,000 HP.",
                    storyData,
                    missing.ToString());
            }

            throw new InvalidOperationException(
                $"Unsupported whole-hundreds question code: {code}");
        }
        private GeneratedQuestion GenerateVerticalAddition(int questionNumber, int questionTypeId, int levelId, int difficultyId, QuestionType questionType, HashSet<string> usedGameCombinations)
        {
            string code = questionType.Code?.Trim().ToUpperInvariant() ?? string.Empty;

            int digitCount = code.Contains("VERTICAL_ADD_TWO") ? 2 : code.Contains("VERTICAL_ADD_THREE") ? 3 : code.Contains("VERTICAL_ADD_FOURE")
                            ? 4 : throw new ArgumentException($"Unsupported vertical addition type: {code}");

            bool requireCarry = code.EndsWith("_WITH_CARRY") || code.EndsWith("_CARRY");

            int actualDifficulty = ResolveDifficulty(difficultyId);

            if (!VerticalAdditionDifficultyConfig
                    .ByLevelAndDigits
                    .TryGetValue(levelId, out var digitRanges))
            {
                throw new ArgumentException(
                    $"Vertical addition is not configured for level {levelId}.");
            }

            if (!digitRanges.TryGetValue(
                    digitCount,
                    out var difficultyRanges))
            {
                throw new ArgumentException(
                    $"Vertical addition with {digitCount} digits " +
                    $"is not configured for level {levelId}.");
            }

            if (actualDifficulty < 1 ||
                actualDifficulty > difficultyRanges.Length)
            {
                throw new ArgumentException(
                    $"Difficulty {actualDifficulty} is not configured " +
                    $"for {digitCount}-digit addition at level {levelId}.");
            }

            DifficultyRange range = difficultyRanges[actualDifficulty - 1];

            var result = GenerateVerticalOperands(range, digitCount, requireCarry, code, usedGameCombinations);

            var data = new
            {
                questionType = "verticalAddition",
                digitCount,
                carryMode = requireCarry ? "withCarry" : "withoutCarry",
                firstNumber = result.first,
                secondNumber = result.second,
                total = result.total,
                carryCount = result.carryCount,
                operatorSymbol = "+",
                vertical = new
                {
                    top = result.first.ToString(),
                    bottom = result.second.ToString(),
                    answer = (int?)null
                },

                equation = $"{result.first} + {result.second} = ?",
                selectionMode = "input",
                answerType = "number"
            };

            return CreateQuestion(questionNumber, questionTypeId, "Add the numbers vertically and write the total.", data, result.total.ToString());
        }
        private GeneratedQuestion GenerateAdditionPath(int questionNumber, int questionTypeId, int levelId, int difficultyId, QuestionType questionType, HashSet<string> usedGameCombinations)
        {

            if (!AdditionDifficultyConfig.ByGrade.TryGetValue(levelId, out var difficultyRanges))
            {
                throw new ArgumentException($"Addition path is not configured for level {levelId}.");
            }

            int actualDifficulty = ResolveDifficulty(difficultyId);

            if (actualDifficulty < 1 || actualDifficulty > difficultyRanges.Length)
            {
                throw new ArgumentException(
                    $"Difficulty {difficultyId} is not configured " +
                    $"for level {levelId}.");
            }

            DifficultyRange range = difficultyRanges[actualDifficulty - 1];

            const int nodeCount = 6;
            const int operationCount = 6;
            const int maxAttempts = 100;

            var values = new List<int>();
            var operations = new List<int>();
            int finishValue = 0;
            bool generated = false;

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                values.Clear();
                operations.Clear();

                int startValue = _random.Next(range.Min, range.Max + 1);

                values.Add(startValue);

                for (int i = 1; i < nodeCount; i++)
                {
                    int nextValue;

                    do
                    {
                        nextValue = _random.Next(range.Min, range.Max + 1);
                    }
                    while (nextValue == values[^1]);

                    values.Add(nextValue);
                }


                do
                {
                    finishValue = _random.Next(range.Min, range.Max + 1);
                }
                while (finishValue == values[^1]);


                for (int i = 0; i < nodeCount - 1; i++)
                {
                    operations.Add(values[i + 1] - values[i]);
                }

                operations.Add(finishValue - values[^1]);
                if (operations.Any(x => x == 0))
                {
                    continue;
                }

                string key =
                    $"{questionType.Code}:" +
                    $"{string.Join(",", values)}:" +
                    $"{finishValue}";

                if (usedGameCombinations.Contains(key))
                {
                    continue;
                }

                usedGameCombinations.Add(key);
                generated = true;
                break;
            }

            if (!generated)
            {
                throw new InvalidOperationException(
                    $"Unable to generate a unique addition path " +
                    $"for level {levelId}, " +
                    $"difficulty {actualDifficulty}, " +
                    $"range {range.Min}-{range.Max}.");
            }

            var nodes = new List<object>();

            for (int i = 0; i < nodeCount; i++)
            {
                char letter = (char)('A' + i);

                bool isStart = i == 0;

                nodes.Add(new
                {
                    id = $"node-{letter}",
                    label = $"Node {letter}",
                    value = isStart ? values[i].ToString() : "?",
                    actualValue = values[i],
                    isStart,
                    isMissing = !isStart
                });
            }


            var finish = new
            {
                id = "finish",
                label = "Finish",
                value = "?",
                actualValue = finishValue,
                isFinish = true,
                isMissing = true
            };


            var paths = new List<object>();

            for (int i = 0; i < operationCount; i++)
            {
                int operation = operations[i];
                string from = $"node-{(char)('A' + i)}";
                string to = i < nodeCount - 1 ? $"node-{(char)('A' + i + 1)}" : "finish";
                bool isAddition = operation > 0;

                paths.Add(new
                {
                    from,
                    to,
                    operation = isAddition ? $"+{operation}" : operation.ToString(),
                    operationValue = Math.Abs(operation),
                    operationType = isAddition ? "add" : "subtract",
                    fromValue = i < nodeCount ? values[i] : finishValue,
                    toValue = i < nodeCount - 1 ? values[i + 1] : finishValue
                });
            }

            var answers = new List<object>();

            for (int i = 1; i < nodeCount; i++)
            {
                char letter = (char)('A' + i);

                answers.Add(new
                {
                    nodeId = $"node-{letter}",
                    answer = values[i]
                });
            }
            answers.Add(new
            {
                nodeId = "finish",
                answer = finishValue
            });
            var data = new
            {
                questionType = "additionPath",
                startNode = "node-A",
                finishNode = "finish",
                nodeCount,
                operationCount,
                nodes,
                finish,
                paths,
                startValue = values[0],
                finalValue = finishValue,
                range = new
                {
                    min = range.Min,
                    max = range.Max
                },
                difficulty = actualDifficulty,
                selectionMode = "input",
                answerType = "number",
                answers
            };
            return CreateQuestion(questionNumber, questionTypeId, "Follow the path and complete the missing numbers.", data, finishValue.ToString());
        }
    }
}
