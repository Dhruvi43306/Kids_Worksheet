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
    
        private GeneratedQuestion GenerateSubtractionNumberStrategyLab(int questionNumber,int questionTypeId,int levelId,int difficultyId,QuestionType questionType,HashSet<string> usedGameCombinations)
        {
            if (questionType == null)
                throw new ArgumentNullException(nameof(questionType));

            if (usedGameCombinations == null)
                throw new ArgumentNullException(nameof(usedGameCombinations));

            string code =
                questionType.Code?.Trim().ToUpperInvariant() ?? string.Empty;

            string[] supportedCodes =
            {
        "NUMERIC_COMPENSATION_BRIDGE",
        "NUMERIC_EQUATION_BALANCER",
        "NUMERIC_TARGET_DIFFERENCE_BUILDER",
        "NUMERIC_DIFFERENCE_PATTERN_CHECK"
    };

            if (!supportedCodes.Contains(code))
            {
                throw new ArgumentException(
                    $"Unsupported subtraction strategy question type: {code}");
            }

            int actualDifficulty = ResolveDifficulty(difficultyId);

            DifficultyRange range = GetDifficultyRange(
                SubtractionDifficultyConfig.ByGrade,
                levelId,
                actualDifficulty);

            int min = range.Min;
            int max = range.Max;

            if (min < 1 || min >= max)
            {
                throw new InvalidOperationException(
                    $"Invalid subtraction range {min}-{max} for level {levelId}.");
            }

            string keyPrefix =
                $"SUBTRACTION_NUMBER_STRATEGY_LAB:{code}:" +
                $"L{levelId}:D{actualDifficulty}";


            if (code == "NUMERIC_COMPENSATION_BRIDGE")
            {
                var candidates =
                    new List<(int start, int takeAway, int rounded, int compensation)>();

                for (int start = min; start <= max; start++)
                {
                    for (int takeAway = min; takeAway < start; takeAway++)
                    {
                        int rounded = ((takeAway + 9) / 10) * 10;

                        int compensation = rounded - takeAway;

                        if (compensation <= 0)
                            continue;

                        if (rounded > start || rounded > max)
                            continue;

                        candidates.Add((
                            start,
                            takeAway,
                            rounded,
                            compensation));
                    }
                }

                var selected = GetUnusedCandidate(
                    candidates,
                    keyPrefix,
                    x => $"{x.start}:{x.takeAway}",
                    usedGameCombinations);

                string questionText =
                    $"Complete the equivalent subtraction: " +
                    $"{selected.start} - {selected.takeAway} = " +
                    $"{selected.start} - {selected.rounded} + □";

                object data = new
                {
                    renderKey = "SUBTRACTION_NUMBER_STRATEGY_LAB",
                    questionType = code,
                    puzzleTitle = "Compensation Bridge",

                    originalStart = selected.start,
                    originalTakeAway = selected.takeAway,
                    roundedTakeAway = selected.rounded,

                    equation =
                        $"{selected.start} - {selected.takeAway} = " +
                        $"{selected.start} - {selected.rounded} + □",

                    answerMode = "input",
                    answerType = "number"
                };

                return CreateQuestion(
                    questionNumber,
                    questionTypeId,
                    questionText,
                    data,
                    selected.compensation.ToString());
            }


            if (code == "NUMERIC_EQUATION_BALANCER")
            {
                var candidates =
                    new List<(
                        int leftStart,
                        int leftTakeAway,
                        int rightTakeAway,
                        int rightStart,
                        int difference)>();

                for (int leftStart = min; leftStart <= max; leftStart++)
                {
                    for (int leftTakeAway = min;
                         leftTakeAway < leftStart;
                         leftTakeAway++)
                    {
                        int difference = leftStart - leftTakeAway;
                        for (int rightTakeAway = min;
                             rightTakeAway + difference <= max;
                             rightTakeAway++)
                        {
                            int rightStart = difference + rightTakeAway;

                            if (rightStart < min || rightStart > max)
                                continue;

                            // Avoid presenting exactly the same equation twice.
                            if (rightStart == leftStart &&
                                rightTakeAway == leftTakeAway)
                            {
                                continue;
                            }

                            candidates.Add((
                                leftStart,
                                leftTakeAway,
                                rightTakeAway,
                                rightStart,
                                difference));
                        }
                    }
                }

                var selected = GetUnusedCandidate(
                    candidates,
                    keyPrefix,
                    x =>
                        $"{x.leftStart}:{x.leftTakeAway}:{x.rightTakeAway}",
                    usedGameCombinations);

                string questionText =
                    $"Make both sides equal: " +
                    $"{selected.leftStart} - {selected.leftTakeAway} = " +
                    $"□ - {selected.rightTakeAway}";

                object data = new
                {
                    renderKey = "SUBTRACTION_NUMBER_STRATEGY_LAB",
                    questionType = code,
                    puzzleTitle = "Balance Both Equations",

                    leftStart = selected.leftStart,
                    leftTakeAway = selected.leftTakeAway,
                    rightTakeAway = selected.rightTakeAway,

                    equation =
                        $"{selected.leftStart} - {selected.leftTakeAway} = " +
                        $"□ - {selected.rightTakeAway}",

                    answerMode = "input",
                    answerType = "number"
                };

                return CreateQuestion(
                    questionNumber,
                    questionTypeId,
                    questionText,
                    data,
                    selected.rightStart.ToString());
            }


            if (code == "NUMERIC_TARGET_DIFFERENCE_BUILDER")
            {
                int targetMaximum = Math.Max(1, (max - min) / 5);

                int targetDifference = 0;
                List<int> numberTiles = new();

                int CountTargetPairs(List<int> numbers, int target)
                {
                    int count = 0;

                    for (int i = 0; i < numbers.Count; i++)
                    {
                        for (int j = i + 1; j < numbers.Count; j++)
                        {
                            if (Math.Abs(numbers[i] - numbers[j]) == target)
                                count++;
                        }
                    }

                    return count;
                }

                for (int attempt = 0; attempt < 1000; attempt++)
                {
                    int target = _random.Next(1, targetMaximum + 1);

                    int largestPossibleSmallerNumber = max - target;

                    if (largestPossibleSmallerNumber < min)
                        continue;

                    int firstLow = _random.Next(
                        min,
                        largestPossibleSmallerNumber + 1);

                    int secondLow = _random.Next(
                        min,
                        largestPossibleSmallerNumber + 1);

                    var baseValues = new List<int>
            {
                firstLow,
                firstLow + target,
                secondLow,
                secondLow + target
            };
                    if (baseValues.Distinct().Count() != 4)
                        continue;

                    if (CountTargetPairs(baseValues, target) != 2)
                        continue;

                    var extraCandidates = new List<int>();

                    for (int extra = min; extra <= max; extra++)
                    {
                        if (baseValues.Contains(extra))
                            continue;

                        var proposed = baseValues
                            .Append(extra)
                            .ToList();

                        if (CountTargetPairs(proposed, target) == 2)
                            extraCandidates.Add(extra);
                    }

                    if (extraCandidates.Count == 0)
                        continue;

                    int extraNumber = extraCandidates[
                        _random.Next(extraCandidates.Count)];

                    targetDifference = target;

                    numberTiles = baseValues
                        .Append(extraNumber)
                        .ToList();

                    break;
                }

                if (numberTiles.Count != 5)
                {
                    throw new InvalidOperationException(
                        "Could not create a number bank with exactly two " +
                        "subtraction pairs matching the target difference.");
                }
                var tiles = numberTiles
                    .Select((value, index) => new
                    {
                        id = $"NUMBER_{(char)('A' + index)}",
                        value
                    })
                    .ToList();

                Shuffle(tiles);

                var correctEquations = tiles
                    .SelectMany(minuend =>
                        tiles
                            .Where(subtrahend =>
                                minuend.value > subtrahend.value &&
                                minuend.value - subtrahend.value ==
                                    targetDifference)
                            .Select(subtrahend => new
                            {
                                minuendTileId = minuend.id,
                                subtrahendTileId = subtrahend.id
                            }))
                    .ToList();

                string combinationKey =
                    $"{keyPrefix}:{targetDifference}:" +
                    string.Join(
                        ",",
                        numberTiles.OrderBy(x => x));

                if (!usedGameCombinations.Add(combinationKey))
                {
                    throw new InvalidOperationException(
                        "This target-difference number bank has already been used. " +
                        "Generate another worksheet combination.");
                }

                string questionText =
                    $"Use the five number tiles to build exactly two different " +
                    $"subtraction equations with a difference of {targetDifference}.";

                object data = new
                {
                    renderKey = "SUBTRACTION_NUMBER_STRATEGY_LAB",
                    questionType = code,
                    puzzleTitle = "Build the Target Difference",

                    targetDifference,

                    numberTiles = tiles
                        .Select(x => new
                        {
                            id = x.id,
                            value = x.value
                        })
                        .ToArray(),

                    requiredEquationCount = 2,
                    answerMode = "build-two-equations"
                };

                return CreateQuestion(
                    questionNumber,
                    questionTypeId,
                    questionText,
                    data,
                    System.Text.Json.JsonSerializer.Serialize(correctEquations));
            }


            if (code == "NUMERIC_DIFFERENCE_PATTERN_CHECK")
            {
                int maximumStep = Math.Min(5, (max - min) / 4);

                if (maximumStep < 1)
                {
                    throw new InvalidOperationException(
                        "The configured number range is too small for a sequence puzzle.");
                }

                for (int attempt = 0; attempt < 500; attempt++)
                {
                    int step = _random.Next(1, maximumStep + 1);

                    int minimumStart = min + 4 * step;

                    if (minimumStart > max)
                        continue;

                    int start = _random.Next(minimumStart, max + 1);

                    var correctSequence = Enumerable
                        .Range(0, 5)
                        .Select(i => start - i * step)
                        .ToList();

                    // Corrupt a middle position so the remaining terms
                    // reveal the intended arithmetic pattern.
                    int wrongIndex = _random.Next(1, 4);

                    var possibleWrongValues = Enumerable
                        .Range(min, max - min + 1)
                        .Where(value => !correctSequence.Contains(value))
                        .ToList();

                    if (possibleWrongValues.Count == 0)
                        continue;

                    int incorrectValue = possibleWrongValues[
                        _random.Next(possibleWrongValues.Count)];

                    var displayedSequence = correctSequence.ToList();
                    displayedSequence[wrongIndex] = incorrectValue;

                    string combinationKey =
                        $"{keyPrefix}:" +
                        string.Join(",", displayedSequence);

                    if (!usedGameCombinations.Add(combinationKey))
                        continue;

                    var sequenceData = displayedSequence
                        .Select((value, index) => new
                        {
                            id = $"POSITION_{index + 1}",
                            position = index + 1,
                            value
                        })
                        .ToArray();

                    string questionText =
                        "One number breaks the subtraction pattern. " +
                        "Find the incorrect number and enter the number that " +
                        "should replace it.";

                    object data = new
                    {
                        renderKey = "SUBTRACTION_NUMBER_STRATEGY_LAB",
                        questionType = code,
                        puzzleTitle = "Find the Broken Number Pattern",

                        instructions =
                            "Find the constant amount being subtracted. " +
                            "Identify the incorrect number and correct it.",

                        sequence = sequenceData,
                        answerMode = "identify-and-correct-number"
                    };

                    object answer = new
                    {
                        position = wrongIndex + 1,
                        correctedValue = correctSequence[wrongIndex]
                    };

                    return CreateQuestion(
                        questionNumber,
                        questionTypeId,
                        questionText,
                        data,
                        System.Text.Json.JsonSerializer.Serialize(answer));
                }

                throw new InvalidOperationException(
                    "Could not generate a unique Number Pattern puzzle.");
            }

            throw new ArgumentException(
                $"Unsupported subtraction strategy question type: {code}");
        }
        private GeneratedQuestion GenerateSubtractionNumberPropertiesLab(int questionNumber,int questionTypeId,int levelId,int difficultyId,QuestionType questionType,HashSet<string> usedGameCombinations)
        {
            if (questionType == null)
                throw new ArgumentNullException(nameof(questionType));

            if (usedGameCombinations == null)
                throw new ArgumentNullException(nameof(usedGameCombinations));

            string code =
                questionType.Code?.Trim().ToUpperInvariant() ?? string.Empty;

            int actualDifficulty = ResolveDifficulty(difficultyId);

            DifficultyRange range = GetDifficultyRange(SubtractionNumberPropertiesDifficultyConfig.ByGrade,levelId,actualDifficulty);

            int min = range.Min;
            int max = range.Max;

            if (min < 1 || max <= min)
            {
                throw new InvalidOperationException(
                    $"Invalid number-properties range {min}-{max}.");
            }

            string keyPrefix =
                $"SUBTRACTION_NUMBER_PROPERTIES:{code}:L{levelId}:D{actualDifficulty}";

            bool NeedsBorrowing(int minuend, int subtrahend)
            {
                int borrow = 0;
                bool needed = false;

                while (minuend > 0 || subtrahend > 0)
                {
                    int firstDigit = minuend % 10 - borrow;
                    int secondDigit = subtrahend % 10;

                    if (firstDigit < secondDigit)
                    {
                        needed = true;
                        borrow = 1;
                    }
                    else
                    {
                        borrow = 0;
                    }

                    minuend /= 10;
                    subtrahend /= 10;
                }

                return needed;
            }

            if (code == "NUMERIC_REVERSE_DIGIT_DIFFERENCE")
            {
                var candidates = new List<(
                    int original,
                    int reversed,
                    int difference)>();

                int firstNumber = Math.Max(10, min);
                int lastNumber = Math.Min(99999, max);

                for (int number = firstNumber; number <= lastNumber; number++)
                {
                    int reversed = int.Parse(
                        new string(number.ToString().Reverse().ToArray()));

                    if (reversed < min || reversed > max)
                        continue;

                    if (number <= reversed)
                        continue;

                    candidates.Add((number,reversed,number - reversed));
                }

                var selected = GetUnusedCandidate(
                    candidates,
                    keyPrefix,
                    x => $"{x.original}:{x.reversed}",
                    usedGameCombinations);

                string questionText =
                    $"Reverse the digits of {selected.original}. " +
                    $"Subtract the smaller number from the larger: " +
                    $"{selected.original} - {selected.reversed} = ?";

                object data = new
                {
                    renderKey = "SubtractionNumberProperties",
                    questionType = code,
                    puzzleTitle = "Reverse-Digit Challenge",
                    originalNumber = selected.original,
                    reversedNumber = selected.reversed,
                    equation =
                        $"{selected.original} - {selected.reversed} = ?",
                    answerMode = "input",
                    answerType = "number"
                };

                return CreateQuestion(questionNumber,questionTypeId,questionText,data,selected.difference.ToString());
            }


            if (code == "NUMERIC_BORROWING_PREDICTOR")
            {
                var candidates = new List<(int minuend,int subtrahend,bool needsBorrow)>();

                var sampledEquations = new HashSet<string>();

                for (int attempt = 0;
                     attempt < 6000 && candidates.Count < 1000;
                     attempt++)
                {
                    int minuend = _random.Next(min + 1, max + 1);
                    int subtrahend = _random.Next(min, minuend);

                    string equationKey = $"{minuend}:{subtrahend}";

                    if (!sampledEquations.Add(equationKey))
                        continue;

                    candidates.Add((minuend,subtrahend,NeedsBorrowing(minuend, subtrahend)));
                }

                var selected = GetUnusedCandidate(
                    candidates,
                    keyPrefix,
                    x => $"{x.minuend}:{x.subtrahend}",
                    usedGameCombinations);

                string answer = selected.needsBorrow ? "Yes" : "No";

                string questionText =
                    $"Does {selected.minuend} - {selected.subtrahend} " +
                    "require borrowing? Do not calculate the final answer.";

                object data = new
                {
                    renderKey = "SubtractionNumberProperties",
                    questionType = code,
                    puzzleTitle = "Borrowing Radar",
                    minuend = selected.minuend,
                    subtrahend = selected.subtrahend,
                    equation =
                        $"{selected.minuend} - {selected.subtrahend}",
                    options = new[] { "Yes", "No" },
                    answerMode = "single-choice"
                };

                return CreateQuestion(questionNumber,questionTypeId,questionText,data,answer);
            }
            

            if (code == "NUMERIC_DIGIT_CLUE_RECONSTRUCTION")
            {
                int twoDigitMin = Math.Max(10, min);
                int twoDigitMax = Math.Min(99, max);

                if (twoDigitMin > twoDigitMax)
                {
                    throw new InvalidOperationException(
                        "Digit reconstruction requires a range containing " +
                        "two-digit numbers.");
                }

                var rawCandidates = new List<(
                    int startTens,
                    int takeAwayTens,
                    int startOnes,
                    int takeAwayOnes,
                    int difference,
                    int digitSum)>();

                for (int startTens = 1; startTens <= 9; startTens++)
                {
                    for (int takeAwayTens = 1;
                         takeAwayTens <= 9;
                         takeAwayTens++)
                    {
                        for (int startOnes = 0; startOnes <= 9; startOnes++)
                        {
                            for (int takeAwayOnes = 0;
                                 takeAwayOnes <= 9;
                                 takeAwayOnes++)
                            {
                                int start = startTens * 10 + startOnes;
                                int takeAway = takeAwayTens * 10 + takeAwayOnes;

                                if (start < twoDigitMin ||
                                    start > twoDigitMax ||
                                    takeAway < twoDigitMin ||
                                    takeAway > twoDigitMax ||
                                    start <= takeAway)
                                {
                                    continue;
                                }

                                rawCandidates.Add((
                                    startTens,
                                    takeAwayTens,
                                    startOnes,
                                    takeAwayOnes,
                                    start - takeAway,
                                    startOnes + takeAwayOnes));
                            }
                        }
                    }
                }

                var candidates = rawCandidates
                    .GroupBy(x =>
                        $"{x.startTens}:{x.takeAwayTens}:" +
                        $"{x.difference}:{x.digitSum}")
                    .Where(group => group.Count() == 1)
                    .Select(group => group.Single())
                    .ToList();

                var selected = GetUnusedCandidate(
                    candidates,
                    keyPrefix,
                    x =>
                        $"{x.startTens}:{x.takeAwayTens}:" +
                        $"{x.difference}:{x.digitSum}",
                    usedGameCombinations);

                string questionText =
                    $"Find the missing digits: " +
                    $"{selected.startTens}□ - {selected.takeAwayTens}□ = " +
                    $"{selected.difference}. " +
                    $"The two missing digits add up to {selected.digitSum}.";

                object data = new
                {
                    renderKey = "SUBTRACTION_NUMBER_PROPERTIES_LAB",
                    questionType = code,
                    puzzleTitle = "Digit-Clue Reconstruction",
                    equation =
                        $"{selected.startTens}□ - " +
                        $"{selected.takeAwayTens}□ = {selected.difference}",
                    missingDigitsSum = selected.digitSum,
                    answerMode = "two-digit-input"
                };

                object answer = new
                {
                    firstMissingDigit = selected.startOnes,
                    secondMissingDigit = selected.takeAwayOnes
                };

                return CreateQuestion(
                    questionNumber,
                    questionTypeId,
                    questionText,
                    data,
                    JsonSerializer.Serialize(answer));
            }
            if (code == "NUMERIC_MAXIMUM_DIFFERENCE")
            {
                var arrangementsByDigitSet = new Dictionary<
                    string,
                    List<(int minuend, int subtrahend, int difference)>>();

                for (int d1 = 0; d1 <= 9; d1++)
                    for (int d2 = 0; d2 <= 9; d2++)
                        for (int d3 = 0; d3 <= 9; d3++)
                            for (int d4 = 0; d4 <= 9; d4++)
                            {
                                if (d1 == d2 || d1 == d3 || d1 == d4 ||
                                    d2 == d3 || d2 == d4 || d3 == d4)
                                {
                                    continue;
                                }

                                if (d1 == 0 || d3 == 0)
                                    continue;

                                int minuend = d1 * 10 + d2;
                                int subtrahend = d3 * 10 + d4;

                                if (minuend < min || minuend > max ||
                                    subtrahend < min || subtrahend > max ||
                                    minuend <= subtrahend)
                                {
                                    continue;
                                }

                                string digitsKey = string.Join(
                                    "",
                                    new[] { d1, d2, d3, d4 }.OrderBy(x => x));

                                if (!arrangementsByDigitSet.TryGetValue(
                                        digitsKey, out var arrangements))
                                {
                                    arrangements = new List<(
                                        int minuend,
                                        int subtrahend,
                                        int difference)>();

                                    arrangementsByDigitSet[digitsKey] = arrangements;
                                }

                                arrangements.Add((minuend,subtrahend,minuend - subtrahend));
                            }

                var candidates = new List<(string digits,int minuend,int subtrahend,int difference)>();

                foreach (var entry in arrangementsByDigitSet)
                {
                    int maximumDifference = entry.Value.Max(x => x.difference);

                    var winners = entry.Value
                        .Where(x => x.difference == maximumDifference)
                        .ToList();

                    if (winners.Count != 1)
                        continue;

                    candidates.Add((entry.Key,winners[0].minuend,winners[0].subtrahend,winners[0].difference));
                }

                var selected = GetUnusedCandidate(candidates,keyPrefix,x => x.digits,usedGameCombinations);

                int[] digitTiles = selected.digits
                    .Select(ch => ch - '0')
                    .ToArray();

                string questionText =
                    "Use each of the four digit tiles exactly once to create " +
                    "two two-digit numbers. Make the largest possible positive " +
                    "subtraction difference.";

                object data = new
                {
                    renderKey = "SubtractionNumberProperties",
                    questionType = code,
                    puzzleTitle = "Maximum Difference Builder",
                    digitTiles,
                    instructions =
                        "Arrange the four digits into a two-digit minuend " +
                        "and a two-digit subtrahend. Use every digit exactly once.",
                    answerMode = "build-two-numbers"
                };

                object answer = new
                {
                    minuend = selected.minuend,
                    subtrahend = selected.subtrahend,
                    difference = selected.difference
                };

                return CreateQuestion(questionNumber,questionTypeId,questionText,data,JsonSerializer.Serialize(answer));
            }

            throw new ArgumentException(
                $"Unsupported number-properties question type: {code}");
        }
        private GeneratedQuestion GenerateSubtractionConstraintEngineering(int questionNumber,int questionTypeId,int levelId,int difficultyId,QuestionType questionType,HashSet<string> usedGameCombinations)
        {
            if (questionType == null)
                throw new ArgumentNullException(nameof(questionType));

            if (usedGameCombinations == null)
                throw new ArgumentNullException(nameof(usedGameCombinations));

            string code = questionType.Code?.Trim().ToUpperInvariant() ?? string.Empty;

            string[] supportedCodes =
            {
               "CONSTRAINT_DIFFERENCE_WINDOW",
               "CONSTRAINT_OPERAND_CHANGE_IMPACT",
               "CONSTRAINT_MINIMUM_ADJUSTMENT",
               "CONSTRAINT_COUNT_VALID_PAIRS"
            };

            if (!supportedCodes.Contains(code))
            {
                throw new ArgumentException(
                    $"Unsupported Constraint Engineering question type: {code}");
            }

            int actualDifficulty = ResolveDifficulty(difficultyId);

            DifficultyRange range = GetDifficultyRange(SubtractionConstraintEngineeringDifficultyConfig.ByGrade,levelId,actualDifficulty);

            int min = range.Min;
            int max = range.Max;
            int span = max - min;

            if (min < 1 || span < 10)
            {
                throw new InvalidOperationException(
                    $"Invalid Constraint Engineering range {min}-{max}.");
            }

            string keyPrefix =
                $"SUBTRACTION_CONSTRAINT_ENGINEERING:{code}:" +
                $"L{levelId}:D{actualDifficulty}";
            bool TryRegisterCombination(string signature)
            {
                return usedGameCombinations.Add(
                    $"{keyPrefix}:{signature}");
            }

            (int minuend, int subtrahend, int difference)
                CreateEquationForDifference(
                    int difference,
                    HashSet<string> locallyUsedEquations)
            {
                if (difference < 1 || difference > span)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(difference),
                        "Difference must fit inside the configured number range.");
                }

                int smallestMinuend = min + difference;

                for (int attempt = 0; attempt < 500; attempt++)
                {
                    int minuend = _random.Next(
                        smallestMinuend,
                        max + 1);

                    int subtrahend = minuend - difference;
                    string signature = $"{minuend}:{subtrahend}";

                    if (!locallyUsedEquations.Add(signature))
                        continue;

                    return (minuend, subtrahend, difference);
                }

                throw new InvalidOperationException(
                    $"Could not generate an unused equation for difference {difference}.");
            }


            if (code == "CONSTRAINT_DIFFERENCE_WINDOW")
            {
                int resultWindowWidth = Math.Max(2, span / 20);

                int maximumWindowStart = Math.Min(
                    max - resultWindowWidth,
                    min + Math.Max(2, span / 6));

                int smallestPossibleMinuend =
                    min + (span * 3 / 4);

                for (int attempt = 0; attempt < 1000; attempt++)
                {
                    int minuend = _random.Next(smallestPossibleMinuend,max + 1);

                    int resultMinimum = _random.Next(min,maximumWindowStart + 1);

                    int resultMaximum = resultMinimum + resultWindowWidth;

                    int smallestSubtrahend = minuend - resultMaximum;

                    int largestSubtrahend =  minuend - resultMinimum;

                    if (smallestSubtrahend < min ||
                        largestSubtrahend > max ||
                        smallestSubtrahend > largestSubtrahend)
                    {
                        continue;
                    }

                    string signature =
                        $"{minuend}:{resultMinimum}:{resultMaximum}";

                    if (!TryRegisterCombination(signature))
                        continue;

                    string questionText =
                        $"The difference must be between {resultMinimum} " +
                        $"and {resultMaximum}, inclusive. For {minuend} - x, " +
                        "find the smallest and largest possible values of x.";

                    object data = new
                    {
                        renderKey = "SubtractionConstraintEngineering",
                        questionType = code,
                        puzzleTitle = "Find the Valid Difference Window",

                        minuend,
                        minimumResult = resultMinimum,
                        maximumResult = resultMaximum,

                        equation = $"{minuend} - x",
                        constraint =
                            $"{resultMinimum} <= {minuend} - x <= {resultMaximum}",

                        answerMode = "two-number-input",
                        answerFields = new[]
                        {
                    "smallestSubtrahend",
                    "largestSubtrahend"
                }
                    };

                    object answer = new
                    {
                        smallestSubtrahend,
                        largestSubtrahend
                    };

                    return CreateQuestion(questionNumber,questionTypeId,questionText,data,JsonSerializer.Serialize(answer));
                }

                throw new InvalidOperationException(
                    "Could not generate a unique Difference Window puzzle.");
            }
            

            if (code == "CONSTRAINT_OPERAND_CHANGE_IMPACT")
            {
                for (int attempt = 0; attempt < 2000; attempt++)
                {
                    int first = _random.Next(min + 1, max);
                    int second = _random.Next(min, first);

                    int increaseFirst = _random.Next(
                        1,
                        max - first + 1);

                    int increaseSecond = _random.Next(
                        1,
                        max - second + 1);

                    int changedFirst = first + increaseFirst;
                    int changedSecond = second + increaseSecond;

                    if (changedFirst <= changedSecond)
                        continue;

                    string signature =
                        $"{first}:{second}:{increaseFirst}:{increaseSecond}";

                    if (!TryRegisterCombination(signature))
                        continue;

                    int originalDifference = first - second;
                    int newDifference = changedFirst - changedSecond;

                    string questionText =
                        $"Start with {first} - {second}. " +
                        $"Increase the first number by {increaseFirst} and " +
                        $"the second number by {increaseSecond}. " +
                        "What is the new difference?";

                    object data = new
                    {
                        renderKey = "SubtractionConstraintEngineering",
                        questionType = code,
                        puzzleTitle = "Operand Change Impact",

                        originalMinuend = first,
                        originalSubtrahend = second,
                        originalDifference,

                        increaseFirst,
                        increaseSecond,

                        newMinuend = changedFirst,
                        newSubtrahend = changedSecond,

                        equation = $"{changedFirst} - {changedSecond} = ?",

                        answerMode = "input",
                        answerType = "number"
                    };

                    return CreateQuestion(questionNumber,questionTypeId,questionText,data,newDifference.ToString());
                }

                throw new InvalidOperationException(
                    "Could not generate a unique Operand Change Impact puzzle.");
            }


            if (code == "CONSTRAINT_MINIMUM_ADJUSTMENT")
            {
                int minimumTargetDifference = Math.Max(2, min / 2);

                for (int attempt = 0; attempt < 2000; attempt++)
                {
                    int subtrahend = _random.Next(min, max - 1);

                    int maximumTargetDifference =
                        max - subtrahend;

                    if (maximumTargetDifference <
                        minimumTargetDifference)
                    {
                        continue;
                    }

                    int targetDifference = _random.Next(minimumTargetDifference,maximumTargetDifference + 1);
                    int currentDifference = _random.Next(
                        1,
                        targetDifference);

                    int minuend = subtrahend + currentDifference;

                    int adjustment =
                        targetDifference - currentDifference;

                    int adjustedMinuend =
                        minuend + adjustment;

                    if (minuend < min ||
                        minuend > max ||
                        adjustedMinuend > max ||
                        adjustment <= 0)
                    {
                        continue;
                    }

                    string signature =
                        $"{minuend}:{subtrahend}:{targetDifference}";

                    if (!TryRegisterCombination(signature))
                        continue;

                    string questionText =
                        $"The current difference is {minuend} - {subtrahend}. " +
                        $"What is the smallest positive amount to add to {minuend} " +
                        $"so the new difference becomes {targetDifference}?";

                    object data = new
                    {
                        renderKey = "SubtractionConstraintEngineering",
                        questionType = code,
                        puzzleTitle = "Minimum Adjustment",

                        originalMinuend = minuend,
                        subtrahend,
                        currentDifference,
                        targetDifference,

                        equation =
                            $"({minuend} + x) - {subtrahend} = {targetDifference}",

                        answerMode = "input",
                        answerType = "number"
                    };

                    return CreateQuestion(questionNumber,questionTypeId,questionText,data,adjustment.ToString());
                }

                throw new InvalidOperationException(
                    "Could not generate a unique Minimum Adjustment puzzle.");
            }


            if (code == "CONSTRAINT_COUNT_VALID_PAIRS")
            {
                int minimumDifference =
                    Math.Max(2, span / 5);

                int maximumDifference = Math.Min(
                    span,
                    Math.Max(minimumDifference + 2, span * 3 / 5));

                bool IsValidDifference(int difference)
                {
                    return difference % 2 == 0 &&
                           difference >= minimumDifference &&
                           difference <= maximumDifference;
                }

                int ChooseDifference(
                    bool mustBeValid,
                    HashSet<int> usedDifferences)
                {
                    for (int attempt = 0; attempt < 5000; attempt++)
                    {
                        int difference = _random.Next(1, span + 1);

                        if (IsValidDifference(difference) != mustBeValid)
                            continue;

                        if (usedDifferences.Add(difference))
                            return difference;
                    }

                    return -1;
                }

                for (int attempt = 0; attempt < 300; attempt++)
                {
                    var usedDifferences = new HashSet<int>();
                    var usedEquations = new HashSet<string>();

                    int validCount = _random.Next(1, 6);
                    int invalidCount = 6 - validCount;

                    var cards = new List<(int minuend,int subtrahend,int difference,bool isValid)>();

                    bool failed = false;

                    for (int i = 0; i < validCount; i++)
                    {
                        int difference = ChooseDifference(mustBeValid: true,usedDifferences);

                        if (difference < 0)
                        {
                            failed = true;
                            break;
                        }

                        var equation = CreateEquationForDifference(
                            difference,
                            usedEquations);

                        cards.Add((equation.minuend,equation.subtrahend,difference,true));
                    }

                    if (failed)
                        continue;

                    for (int i = 0; i < invalidCount; i++)
                    {
                        int difference = ChooseDifference(
                            mustBeValid: false,
                            usedDifferences);

                        if (difference < 0)
                        {
                            failed = true;
                            break;
                        }

                        var equation = CreateEquationForDifference(
                            difference,
                            usedEquations);

                        cards.Add((equation.minuend,equation.subtrahend,difference,false));
                    }

                    if (failed || cards.Count != 6)
                        continue;

                    Shuffle(cards);

                    string signature = string.Join(
                        "|",
                        cards.Select(x =>
                            $"{x.minuend}-{x.subtrahend}"));

                    if (!TryRegisterCombination(signature))
                        continue;

                    string questionText =
        $"Count the equations whose difference is even and " +
        $"between {minimumDifference} and {maximumDifference}, " +
        "inclusive.";

                    var cardData = cards
                        .Select((x, index) => new
                        {
                            id = $"EQUATION_{index + 1}",
                            equation = $"{x.minuend} - {x.subtrahend}",
                            isValid = x.isValid
                        })
                        .ToArray();

                    // Store the correct equation IDs, not the numeric count.
                    string[] correctCardIds = cardData
                        .Where(x => x.isValid)
                        .Select(x => x.id)
                        .ToArray();

                    object data = new
                    {
                        renderKey = "SUBTRACTION_CONSTRAINT_ENGINEERING",
                        questionType = code,
                        puzzleTitle = "Count the Valid Pairs",

                        rule = new
                        {
                            parity = "even",
                            minimumDifference,
                            maximumDifference,
                            inclusive = true
                        },

                        cards = cardData
                            .Select(x => new
                            {
                                x.id,
                                x.equation
                            })
                            .ToArray(),

                        totalEquations = cards.Count,
                        answerMode = "multi-select",
                        answerType = "equation-ids"
                    };

                    return CreateQuestion(questionNumber,questionTypeId,questionText,data,JsonSerializer.Serialize(correctCardIds));
                }

                throw new InvalidOperationException(
                    "Could not generate a unique Count Valid Pairs puzzle.");
            }

            throw new ArgumentException(
                $"Unsupported Constraint Engineering question type: {code}");
        }
        private GeneratedQuestion GenerateSubtractionAlgorithmStudio(int questionNumber,int questionTypeId,int levelId,int difficultyId,QuestionType questionType,HashSet<string> usedGameCombinations)
        {
            if (questionType == null)
                throw new ArgumentNullException(nameof(questionType));

            if (usedGameCombinations == null)
                throw new ArgumentNullException(nameof(usedGameCombinations));

            string code =
                questionType.Code?.Trim().ToUpperInvariant() ?? string.Empty;

            string[] supportedCodes =
            {
        "ALGORITHM_COLUMN_ALIGNMENT",
        "ALGORITHM_REGROUP_TRACE",
        "ALGORITHM_PARTIAL_DIFFERENCE_ASSEMBLY",
        "ALGORITHM_INVERSE_VERIFICATION"
    };

            if (!supportedCodes.Contains(code))
            {
                throw new ArgumentException(
                    $"Unsupported Algorithm Studio question type: {code}");
            }

            int actualDifficulty = ResolveDifficulty(difficultyId);

            DifficultyRange range = GetDifficultyRange(
                SubtractionAlgorithmStudioDifficultyConfig.ByGrade,
                levelId,
                actualDifficulty);

            int min = range.Min;
            int max = range.Max;

            if (min < 1 || max <= min)
            {
                throw new InvalidOperationException(
                    $"Invalid Algorithm Studio range {min}-{max}.");
            }

            string keyPrefix =
                $"SUBTRACTION_ALGORITHM_STUDIO:{code}:" +
                $"L{levelId}:D{actualDifficulty}";

            string[] placesRightToLeft =
            {
        "ones",
        "tens",
        "hundreds",
        "thousands",
        "tenThousands",
        "hundredThousands",
        "millions"
    };

            bool TryRegister(string signature)
            {
                return usedGameCombinations.Add(
                    $"{keyPrefix}:{signature}");
            }

            int DigitCount(int value) =>
                value.ToString().Length;

            int?[] PlaceDigits(
                string digits,
                int columnCount,
                int offset,
                bool reverse = false)
            {
                int[] values = digits
                    .Select(ch => ch - '0')
                    .ToArray();

                if (reverse)
                    Array.Reverse(values);

                var result = new int?[columnCount];

                for (int i = 0; i < values.Length; i++)
                    result[offset + i] = values[i];

                return result;
            }

            bool NeedsBorrowing(int minuend, int subtrahend)
            {
                int borrowFromRight = 0;
                bool foundBorrow = false;

                while (minuend > 0 || subtrahend > 0)
                {
                    int topDigit = minuend % 10 - borrowFromRight;
                    int bottomDigit = subtrahend % 10;

                    if (topDigit < bottomDigit)
                    {
                        foundBorrow = true;
                        borrowFromRight = 1;
                    }
                    else
                    {
                        borrowFromRight = 0;
                    }

                    minuend /= 10;
                    subtrahend /= 10;
                }

                return foundBorrow;
            }

            bool CanSubtractWithoutBorrowingLocal(
                int minuend,
                int subtrahend)
            {
                if (minuend <= subtrahend)
                    return false;

                int first = minuend;
                int second = subtrahend;

                while (first > 0 || second > 0)
                {
                    if (first % 10 < second % 10)
                        return false;

                    first /= 10;
                    second /= 10;
                }

                return true;
            }


            if (code == "ALGORITHM_COLUMN_ALIGNMENT")
            {
                int digitCount = DigitCount(max);

                int minuendLow = Math.Max(min,(int)Math.Pow(10, digitCount - 1));

                int minuendHigh = Math.Min(max,(int)Math.Pow(10, digitCount) - 1);

                int subtrahendLow = Math.Max(min,(int)Math.Pow(10, digitCount - 2));

                int subtrahendHigh = Math.Min(max,(int)Math.Pow(10, digitCount - 1) - 1);

                for (int attempt = 0; attempt < 2000; attempt++)
                {
                    int minuend = _random.Next(minuendLow,minuendHigh + 1);

                    int subtrahend = _random.Next(subtrahendLow,subtrahendHigh + 1);

                    string subDigits = subtrahend.ToString();

                    if (minuend <= subtrahend ||
                        subDigits == new string(subDigits.Reverse().ToArray()))
                    {
                        continue;
                    }

                    string signature = $"{minuend}:{subtrahend}";

                    if (!TryRegister(signature))
                        continue;

                    var optionSpecs =
                        new List<(int?[] SubDigits, bool IsCorrect)>
                        {
                    (
                        PlaceDigits(
                            subDigits,
                            digitCount,
                            digitCount - subDigits.Length),
                        true
                    ),

                    // Incorrect: digits are left-aligned.
                    (
                        PlaceDigits(
                            subDigits,
                            digitCount,
                            0),
                        false
                    ),
                    (
                        PlaceDigits(
                            subDigits,
                            digitCount,
                            digitCount - subDigits.Length,
                            reverse: true),
                        false
                    )
                        };

                    Shuffle(optionSpecs);

                    var visibleOptions = new List<object>();
                    string correctOptionId = string.Empty;

                    for (int i = 0; i < optionSpecs.Count; i++)
                    {
                        string optionId = $"LAYOUT_{(char)('A' + i)}";

                        visibleOptions.Add(new
                        {
                            id = optionId,
                            minuendDigits = PlaceDigits(
                                minuend.ToString(),
                                digitCount,
                                0),
                            subtrahendDigits = optionSpecs[i].SubDigits
                        });

                        if (optionSpecs[i].IsCorrect)
                            correctOptionId = optionId;
                    }

                    string questionText =
                        $"Which layout correctly aligns {minuend} - {subtrahend} " +
                        "by place value? Choose the correct arrangement before calculating.";

                    object data = new
                    {
                        renderKey = "SUBTRACTION_ALGORITHM_STUDIO",
                        questionType = code,
                        puzzleTitle = "Align the Columns",

                        minuend,
                        subtrahend,

                        columns = placesRightToLeft
                            .Take(digitCount)
                            .Reverse()
                            .ToArray(),

                        options = visibleOptions,
                        answerMode = "single-choice"
                    };

                    return CreateQuestion(questionNumber,questionTypeId,questionText,data,correctOptionId);
                }

                throw new InvalidOperationException(
                    "Could not generate a unique Column Alignment question.");
            }

            if (code == "ALGORITHM_REGROUP_TRACE")
            {
                for (int attempt = 0; attempt < 3000; attempt++)
                {
                    int minuend = _random.Next(min + 1, max + 1);
                    int subtrahend = _random.Next(min, minuend);

                    if (DigitCount(minuend) != DigitCount(subtrahend))
                        continue;

                    if (!NeedsBorrowing(minuend, subtrahend))
                        continue;

                    string signature = $"{minuend}:{subtrahend}";

                    if (!TryRegister(signature))
                        continue;

                    string first = minuend.ToString();
                    string second = subtrahend.ToString();

                    var trace = new List<(int Position,string Place,int MinuendDigit,int SubtrahendDigit,int BorrowFromRight,int BorrowFromLeft,int AdjustedMinuendDigit,int DifferenceDigit)>();
                    int borrowFromRight = 0;

                    for (int position = 0;
                         position < first.Length;
                         position++)
                    {
                        int index = first.Length - 1 - position;

                        int topDigit = first[index] - '0';
                        int bottomDigit = second[index] - '0';

                        int adjustedDigit = topDigit - borrowFromRight;

                        int borrowFromLeft =
                            adjustedDigit < bottomDigit ? 1 : 0;

                        if (borrowFromLeft == 1)
                            adjustedDigit += 10;

                        int resultDigit = adjustedDigit - bottomDigit;

                        trace.Add((position,placesRightToLeft[position],topDigit,bottomDigit,borrowFromRight,borrowFromLeft,adjustedDigit,resultDigit));

                        borrowFromRight = borrowFromLeft;
                    }

                    string questionText =
                        $"Complete the column-by-column regrouping steps for " +
                        $"{minuend} - {subtrahend}. Fill in the borrowing information " +
                        "and the result digit in every column.";

                    object data = new
                    {
                        renderKey = "SUBTRACTION_ALGORITHM_STUDIO",
                        questionType = code,
                        puzzleTitle = "Trace the Regrouping",

                        minuend,
                        subtrahend,

                        columns = trace
                            .OrderByDescending(x => x.Position)
                            .Select(x => new
                            {
                                place = x.Place,
                                minuendDigit = x.MinuendDigit,
                                subtrahendDigit = x.SubtrahendDigit,
                                inputFields = new[]
                                {
                            "borrowFromRight",
                            "borrowFromLeft",
                            "differenceDigit"
                                }
                            })
                            .ToArray(),

                        answerMode = "regroup-trace"
                    };

                    object answer = new
                    {
                        columns = trace
                            .OrderByDescending(x => x.Position)
                            .Select(x => new
                            {
                                place = x.Place,
                                borrowFromRight = x.BorrowFromRight,
                                borrowFromLeft = x.BorrowFromLeft,
                                adjustedMinuendDigit =
                                    x.AdjustedMinuendDigit,
                                differenceDigit = x.DifferenceDigit
                            })
                            .ToArray(),

                        finalDifference = minuend - subtrahend
                    };

                    return CreateQuestion(questionNumber,questionTypeId,questionText,data,JsonSerializer.Serialize(answer));
                }

                throw new InvalidOperationException(
                    "Could not generate a unique Regroup Trace question.");
            }


            if (code == "ALGORITHM_PARTIAL_DIFFERENCE_ASSEMBLY")
            {
                int digitCount = DigitCount(max);

                int lowestNumber = Math.Max(
                    min,
                    (int)Math.Pow(10, digitCount - 1));

                int highestNumber = Math.Min(
                    max,
                    (int)Math.Pow(10, digitCount) - 1);

                for (int attempt = 0; attempt < 6000; attempt++)
                {
                    int minuend = _random.Next(
                        lowestNumber,
                        highestNumber + 1);

                    if (minuend <= lowestNumber)
                        continue;

                    int subtrahend = _random.Next(
                        lowestNumber,
                        minuend);

                    if (!CanSubtractWithoutBorrowingLocal(
                            minuend,
                            subtrahend))
                    {
                        continue;
                    }

                    string signature = $"{minuend}:{subtrahend}";

                    if (!TryRegister(signature))
                        continue;

                    var parts = new List<(
                        string Place,
                        int PlaceValue,
                        int MinuendDigit,
                        int SubtrahendDigit,
                        int PartialDifference)>();

                    for (int position = digitCount - 1;
                         position >= 0;
                         position--)
                    {
                        int placeValue = (int)Math.Pow(10, position);

                        int minuendDigit =
                            minuend / placeValue % 10;

                        int subtrahendDigit =
                            subtrahend / placeValue % 10;

                        int partialDifference =
                            (minuendDigit - subtrahendDigit) * placeValue;

                        parts.Add((placesRightToLeft[position],placeValue,minuendDigit,subtrahendDigit,partialDifference));
                    }

                    int sumOfParts = parts.Sum(x => x.PartialDifference);
                    int finalDifference = minuend - subtrahend;

                    if (sumOfParts != finalDifference)
                    {
                        throw new InvalidOperationException(
                            "Partial differences do not equal the final difference.");
                    }

                    string questionText =
                        $"Calculate each place-value contribution for " +
                        $"{minuend} - {subtrahend}. Then add the partial differences " +
                        "to obtain the final result.";

                    object data = new
                    {
                        renderKey = "SUBTRACTION_ALGORITHM_STUDIO",
                        questionType = code,
                        puzzleTitle = "Assemble the Partial Differences",

                        minuend,
                        subtrahend,

                        parts = parts.Select(x => new
                        {
                            place = x.Place,
                            placeValue = x.PlaceValue,
                            minuendDigit = x.MinuendDigit,
                            subtrahendDigit = x.SubtrahendDigit,

                            equation =
                                $"({x.MinuendDigit} - {x.SubtrahendDigit}) " +
                                $"× {x.PlaceValue} = ?"
                        }).ToArray(),

                        finalEquation = $"{minuend} - {subtrahend} = ?",
                        answerMode = "partial-differences"
                    };

                    object answer = new
                    {
                        parts = parts.Select(x => new
                        {
                            place = x.Place,
                            partialDifference = x.PartialDifference
                        }).ToArray(),

                        sumOfParts,
                        finalDifference
                    };

                    return CreateQuestion(
                        questionNumber,
                        questionTypeId,
                        questionText,
                        data,
                        JsonSerializer.Serialize(answer));
                }

                throw new InvalidOperationException(
                    "Could not generate a unique Partial Difference question.");
            }

            if (code == "ALGORITHM_INVERSE_VERIFICATION")
            {
                for (int attempt = 0; attempt < 3000; attempt++)
                {
                    int minuend = _random.Next(min + 1, max + 1);
                    int subtrahend = _random.Next(min, minuend);

                    int difference = minuend - subtrahend;

                    string signature = $"{minuend}:{subtrahend}";

                    if (!TryRegister(signature))
                        continue;

                    var options = new List<(
                        string Equation,
                        bool IsCorrect)>
            {
                (
                    $"{subtrahend} + {difference} = {minuend}",
                    true
                ),

                (
                    $"{subtrahend + 1} + {difference} = {minuend}",
                    false
                ),

                (
                    $"{subtrahend} + {difference + 1} = {minuend}",
                    false
                ),

                (
                    $"{subtrahend} + {difference} = {minuend + 1}",
                    false
                )
            };

                    Shuffle(options);

                    var visibleOptions = new List<object>();
                    string correctOptionId = string.Empty;

                    for (int i = 0; i < options.Count; i++)
                    {
                        string optionId = $"VERIFY_{(char)('A' + i)}";

                        visibleOptions.Add(new
                        {
                            id = optionId,
                            equation = options[i].Equation
                        });

                        if (options[i].IsCorrect)
                            correctOptionId = optionId;
                    }

                    string questionText =
                        $"The result of {minuend} - {subtrahend} is {difference}. " +
                        "Which addition equation correctly verifies the subtraction?";

                    object data = new
                    {
                        renderKey = "SUBTRACTION_ALGORITHM_STUDIO",
                        questionType = code,
                        puzzleTitle = "Verify with Addition",

                        minuend,
                        subtrahend,
                        difference,

                        subtractionEquation =
                            $"{minuend} - {subtrahend} = {difference}",

                        options = visibleOptions,
                        answerMode = "single-choice"
                    };

                    return CreateQuestion(questionNumber,questionTypeId,questionText,data,correctOptionId);
                }

                throw new InvalidOperationException(
                    "Could not generate a unique Inverse Verification question.");
            }

            throw new ArgumentException(
                $"Unsupported Algorithm Studio question type: {code}");
        }


    }
}
