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
    public partial class Grade1WorksheetGenerationService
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
        private GeneratedQuestion GenerateBridgeTen(int questionNumber, int questionTypeId, int difficultyId, string? visualStyleName, List<string> visualIcons)
        {
            int first;
            int second;
            int bridgeAmount;
            int reaminingAmmount;
            int total;
            switch (difficultyId)
            {
                case 1:
                    first = _random.Next(4, 9);
                    bridgeAmount = 10 - first;
                    reaminingAmmount = _random.Next(1, 3);
                    second = bridgeAmount + reaminingAmmount;
                    total = first + second;
                    break;
                case 2:
                    first = _random.Next(6, 10);
                    bridgeAmount = 10 - first;
                    reaminingAmmount = _random.Next(1, 4);
                    second = bridgeAmount + reaminingAmmount;
                    total = first + second;
                    break;

                case 3:
                    first = _random.Next(6, 10);
                    bridgeAmount = 10 - first;
                    reaminingAmmount = _random.Next(2, 5);
                    second = bridgeAmount + reaminingAmmount;
                    total = first + second;
                    break;

                case 4:
                    {
                        int selectedDifficulty = _random.Next(1, 4);
                        if (selectedDifficulty == 1)
                        {
                            first = _random.Next(4, 9);
                            bridgeAmount = 10 - first;
                            reaminingAmmount = _random.Next(1, 3);
                        }
                        else if (selectedDifficulty == 2)
                        {
                            first = _random.Next(6, 10);
                            bridgeAmount = 10 - first;
                            reaminingAmmount = _random.Next(1, 4);
                        }
                        else
                        {
                            first = _random.Next(6, 10);
                            bridgeAmount = 10 - first;
                            reaminingAmmount = _random.Next(2, 5);
                        }
                        second = bridgeAmount + reaminingAmmount;
                        total = first + second;
                        break;
                    }
                default:
                    first = 8;
                    bridgeAmount = 2;
                    reaminingAmmount = 3;
                    second = 5;
                    total = 13;
                    break;

            }
            string normalizedVisualStyle = visualStyleName;
            if (string.IsNullOrWhiteSpace(normalizedVisualStyle))
            {
                normalizedVisualStyle = "shapes";
            }
            string icon = GetDatabaseVisualIcon(visualIcons, questionNumber);
            var tenFrame = Enumerable.Range(1, 10)
                                     .Select(index => new
                                     {
                                         index,
                                         filled = index <= first,
                                         group = index <= first ? "first" : "empty"
                                     })
                                     .ToList();

            var firstGroup = Enumerable.Repeat(icon, first).ToList();
            var bridgeGroup = Enumerable.Repeat(icon, bridgeAmount).ToList();
            var reaminingGroup = Enumerable.Repeat(icon, reaminingAmmount).ToList();

            var data = new
            {
                questionType = "bridgeTen",
                visualType = "tenFrame",
                visualStyle = normalizedVisualStyle,
                icon,
                firstNumber = first,
                secondNumber = second,
                bridgeAmount,
                reaminingAmmount,
                total,
                equation = $"{first} + {bridgeAmount} = 10",
                secondStep = $"10 + {reaminingAmmount} = {total}",
                hint =
            $"Break {second} into {bridgeAmount} + {reaminingAmmount}. " +
            $"Make 10 first, then add the rest.",
                explanation =
            $"{first} + {bridgeAmount} = 10, " +
            $"then 10 + {reaminingAmmount} = {total}.",
                tenFrame,
                firstGroup,
                bridgeGroup,
                reaminingGroup,
                selectionMode = "input",
                answerType = "number"

            };

            return CreateQuestion(questionNumber, questionTypeId, $"Use the ten-frame to solve {first} + {second}.", data, total.ToString());

        }
        private GeneratedQuestion GenerateMakeFiveToFifteen(int questionNumber, int questionTypeId, int difficultyId)
        {
            int target;
            switch (difficultyId)
            {
                case 1:
                    target = 5;
                    break;

                case 2:
                    target = 10;
                    break;
                case 3:
                    target = 15;
                    break;
                case 4:
                    int mixedDifficulty = _random.Next(1, 4);
                    target = mixedDifficulty switch
                    {
                        1 => 5,
                        2 => 10,
                        3 => 15,
                        _ => 5
                    };
                    break;
                default:
                    target = 5;
                    break;
            }

            int currentNumber = _random.Next(1, target);
            int missingAmount = target - currentNumber;
            var options = new HashSet<int> { missingAmount };
            if (missingAmount > 1)
            {
                options.Add(missingAmount - 1);
            }
            if (missingAmount < target)
            {
                options.Add(missingAmount + 1);
            }
            while (options.Count < 3)
            {
                int candidate = _random.Next(1, target);
                options.Add(candidate);
            }
            var optionList = options.ToList();
            Shuffle(optionList);
            string questionText = $"I have {currentNumber}. " + $"How many more do I need to make {target}?";
            var data = new
            {
                questionType = "makeFiveTofifteen",
                currentNumber = currentNumber,
                target,
                missingAmount,
                options = optionList,
                selectionMode = "single",
                answerType = "option"
            };
            return CreateQuestion(questionNumber, questionTypeId, questionText, data, missingAmount.ToString());
        }
        private GeneratedQuestion GenerateNumberGridMaze(int questionNumber, int questionTypeId, int levelId, int difficultyId)
        {
            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, difficultyId);

            while (true)
            {
                int stepCount = _random.Next(2, 6);
                int startNumber = _random.Next(range.Min, range.Max + 1);
                int currentNumber = startNumber;
                var steps = new List<int>();
                var numbers = new List<int> { startNumber };
                bool isvalid = true;
                for (int i = 0; i < stepCount; i++)
                {
                    int remaining = range.Max - currentNumber;
                    if (remaining < 1)
                    {
                        isvalid = false;
                        break;
                    }
                    int maxstep = Math.Min(5, remaining);
                    int step = _random.Next(1, maxstep + 1);
                    currentNumber += step;
                    steps.Add(step);
                    numbers.Add(currentNumber);
                }
                if (!isvalid || steps.Count != stepCount)
                {
                    continue;
                }
                int answer = currentNumber;
                var data = new
                {
                    questionType = "numberGridMaze",
                    startNumber,
                    steps,
                    numbers,
                    stepCount,
                    answer,
                    operatorSymbol = "+",
                    selectionMode = "input",
                    answerType = "number"
                };
                string path = startNumber.ToString();
                foreach (int step in steps)
                {
                    path += $" → +{step}";
                }
                path += " → ?";
                string questionText = $"Start at {startNumber} and follow the steps: {path}. What number comes next?";
                return CreateQuestion(questionNumber, questionTypeId, questionText, data, answer.ToString());

            }
        }
        private GeneratedQuestion GenerateFixedRuleCardAddition(int questionNumber, int questionTypeId, int levelId, int difficultyId)
        {
            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, difficultyId);
            while (true)
            {

                int fixedRule = _random.Next(2, 10);
                int cardcount = _random.Next(3, 6);
                var cards = new List<int>();
                var answers = new List<int>();
                bool isvalid = true;
                int maxcardNumber = range.Max - fixedRule;
                if (maxcardNumber < range.Min)
                {
                    continue;
                }
                int finalTotal = 0;
                for (int i = 0; i < cardcount; i++)
                {


                    int cardNumber = _random.Next(range.Min, maxcardNumber + 1);
                    int answer = cardNumber + fixedRule;
                    cards.Add(cardNumber);
                    answers.Add(answer);

                    finalTotal += answer;
                }

                if (!isvalid || cards.Count != cardcount)
                {
                    continue;
                }
                var data = new
                {
                    questionType = "fixedRuleCardAddition",
                    fixedRule,
                    cards,
                    answers,
                    cardcount,
                    finalTotal,
                    operatorSymbol = "+",
                    selectionMode = "input",
                    answerType = "number"

                };

                string questionText =
                    $"Add {fixedRule} to each card and find the final basket total.";

                return CreateQuestion(questionNumber, questionTypeId, questionText, data, finalTotal.ToString());
            }
        }
        private GeneratedQuestion GeneratePathAndOffPathAddition(int questionNumber, int questionTypeId, int levelId, int difficultyId, List<string> visualicons)
        {
            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, difficultyId);
            string icon = GetDatabaseVisualIcon(visualicons, questionNumber);
            int minTotal = Math.Min(2, range.Min);
            if (range.Max < minTotal)
            {
                throw new InvalidOperationException("Difficulty range is too small for path addition question.");
            }
            int total = _random.Next(minTotal, range.Max + 1);
            int onPathCount = _random.Next(1, total);
            int offPathCount = total - onPathCount;
            var onPathobjects = Enumerable.Repeat(icon, onPathCount);
            var offPathobjects = Enumerable.Repeat(icon, offPathCount);
            bool isExampleQuestion = questionNumber == 1;
            var data = new
            {
                questionType = "pathAndOffPathAddition",
                icon,
                onPathCount,
                offPathCount,
                total,
                onPathobjects,
                offPathobjects,
                equation = $"{onPathCount} + {offPathCount} = ?",
                finalEquation = $"{onPathCount} + {offPathCount} = {total}",
                example = isExampleQuestion ? new
                {
                    show = true,
                    title = "Example",
                    instruction =
                    "Count the objects on the path. " +
                    "Then count the objects off the path. " +
                    "Add the two numbers.",
                    onPath = onPathCount,
                    offPath = offPathCount,
                    equation = $"{onPathCount} + {offPathCount} = {total}",
                    answer = total
                } : null,
                selectionMode = "input",
                answerType = "number"
            };
            string questionText;
            if (isExampleQuestion)
            {
                questionText =
                    "Example: Count the stars on the path and off the path. " +
                    "Add both numbers to find the total.";
            }
            else
            {
                questionText =
                    "Count the objects on the path and off the path. " +
                    "Add them to find the total.";
            }
            return CreateQuestion(questionNumber, questionTypeId, questionText, data, total.ToString());
        }
        private GeneratedQuestion GenerateMovingStillObjectsAddition(int questionNumber, int questionTypeId, int levelId, int difficultyId, List<string> visualIcons)
        {
            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, difficultyId);
            var icons = GetDatabaseVisualIcon(visualIcons, questionNumber);
            int mintotal = Math.Max(1, range.Min);
            if (range.Max < mintotal)
            {
                throw new InvalidOperationException("");
            }
            int total = _random.Next(mintotal, range.Max + 1);
            int movingcount = _random.Next(1, total);
            int stillcount = total - movingcount;
            var movingObject = Enumerable.Repeat(icons, movingcount).ToList();
            var stillObject = Enumerable.Repeat(icons, stillcount).ToList();

            bool isExampleQuestion = questionNumber == 1;
            var data = new
            {
                questionType = "movingStillObjectsAddition",
                icons,
                movingcount,
                stillcount,
                movingObject,
                stillObject,
                total,
                movingHasMotionLines = true,
                stillHasMotionLines = false,
                equation = $"{movingcount} + {stillcount} = ?",
                finalEquation = $"{movingcount} + {stillcount} = {total}",
                example = isExampleQuestion ? new
                {
                    show = true,
                    title = "Example",
                    instruction =
                    "Count the moving objects first. " +
                    "Then count the still objects. " +
                    "Add both groups to find the total.",
                    movingcount,
                    stillcount,
                    equation = $"{movingcount} + {stillcount} = {total}",
                    total

                } : null,
                selectionMode = "input",
                answerType = "number"
            };
            string questionText;
            if (isExampleQuestion)
            {
                questionText =
                    "Example: Count the moving objects and the still objects. " +
            "Add both groups to find the total.";
            }
            else
            {
                questionText =
                    "Count the moving objects and the still objects. " +
            "Add them to find the total.";
            }
            return CreateQuestion(questionNumber, questionTypeId, questionText, data, total.ToString());

        }
        //chnage need below function inside
        private GeneratedQuestion GenerateDominoChainAddition(int questionNumber, int questionTypeId, int levelId, int difficultyId, HashSet<string> usedGameCombinations)
        {
            const int dominationCount = 4;
            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, difficultyId);
            var combinations = GenerateUniqueGameCombinations(firstMin: 1, firstMax: range.Max - 1, secondMin: 1, secondMax: range.Max - 1, difficultyId,
                isvalid: (difficultyId, first, second) =>
                {
                    int total = first + second;
                    return total >= range.Min && total <= range.Max;
                });
            var chain = new List<(int first, int second, int total)>();
            for (int i = 0; i < dominationCount; i++)
            {
                var item = GetUnusedCandidate(combinations, "DOMINO", x => $"{x.first}:{x.second}", usedGameCombinations);
                chain.Add(item);
            }
            int startingDots = _random.Next(1, 6);
            var dominoes = new List<object>();
            int previousValue = startingDots;
            for (int i = 0; i < chain.Count; i++)
            {
                var item = chain[i];
                bool isFirst = i == 0;
                dominoes.Add(new
                {
                    dominoNumber = i + 1,
                    leftDots = isFirst ? previousValue : (int?)null,
                    expectedLeftDots = previousValue,
                    isBlankLeft = !isFirst,
                    firstNumber = item.first,
                    secondNumber = item.second,
                    total = item.total,
                    equation = $"{item.first} + {item.second}",
                    operatorSymbol = "+",
                    interactionType = isFirst ? "givenDots" : "drawDots"
                });
                previousValue = item.total;
            }
            var answer = chain.Take(chain.Count - 1)
                               .Select(x => x.total)
                               .ToList();
            var data = new
            {
                questionType = "dominoChainAddition",
                chainLength = dominationCount,
                startingDots,
                dominoes,
                selectionMode = "drawDots",
                answerType = "dominoChain",
                instruction =
            "Solve each addition and draw the answer " +
            "as dots in the blank half of the next domino."
            };
            return CreateQuestion(questionNumber, questionTypeId, "Solve each addition and complete the domino chain.", data, JsonSerializer.Serialize(answer));
        }
        private GeneratedQuestion GenerateAdditionNumberBondTree(int questionNumber, int questionTypeId, int levelId, int difficultyId, HashSet<string> usedGameCombinations)
        {
            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, difficultyId);
            var rootcombinations = GenerateUniqueGameCombinations(firstMin: 2, firstMax: Math.Max(2, range.Max - 2),
                secondMin: 2, secondMax: Math.Max(2, range.Max - 2), difficultyId, isvalid: (difficulty, first, second) =>
                {
                    int whole = first + second;
                    return whole >= range.Min && whole <= range.Max;
                });
            Shuffle(rootcombinations);

            foreach (var root in rootcombinations)
            {
                int leftPart = root.first;
                int rightPart = root.second;
                int whole = root.total;

                var leftsplits = GenerateUniqueGameCombinations(firstMin: 1, firstMax: leftPart - 1, secondMin: 1
                    , secondMax: leftPart - 1, difficultyId, isvalid: (difficulty, first, second) =>
                    {
                        return first + second == leftPart;
                    });
                var rightsplits = GenerateUniqueGameCombinations(firstMin: 1, firstMax: rightPart - 1, secondMin: 1,
                    secondMax: rightPart - 1, difficultyId, isvalid: (difficulty, first, second) =>
                    {
                        return first + second == rightPart;
                    });
                Shuffle(leftsplits);
                Shuffle(rightsplits);

                foreach (var leftsplit in leftsplits)
                {
                    foreach (var rightsplit in rightsplits)
                    {
                        string treeKey = $"ADDITION_TREE:" + $"{whole}:" + $"{leftPart}:" + $"{rightPart}:" +
                   $"{leftsplit.first}:" + $"{leftsplit.second}:" + $"{rightsplit.first}:" + $"{rightsplit.second}";

                        if (!usedGameCombinations.Add(treeKey))
                        {
                            continue;
                        }
                        string missingNods;
                        int actualDifficulty = difficultyId == 4 ? _random.Next(1, 4) : difficultyId;
                        if (actualDifficulty == 1)
                        {
                            string[] easyNodes =
                            {
                                 "leftBottom1",
                                 "leftBottom2",
                                 "rightBottom1",
                                 "rightBottom2"
                            };
                            missingNods = easyNodes[_random.Next(easyNodes.Length)];
                        }
                        else if (actualDifficulty == 2)
                        {
                            string[] mediumNodes = {
                            "leftMiddle",
                            "rightMiddle"
                        };
                            missingNods = mediumNodes[_random.Next(mediumNodes.Length)];
                        }
                        else
                        {
                            missingNods = "root";
                        }
                        int correctAnswer;
                        switch (missingNods)
                        {
                            case "root":
                                correctAnswer = whole;
                                break;
                            case "leftMiddle":
                                correctAnswer = leftPart;
                                break;
                            case "rightMiddle":
                                correctAnswer = rightPart;
                                break;
                            case "leftBottom1":
                                correctAnswer = leftsplit.first;
                                break;
                            case "leftBottom2":
                                correctAnswer = leftsplit.second;
                                break;
                            case "rightBottom1":
                                correctAnswer = rightsplit.first;
                                break;
                            case "rightBottom2":
                                correctAnswer = rightsplit.second;
                                break;
                            default:
                                throw new InvalidOperationException($"Unknown missing node: {missingNods}");
                        }

                        var data = new
                        {
                            questionType = "additionNumberBondTree",
                            whole = missingNods == "root" ? (int?)null : whole,
                            leftPart = missingNods == "leftMiddle" ? (int?)null : leftPart,
                            rightPart = missingNods == "rightMiddle" ? (int?)null : rightPart,
                            leftBottom = new
                            {
                                first = missingNods == "leftBottom1" ? (int?)null : leftsplit.first,
                                second = missingNods == "leftBottom2" ? (int?)null : leftsplit.second
                            },
                            rightBottom = new
                            {
                                first = missingNods == "rightBottom1" ? (int?)null : rightsplit.first,
                                second = missingNods == "rightBottom2" ? (int?)null : rightsplit.second
                            },
                            completeTree = new
                            {
                                whole,
                                leftPart,
                                rightPart,
                                leftBottom = new
                                {
                                    first = leftsplit.first,
                                    second = leftsplit.second
                                },
                                rightBottom = new
                                {
                                    first = rightsplit.first,
                                    second = rightsplit.second
                                }
                            },
                            missingNods,
                            selectionMode = "input",
                            answerType = "number",
                            explanation = $"{leftsplit.first} + " + $"{leftsplit.second} = " + $"{leftPart}; " + $"{rightsplit.first} " +
                            $"+ " + $"{rightsplit.second} = " + $"{rightPart}; " + $"{leftPart} + " + $"{rightPart} = " + $"{whole}"


                        };
                        return CreateQuestion(questionNumber, questionTypeId, "Complete the addition number-bond tree.", data, correctAnswer.ToString());
                    }
                }
            }

            throw new InvalidOperationException("No unused addition number-bond tree remains " + "for the selected level and difficulty.");

        }
        private GeneratedQuestion GenerateNumberBondSpider(int questionNumber, int questionTypeId, int levelId, int difficultyId, HashSet<string> usedGameCombinations)
        {
            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, difficultyId);
            var rootCombinations = GenerateUniqueGameCombinations(firstMin: 1, firstMax: range.Max - 1, secondMin: 1, secondMax: range.Max - 1, difficultyId,
                isvalid: (difficulty, first, second) =>
                {
                    int body = first + second;
                    return body >= range.Min && body <= range.Max;
                });
            Shuffle(rootCombinations);
            foreach (var firstBond in rootCombinations)
            {
                int body = firstBond.total;
                int firstPartA = firstBond.first;
                int firstPartB = firstBond.second;

                var secondBondCombinations = GenerateUniqueGameCombinations(firstMin: 1, firstMax: body - 1, secondMin: 1, secondMax: body - 1, difficultyId,
                    isvalid: (difficulty, first, second) =>
                    {
                        if (first + second != body)
                        {
                            return false;
                        }
                        if (first == firstPartA || first == firstPartB || second == firstPartA || second == firstPartB)
                        {
                            return false;
                        }

                        if (first == second)
                        {
                            return false;
                        }

                        return true;
                    });
                Shuffle(secondBondCombinations);
                foreach (var secondBond in secondBondCombinations)
                {


                    int secondPartA = secondBond.first;
                    int secondPartB = secondBond.second;

                    string spiderKey = $"NUMBER_BOND_SPIDER:" + $"{body}:" + $"{firstPartA}:" + $"{firstPartB}:" + $"{secondPartA}:" + $"{secondPartB}";
                    if (!usedGameCombinations.Add(spiderKey))
                    {
                        continue;
                    }
                    string missingPosition = GetMissingPosition(difficultyId);
                    int correctAnswer = missingAnswer(missingPosition, firstPartA, firstPartB, secondPartA, secondPartB, body);
                    var data = new
                    {
                        questionType = "numberBondSpider",
                        topLeft = missingPosition == "topLeft" ? (int?)null : firstPartA,
                        topRight = missingPosition == "topRight" ? (int?)null : firstPartB,
                        bottomLeft = missingPosition == "bottomLeft" ? (int?)null : secondPartA,
                        bottomRight = missingPosition == "bottomRight" ? (int?)null : secondPartB,
                        completeSpider = new
                        {
                            body,
                            topLeft = firstPartA,
                            topRight = firstPartB,
                            bottomLeft = secondPartA,
                            bottomRight = secondPartB
                        },
                        missingPosition,
                        selectionMode = "input",
                        answerType = "number",
                        explanation = $"{firstPartA} + {firstPartB} = {body}; " + $"{secondPartA} + {secondPartB} = {body}"

                    };
                    return CreateQuestion(questionNumber, questionTypeId, "Complete the number-bond spider.", data, correctAnswer.ToString());
                }
            }
            throw new InvalidOperationException("No unused number-bond spider remains " + "for the selected level and difficulty.");
        }
        private GeneratedQuestion GenerateBalancingSeesaw(int questionNumber, int questionTypeId, int levelId, int difficultyId, HashSet<string> usedGameCombinations)
        {
            var range = GetDifficultyRange(AdditionDifficultyConfig.ByGrade, levelId, difficultyId);
            var leftCombinations = GenerateUniqueGameCombinations(firstMin: 1, firstMax: range.Max - 1, secondMin: 1, secondMax: range.Max - 1, difficultyId,
                isvalid: (difficulty, first, second) =>
                {
                    int leftTotal = first + second;
                    return leftTotal >= range.Min && leftTotal <= range.Max;
                });
            Shuffle(leftCombinations);
            foreach (var leftCombination in leftCombinations)
            {
                int total = leftCombination.total;
                int topLeft = leftCombination.first;
                int bottomLeft = leftCombination.second;

                var rightCombinations = GenerateUniqueGameCombinations(firstMin: 1, firstMax: total - 1, secondMin: 1, secondMax: total - 1, difficultyId,
                    isvalid: (difficulty, first, second) =>
                    {
                        return first + second == total;
                    });
                Shuffle(rightCombinations);
                foreach (var rightCombination in rightCombinations)
                {
                    int topRight = rightCombination.first;
                    int bottomRight = rightCombination.second;
                    if (topLeft == topRight || topLeft == bottomRight || bottomLeft == topRight || bottomLeft == bottomRight)
                    {
                        continue;
                    }
                    string seesawKey = $"BALANCING_SEESAW:" + $"{topLeft}:" + $"{bottomLeft}:" + $"{topRight}:" + $"{bottomRight}";

                    if (!usedGameCombinations.Add(seesawKey))
                    {
                        continue;
                    }
                    string missingPosition = GetMissingPosition(difficultyId);
                    int correctAnswer = missingAnswer(missingPosition, topLeft, bottomLeft, topRight, bottomRight, total);
                    var data = new
                    {
                        questionType = "balancingSeesaw",
                        left = new
                        {
                            topBlocks = missingPosition == "topLeft" ? (int?)null : topLeft,

                            bottomBlocks = missingPosition == "bottomLeft" ? (int?)null : bottomLeft,

                            total = missingPosition == "total" ? (int?)null : total
                        },
                        right = new
                        {
                            topBlocks = missingPosition == "topRight" ? (int?)null : topRight,

                            bottomBlocks = missingPosition == "bottomRight" ? (int?)null : bottomRight,

                            total = missingPosition == "total" ? (int?)null : total
                        },
                        completeSeesaw = new
                        {
                            topLeft,
                            bottomLeft,
                            total,
                            topRight,
                            bottomRight,
                        },
                        missingPosition,
                        answerType = "number",
                        explanation = $"{topLeft} + {bottomLeft} = {total}; " + $"{topRight} + {bottomRight} = {total}. " + "Both sides are balanced."
                    };
                    return CreateQuestion(questionNumber, questionTypeId, "Complete the balancing seesaw.", data, correctAnswer.ToString());
                }

            }
            throw new InvalidOperationException("No unused balancing seesaw remains " + "for the selected level and difficulty.");

        }
        protected static int missingAnswer(string missingPosition, int firstValue, int secondValue, int thirdValue, int fourthValue, int totalValue)
        {
            return missingPosition switch
            {
                "topLeft" => firstValue,
                "topRight" => secondValue,
                "bottomLeft" => thirdValue,
                "bottomRight" => fourthValue,
                "body" => totalValue,
                "total" => totalValue,
                _ => throw new InvalidOperationException($"Unknown missing position: {missingPosition}")
            };
        }

        protected string GetMissingPosition(int difficultyId)
        {
            int actualDifficulty = difficultyId == 4 ? _random.Next(1, 4) : difficultyId;

            if (actualDifficulty == 1 || actualDifficulty == 2)
            {
                string[] positions =
                {
                    "topLeft",
                    "topRight",
                    "bottomLeft",
                    "bottomRight"
                };

                return positions[_random.Next(positions.Length)];
            }

            return "body";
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
