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
    public partial class Grade3WorksheetGenerationService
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
      
       
      

        //chnage need below function inside
     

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

        private GeneratedQuestion GenerateWholeTensAddition(int questionNumber, int questionTypeId, int levelId, int difficultyId, QuestionType questionType, HashSet<string> usedGameCombinations)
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

                int minTotal = Math.Max(range.Min, numberCount * wholeTens.Min());

                int maxTotal = Math.Min(range.Max, numberCount * wholeTens.Max());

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

                var candidateList = GenerateUniqueGameCombinations(wholeTens, numberCount, minTotal, maxTotal, specialValidation);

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

                        return CreateQuestion(questionNumber, questionTypeId, "Add the whole tens and complete the unit notation.", data, answer);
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

                    return CreateQuestion(questionNumber, questionTypeId, "Add the whole tens using vertical alignment.", verticalData, total.ToString());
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

                    return CreateQuestion(questionNumber, questionTypeId, "Find the missing whole-tens part.", partWholeData, missing.ToString());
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

                        return CreateQuestion(questionNumber, questionTypeId, "Group the friendly pair to make 100, then add the remaining tens.", data, total.ToString());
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

                    string sequentialAnswer = JsonSerializer.Serialize(new[] { intermediate, total });

                    return CreateQuestion(questionNumber, questionTypeId, "Follow the sequential whole-tens jumps.", sequentialData, sequentialAnswer);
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

                        return CreateQuestion(questionNumber, questionTypeId, "Combine the known tens first, then find the missing tens.", data, missing.ToString());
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

                    return CreateQuestion(questionNumber, questionTypeId, "Find how many more whole tens are needed to reach the target.", targetData, missing.ToString());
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

                        string answer = JsonSerializer.Serialize(new[] { pairOneTotal, pairTwoTotal, total });

                        return CreateQuestion(questionNumber, questionTypeId, "Group the whole tens into friendly pairs and find the total.", data, answer);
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

                    return CreateQuestion(questionNumber, questionTypeId, "Add the four whole tens.", chainData, total.ToString());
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

                        return CreateQuestion(questionNumber, questionTypeId, "Combine the known whole tens, then find the missing tens.", data, missing.ToString());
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

                    return CreateQuestion(questionNumber, questionTypeId, "Complete the balanced whole-tens equation.", balanceData, missing.ToString());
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

                    return CreateQuestion(questionNumber, questionTypeId, "Complete the next ten.", data, selected.gap.ToString());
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

                return CreateQuestion(questionNumber, questionTypeId, "Find the gap to the next ten.", tenFrameData, selected.gap.ToString());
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

                    return CreateQuestion(questionNumber, questionTypeId, $"Break {selected.second} into two parts, make {selected.nextTen}, then finish the addition.", data, selected.total.ToString());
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

                return CreateQuestion(questionNumber, questionTypeId, "Fill in each step of the whole-tens addition.", fillData, fillAnswer);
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
        private GeneratedQuestion GenerateTwinChannelDataSieve(int questionNumber, int questionTypeId, int levelId, int difficultyId, QuestionType questionType, HashSet<string> usedGameCombinations)
        {
            string code = questionType.Code?.Trim().ToUpperInvariant() ?? string.Empty;

            if (code != "TWIN_CHANNEL_MISSING" &&
                code != "TWIN_CHANNEL_BALANCE")
            {
                throw new ArgumentException(
                    $"Unsupported twin-channel question type: {code}");
            }

            int actualDifficulty = ResolveDifficulty(difficultyId);

            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, actualDifficulty);

            const int maxAttempts = 5000;

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                int alphaFirst = _random.Next(range.Min, range.Max + 1);

                int alphaSecond = _random.Next(range.Min, range.Max + 1);

                int betaFirst;
                int betaSecond;
                int missingNumber;
                int alphaSubtotal;
                int betaSubtotal;
                int target;

                if (code == "TWIN_CHANNEL_MISSING")
                {
                    betaFirst = _random.Next(range.Min, range.Max + 1);
                    betaSecond = _random.Next(range.Min, range.Max + 1);
                    missingNumber = _random.Next(range.Min, range.Max + 1);
                    alphaSubtotal = alphaFirst + missingNumber;
                    betaSubtotal = betaFirst + betaSecond;
                    target = alphaSubtotal + betaSubtotal;
                }
                else
                {
                    alphaSubtotal = alphaFirst + alphaSecond;
                    target = alphaSubtotal;
                    int minimumBetaFirst = range.Min;
                    int maximumBetaFirst = Math.Min(range.Max, target - range.Min);
                    if (maximumBetaFirst < minimumBetaFirst)
                    {
                        continue;
                    }
                    betaFirst = _random.Next(minimumBetaFirst, maximumBetaFirst + 1);

                    missingNumber = target - betaFirst;

                    if (missingNumber < range.Min ||
                        missingNumber > range.Max)
                    {
                        continue;
                    }

                    betaSecond = missingNumber;

                    betaSubtotal = betaFirst + betaSecond;

                    if (betaSubtotal != alphaSubtotal)
                    {
                        continue;
                    }
                }

                string uniqueKey = $"{code}:" + $"{levelId}:" + $"{actualDifficulty}:" + $"{alphaFirst}:" + $"{alphaSecond}:" + $"{betaFirst}:" + $"{betaSecond}:" + $"{missingNumber}:" + $"{target}";

                if (!usedGameCombinations.Add(uniqueKey))
                {
                    continue;
                }

                if (code == "TWIN_CHANNEL_MISSING")
                {
                    var data = new
                    {
                        questionType = "twinChannelMissing",
                        difficulty = actualDifficulty,
                        channelAlpha = new
                        {
                            name = "Alpha",
                            symbol = "α",
                            numbers = new int?[]
                           {
                                alphaFirst,
                                null
                           },
                            subtotal = (int?)null
                        },

                        channelBeta = new
                        {
                            name = "Beta",
                            symbol = "β",
                            numbers = new int?[]
                            {
                                betaFirst,
                                betaSecond
                            },
                            subtotal = (int?)null
                        },

                        mergeHub = new
                        {
                            label = "MERGE HUB",
                            icon = "🔗"
                        },

                        systemLog = new
                        {
                            label = "SYSTEM LOG LOCK",
                            target
                        },

                        missingPosition = "channelAlpha",
                        missingIndex = 1,

                        equation =
                            $"({alphaFirst} + ?) + " +
                            $"({betaFirst} + {betaSecond}) = {target}",

                        selectionMode = "input",
                        answerType = "number",

                        hint =
                            $"First calculate the Beta subtotal: " +
                            $"{betaFirst} + {betaSecond}. " +
                            $"Then use {target} to find the missing Alpha number.",

                        explanation =
                            $"{alphaFirst} + {missingNumber} = {alphaSubtotal}; " +
                            $"{betaFirst} + {betaSecond} = {betaSubtotal}; " +
                            $"{alphaSubtotal} + {betaSubtotal} = {target}."
                    };

                    return CreateQuestion(questionNumber, questionTypeId, "Find the missing number and unlock the system.", data, missingNumber.ToString());
                }

                var balanceData = new
                {
                    questionType = "twinChannelBalance",

                    difficulty = actualDifficulty,

                    channelAlpha = new
                    {
                        name = "Alpha",
                        symbol = "α",
                        numbers = new[]
                        {
                    alphaFirst,
                    alphaSecond
                },
                        subtotal = (int?)null
                    },

                    channelBeta = new int?[]
                    {
                betaFirst,
                null
                    },

                    mergeHub = new
                    {
                        label = "BALANCE HUB",
                        icon = "⚖️"
                    },

                    systemLog = new
                    {
                        label = "BALANCE TARGET",
                        target
                    },

                    missingPosition = "channelBeta",
                    missingIndex = 1,

                    equation =
                        $"{alphaFirst} + {alphaSecond} = " +
                        $"{betaFirst} + ?",

                    selectionMode = "input",
                    answerType = "number",

                    hint =
                        $"Alpha subtotal is {alphaSubtotal}. " +
                        $"Find the missing Beta value so both channels are equal.",

                    explanation =
                        $"{alphaFirst} + {alphaSecond} = {alphaSubtotal}; " +
                        $"{betaFirst} + {missingNumber} = {betaSubtotal}. " +
                        "Both channels are balanced."
                };

                return CreateQuestion(
                    questionNumber,
                    questionTypeId,
                    "Balance both data channels and unlock the system.",
                    balanceData,
                    missingNumber.ToString());
            }

            throw new InvalidOperationException(
                $"Unable to generate enough unique Twin-Channel " +
                $"questions for level {levelId}, difficulty {actualDifficulty}, " +
                $"range {range.Min}-{range.Max}. " +
                $"Requested question count may exceed the available unique combinations.");
        }
        private GeneratedQuestion GenerateGridMysteryCoordinateAddition(int questionNumber, int questionTypeId, int levelId, int difficultyId, HashSet<string> usedGameCombinations)
        {
            int actualDifficulty = ResolveDifficulty(difficultyId);

            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, actualDifficulty);

            const int maxAttempts = 5000;

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                int rowXCol1 = _random.Next(range.Min, range.Max + 1);
                int rowXCol2 = _random.Next(range.Min, range.Max + 1);
                int rowYCol1 = _random.Next(range.Min, range.Max + 1);
                int rowYCol2 = _random.Next(range.Min, range.Max + 1);

                var cells = new[]
                {
            new
            {
                row = "X",
                column = 1,
                value = rowXCol1
            },

            new
            {
                row = "X",
                column = 2,
                value = rowXCol2
            },

            new
            {
                row = "Y",
                column = 1,
                value = rowYCol1
            },

            new
            {
                row = "Y",
                column = 2,
                value = rowYCol2
            }
        }.ToList();

                Shuffle(cells);

                var firstClue = cells[0];

                var secondClue = cells[1];

                var mysteryCell = cells[2];

                int target = firstClue.value + mysteryCell.value + secondClue.value;

                string uniqueKey =
                    $"GRID_MYSTERY_COORDINATE_ADDITION:" +
                    $"{levelId}:" +
                    $"{actualDifficulty}:" +
                    $"{rowXCol1}:" +
                    $"{rowXCol2}:" +
                    $"{rowYCol1}:" +
                    $"{rowYCol2}:" +
                    $"FIRST:{firstClue.row}:{firstClue.column}:" +
                    $"SECOND:{secondClue.row}:{secondClue.column}:" +
                    $"MYSTERY:{mysteryCell.row}:{mysteryCell.column}";

                if (!usedGameCombinations.Add(uniqueKey))
                {
                    continue;
                }

                string mysteryCoordinate =
                    $"ROW {mysteryCell.row}, COL {mysteryCell.column}";

                var data = new
                {
                    questionType = "gridMysteryCoordinateAddition",

                    difficulty = actualDifficulty,

                    grid = new
                    {
                        columns = new[]
                        {
                        "COLUMN 1",
                        "COLUMN 2"
                        },

                        rows = new[]{ new
                    {
                        label = "ROW X",
                        values = new[]
                        {
                            rowXCol1,
                            rowXCol2
                        }
                    },

                    new
                    {
                        label = "ROW Y",
                        values = new[]
                        {
                            rowYCol1,
                            rowYCol2
                        }
                    }
                }
                    },

                    masterRegistryClue =
                        $"[ ROW {firstClue.row}, COL {firstClue.column} ] + " +
                        $"[ MYSTERY ] + " +
                        $"[ ROW {secondClue.row}, COL {secondClue.column} ] = " +
                        $"{target}",

                    clue = new
                    {
                        first = new
                        {
                            row = firstClue.row,
                            column = firstClue.column,
                            value = firstClue.value
                        },

                        mystery = new
                        {
                            row = mysteryCell.row,
                            column = mysteryCell.column,
                            value = (int?)null
                        },

                        second = new
                        {
                            row = secondClue.row,
                            column = secondClue.column,
                            value = secondClue.value
                        },

                        target
                    },

                    tasks = new
                    {
                        task1 =
                            $"{firstClue.value} + ? + " +
                            $"{secondClue.value} = {target}",

                        task2 =
                            "Solve the missing value.",

                        task3 =
                            "Write the missing coordinate address key."
                    },

                    missingValue = (int?)null,

                    missingPosition = new
                    {
                        row = mysteryCell.row,
                        column = mysteryCell.column
                    },

                    correctCoordinate = mysteryCoordinate,

                    selectionMode = "input",

                    answerType = "number-and-coordinate"
                };

                string answer =
                    JsonSerializer.Serialize(
                        new
                        {
                            value = mysteryCell.value,
                            coordinate = mysteryCoordinate
                        });

                return CreateQuestion(questionNumber, questionTypeId, "Decode the registry, solve the mystery value, and find its coordinate.", data, answer);
            }

            throw new InvalidOperationException(
                $"Unable to generate a unique grid mystery " +
                $"coordinate addition question for level {levelId}, " +
                $"difficulty {actualDifficulty}, " +
                $"range {range.Min}-{range.Max}.");
        }
        private GeneratedQuestion GenerateThresholdWallSpillover(int questionNumber, int questionTypeId, int levelId, int difficultyId, HashSet<string> usedGameCombinations)
        {
            int actualDifficulty = ResolveDifficulty(difficultyId);

            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, actualDifficulty);

            const int maxAttempts = 5000;

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                int startValue = _random.Next(range.Min, range.Max + 1);

                int maximumAddValue = range.Max - startValue + 1;

                if (maximumAddValue < 2)
                    continue;

                int addValue = _random.Next(2, maximumAddValue + 1);

                int threshold;

                int possibleThresholdStep = _random.Next(1, addValue);

                threshold = startValue + possibleThresholdStep;

                int distanceToWall = threshold - startValue;

                int spilloverValue = addValue - distanceToWall;

                if (distanceToWall <= 0)
                    continue;

                if (spilloverValue <= 0)
                    continue;

                int finalValue = threshold + spilloverValue;

                string uniqueKey =
                    $"THRESHOLD_WALL_SPILLOVER:" +
                    $"{levelId}:" +
                    $"{actualDifficulty}:" +
                    $"{startValue}:" +
                    $"{addValue}:" +
                    $"{threshold}";

                if (!usedGameCombinations.Add(uniqueKey))
                    continue;

                var path = new List<object>();

                for (int step = 1; step <= distanceToWall; step++)
                {
                    path.Add(new
                    {
                        step,
                        value = startValue + step,
                        zone = "path",
                        collected = true,
                        coinValue = 1
                    });
                }

                for (int step = 1; step <= spilloverValue; step++)
                {
                    path.Add(new
                    {
                        step = distanceToWall + step,
                        value = threshold + step,
                        zone = "spillover",
                        collected = true,
                        coinValue = 1
                    });
                }

                string equation =
                    $"{startValue} + {addValue} = " +
                    $"({startValue} + [ {distanceToWall} ]) + {spilloverValue} = " +
                    $"{threshold} + {spilloverValue}";

                var data = new
                {
                    questionType = "thresholdWallSpillover",
                    difficulty = actualDifficulty,

                    startingValue = startValue,

                    thresholdWall = new
                    {
                        value = threshold,
                        label = "THRESHOLD WALL"
                    },

                    addition = new
                    {
                        total = addValue,
                        distanceToWall,
                        spillover = spilloverValue
                    },

                    remainderDeflection = new
                    {
                        value = spilloverValue,
                        label = "Remainder Deflection"
                    },

                    terminalSpilloverZone = new
                    {
                        value = finalValue,
                        label = "TERMINAL SPILLOVER ZONE"
                    },

                    equation,

                    strategy = new
                    {
                        firstStep = $"{threshold} - {startValue}",
                        distanceToWall,
                        secondStep = $"{addValue} - {distanceToWall}",
                        spilloverValue
                    },

                    path,

                    animation = new
                    {
                        enabled = true,
                        startValue,
                        threshold,
                        finalValue,

                        movement = new
                        {
                            direction = "forward",
                            moveAutomatically = true,
                            collectCoins = true,
                            coinValue = 1,
                            pauseAtWall = true,
                            pauseAtWallMilliseconds = 700
                        },

                        phases = new[]
                        {
                    new
                    {
                        phase = 1,
                        name = "MOVE_TO_WALL",
                        steps = distanceToWall,
                        from = startValue,
                        to = threshold
                    },
                    new
                    {
                        phase = 2,
                        name = "SPILLOVER",
                        steps = spilloverValue,
                        from = threshold,
                        to = finalValue
                    }
                }
                    },

                    task1 = new
                    {
                        label = "Distance to Wall",
                        question = $"How many steps does the kid need to reach {threshold}?",
                        answerType = "number"
                    },

                    task2 = new
                    {
                        label = "Missing Number",
                        question = $"Find the missing number in {equation}.",
                        answerType = "number"
                    },

                    selectionMode = "input",
                    answerType = "number",

                    hint =
                        $"First find the distance from {startValue} to {threshold}. " +
                        $"Then find how much of {addValue} remains after reaching the wall."
                };

                int missingNumber = distanceToWall;

                var answer = JsonSerializer.Serialize(new
                {
                    distanceToWall,
                    missingNumber,
                    spilloverValue,
                    finalValue
                });

                return CreateQuestion(questionNumber, questionTypeId, "Help the kid reach the threshold wall, collect the coins, and find the missing number.", data, answer);
            }

            throw new InvalidOperationException($"Unable to generate a unique threshold wall spillover " + $"question for level {levelId}, " + $"difficulty {actualDifficulty}, " + $"range {range.Min}-{range.Max}.");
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
