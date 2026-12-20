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
     
        private GeneratedQuestion GenerateVisualSubtractionQuestion(int questionNumber,int questionTypeId,int levelId,int difficultyId,QuestionType questionType,List<string> visualIcons,HashSet<string> usedGameCombinations)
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
                questionType.Code?.Trim().ToUpperInvariant()
                ?? string.Empty;

            if (code != "UNFILLED_LEVEL_SHIFT" &&
                code != "MYSTERY_STORAGE_CHEST" &&
                code != "CALENDAR_SUBTRACTION_MISSING_DAYS")
            {
                throw new ArgumentException(
                    $"Unsupported visual subtraction question type: {code}");
            }


            if (code == "CALENDAR_SUBTRACTION_MISSING_DAYS")
            {
                CalendarSubtractionRange calendarRange = GetCalendarSubtractionRange(levelId, difficultyId);

                var calendarCandidates = new List<(int startDay, int targetDay, int daysBack)>();

                for (int candidateStartDay = calendarRange.MinStartDay; candidateStartDay <= calendarRange.MaxStartDay; candidateStartDay++)
                {
                    int maximumDaysBack = Math.Min(calendarRange.MaxDaysBack, candidateStartDay - 1);

                    for (int candidateDaysBack = calendarRange.MinDaysBack; candidateDaysBack <= maximumDaysBack; candidateDaysBack++)
                    {
                        int candidateTargetDay = candidateStartDay - candidateDaysBack;

                        if (candidateTargetDay < 1)
                        {
                            continue;
                        }
                        calendarCandidates.Add((candidateStartDay, candidateTargetDay, candidateDaysBack));
                    }
                }

                if (calendarCandidates.Count == 0)
                {
                    throw new InvalidOperationException(
                        $"No valid calendar subtraction combinations exist " +
                        $"for level {levelId}.");
                }

                var calendarSelected = GetUnusedCandidate(calendarCandidates,"CALENDAR_SUBTRACTION_MISSING_DAYS",x => $"{x.startDay}:{x.targetDay}",usedGameCombinations);

                int startDay = calendarSelected.startDay;
                int targetDay = calendarSelected.targetDay;
                int daysBack = calendarSelected.daysBack;

                var calendarDays = Enumerable
                    .Range(1, 31)
                    .Select(day => new
                    {
                        day,
                        isStartDay = day == startDay,
                        isTargetDay = day == targetDay,
                        isBetweenDates =
                            day > targetDay && day < startDay
                    })
                    .ToList();

                var calendarData = new
                {
                   questionType = code,
                   calendar = new
                   {
                       min = 1,
                       max = 31
                   },
                   startDay,
                   targetDay,
                   daysBack,
                   calendarDays,
                   missingPosition = "daysBack",
                   equation = $"{startDay} - ? = {targetDay}",
                   selectionMode = "input",
                   answerType = "number"
                };

                string calendarQuestionText =
                    $"The starting date is {startDay} and the target date " +
                    $"is {targetDay}. How many days must you move backward?";

                return CreateQuestion(questionNumber,questionTypeId,calendarQuestionText,calendarData,daysBack.ToString());
            }
            DifficultyRange range = GetDifficultyRange(SubtractionDifficultyConfig.ByGrade,levelId,difficultyId);

            int min = range.Min;
            int max = range.Max;

            if (min < 1 || min >= max)
            {
                throw new InvalidOperationException(
                    $"Invalid visual subtraction range {min}-{max} " +
                    $"for level {levelId}.");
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
                    $"No valid visual subtraction combinations exist " +
                    $"for level {levelId}, range {min}-{max}.");
            }

            var selected = GetUnusedCandidate(candidates,$"VISUAL_SUBTRACTION_{code}",x => $"{x.first}:{x.second}",usedGameCombinations);

            int firstNumber = selected.first;
            int secondNumber = selected.second;
            int difference = selected.difference;

            string questionText;
            string answer = difference.ToString();
            object data;

            switch (code)
            {

                case "UNFILLED_LEVEL_SHIFT":
                    {
                        var blocks = Enumerable
                            .Range(0, firstNumber)
                            .Select(index => new
                            {
                                position = index + 1,
                                state = index < secondNumber? "empty": "filled",
                                isFilled = index >= secondNumber
                            })
                            .ToList();

                        questionText =
                            $"A container starts with {firstNumber} filled blocks. " +
                            $"{secondNumber} blocks are emptied. " +
                            "How many filled blocks remain?";

                        data = new
                        {
                           questionType = code,
                           startCount = firstNumber,
                           emptiedCount = secondNumber,
                           remainingCount = difference,
                           blocks,
                           equation = $"{firstNumber} - {secondNumber} = ?",
                           selectionMode = "input",
                           answerType = "number"
                        };

                        break;
                    }

                case "MYSTERY_STORAGE_CHEST":
                    {
                        string icon = GetDatabaseVisualIcon(visualIcons,questionNumber);

                        var visibleObjects = Enumerable
                            .Repeat(icon, secondNumber)
                            .ToList();

                        questionText =
                            $"There are {firstNumber} objects in total. " +
                            $"You can see {secondNumber} objects outside the chest. " +
                            "How many objects are hidden inside?";

                        data = new
                        {
                          questionType = code,
                          icon,
                          totalCount = firstNumber,
                          visibleCount = secondNumber,
                          hiddenCount = difference,
                          visibleObjects,
                          equation = $"{firstNumber} - {secondNumber} = ?",
                          selectionMode = "input",
                          answerType = "number"
                        };

                        break;
                    }

                default:
                    throw new ArgumentException(
                        $"Unsupported visual subtraction question type: {code}");
            }

            return CreateQuestion(questionNumber,questionTypeId,questionText,data,answer);
        }
        private GeneratedQuestion GenerateTwoStepSubtractionStory(int questionNumber,int questionTypeId,int levelId,int difficultyId,QuestionType questionType,HashSet<string> usedGameCombinations)
        {
            if (questionType == null)
                throw new ArgumentNullException(nameof(questionType));

            if (usedGameCombinations == null)
                throw new ArgumentNullException(nameof(usedGameCombinations));

            string code = questionType.Code?.Trim().ToUpperInvariant() ?? "";

            string[] supportedTypes =
            {
        "STORY_GIVE_AWAY_TWICE",
        "STORY_BUS_PASSENGERS",
        "STORY_SPEND_TWICE",
        "STORY_USE_SUPPLIES"
    };

            if (!supportedTypes.Contains(code))
                throw new ArgumentException(
                    $"Unsupported story question type: {code}");

            int actualDifficulty = ResolveDifficulty(difficultyId);

            DifficultyRange range = GetDifficultyRange(
                SubtractionDifficultyConfig.ByGrade,
                levelId,
                actualDifficulty);

            int min = range.Min;
            int max = range.Max;

            var candidates =
                new List<(int start, int first, int second, int remaining)>();

            for (int start = Math.Max(3, min); start <= max; start++)
            {
                for (int first = 1; first < start - 1; first++)
                {
                    for (int second = 1; second < start - first; second++)
                    {
                        int remaining = start - first - second;

                        if (remaining < 1)
                            continue;

                        candidates.Add((start, first, second, remaining));
                    }
                }
            }

            if (candidates.Count == 0)
                throw new InvalidOperationException(
                    $"No valid story questions for level {levelId}, range {min}-{max}.");

            var selected = GetUnusedCandidate(
                candidates,
                $"TWO_STEP_STORY_{code}",
                x => $"{x.start}:{x.first}:{x.second}",
                usedGameCombinations);

            int startCount = selected.start;
            int firstTakeAway = selected.first;
            int secondTakeAway = selected.second;
            int afterFirst = startCount - firstTakeAway;
            int remainingCount = selected.remaining;

            string subject;
            string item;
            string action1;
            string action2;
            string questionText;

            switch (code)
            {
                case "STORY_GIVE_AWAY_TWICE":
                    subject = "Riya";
                    item = "stickers";
                    action1 = $"gives away {firstTakeAway}";
                    action2 = $"gives away {secondTakeAway} more";
                    questionText =
                        $"{subject} has {startCount} {item}. " +
                        $"She {action1} and then {action2}. " +
                        $"How many {item} are left?";
                    break;

                case "STORY_BUS_PASSENGERS":
                    subject = "A bus";
                    item = "passengers";
                    action1 = $"lets {firstTakeAway} passengers get off";
                    action2 = $"lets {secondTakeAway} more passengers get off";
                    questionText =
                        $"{subject} has {startCount} {item}. " +
                        $"At the first stop, it {action1}. " +
                        $"At the next stop, it {action2}. " +
                        $"How many passengers remain on the bus?";
                    break;

                case "STORY_SPEND_TWICE":
                    subject = "Aarav";
                    item = "coins";
                    action1 = $"spends {firstTakeAway} coins";
                    action2 = $"spends {secondTakeAway} more coins";
                    questionText =
                        $"{subject} has {startCount} {item}. " +
                        $"He {action1} and then {action2}. " +
                        $"How many coins does he have left?";
                    break;

                default: // STORY_USE_SUPPLIES
                    subject = "Mia";
                    item = "crayons";
                    action1 = $"uses {firstTakeAway} crayons";
                    action2 = $"uses {secondTakeAway} more crayons";
                    questionText =
                        $"{subject} has {startCount} {item}. " +
                        $"She {action1} and then {action2}. " +
                        $"How many crayons are unused?";
                    break;
            }

            object data = new
            {
                renderKey = "TWO_STEP_SUBTRACTION_STORY",
                questionType = code,
                startCount,
                firstTakeAway,
                remainingAfterFirst = afterFirst,
                secondTakeAway,
                remainingCount,
                story = questionText,
                equation = $"{startCount} - {firstTakeAway} - {secondTakeAway} = ?",
                steps = new[]
                {
            new
            {
                step = 1,
                equation = $"{startCount} - {firstTakeAway} = ?",
                answer = afterFirst
            },
            new
            {
                step = 2,
                equation = $"{afterFirst} - {secondTakeAway} = ?",
                answer = remainingCount
            }
        },
                selectionMode = "input",
                answerType = "number"
            };

            return CreateQuestion(
                questionNumber,
                questionTypeId,
                questionText,
                data,
                remainingCount.ToString());
        }
        private GeneratedQuestion GenerateSubtractionDetective(int questionNumber,int questionTypeId,int levelId,int difficultyId,QuestionType questionType,HashSet<string> usedGameCombinations)
        {
            if (questionType == null)
                throw new ArgumentNullException(nameof(questionType));

            if (usedGameCombinations == null)
                throw new ArgumentNullException(nameof(usedGameCombinations));

            string code = questionType.Code?.Trim().ToUpperInvariant() ?? "";

            int actualDifficulty = ResolveDifficulty(difficultyId);

            DifficultyRange range = GetDifficultyRange(
                SubtractionDifficultyConfig.ByGrade,
                levelId,
                actualDifficulty);

            int min = Math.Max(2, range.Min);
            int max = range.Max;

            if (min > max)
                throw new InvalidOperationException(
                    $"Invalid detective range {min}-{max}.");

            switch (code)
            {
                case "DETECTIVE_MISSING_NUMBER":
                    {
                        var candidates = new List<(int start, int takeAway, int result)>();

                        for (int start = min; start <= max; start++)
                        {
                            for (int takeAway = 1; takeAway < start; takeAway++)
                            {
                                int result = start - takeAway;

                                if (result >= 1)
                                    candidates.Add((start, takeAway, result));
                            }
                        }

                        if (candidates.Count == 0)
                            throw new InvalidOperationException(
                                "No missing-number questions are available.");

                        var selected = GetUnusedCandidate(
                            candidates,
                            $"SUBTRACTION_DETECTIVE_{code}",
                            x => $"{x.start}:{x.takeAway}:{x.result}",
                            usedGameCombinations);

                        int missingNumber = selected.takeAway;

                        string text =
                            $"{selected.start} - □ = {selected.result}. " +
                            "Find the missing number.";

                        object data = new
                        {
                            renderKey = "SUBTRACTION_DETECTIVE",
                            questionType = code,
                            startNumber = selected.start,
                            missingPosition = "subtrahend",
                            result = selected.result,
                            equation = $"{selected.start} - □ = {selected.result}",
                            selectionMode = "input",
                            answerType = "number"
                        };

                        return CreateQuestion(
                            questionNumber, questionTypeId, text, data,
                            missingNumber.ToString());
                    }

                case "DETECTIVE_FIND_ERROR":
                    {
                        var candidates = new List<
                            (int start, int takeAway, int wrongAnswer)>();

                        for (int start = min; start <= max; start++)
                        {
                            for (int takeAway = 1; takeAway < start; takeAway++)
                            {
                                int correctAnswer = start - takeAway;

                                for (int wrong = 0; wrong <= max; wrong++)
                                {
                                    if (wrong != correctAnswer)
                                    {
                                        candidates.Add((start, takeAway, wrong));
                                    }
                                }
                            }
                        }

                        if (candidates.Count == 0)
                            throw new InvalidOperationException(
                                "No calculation-error questions are available.");

                        var selected = GetUnusedCandidate(
                            candidates,
                            $"SUBTRACTION_DETECTIVE_{code}",
                            x => $"{x.start}:{x.takeAway}:{x.wrongAnswer}",
                            usedGameCombinations);

                        int correct = selected.start - selected.takeAway;

                        string text =
                            $"A child says {selected.start} - {selected.takeAway} " +
                            $"= {selected.wrongAnswer}. Is the answer correct?";

                        object data = new
                        {
                            renderKey = "SUBTRACTION_DETECTIVE",
                            questionType = code,
                            startNumber = selected.start,
                            takeAway = selected.takeAway,
                            shownAnswer = selected.wrongAnswer,
                            correctAnswer = correct,
                            equation =
                                $"{selected.start} - {selected.takeAway} = {selected.wrongAnswer}",
                            options = new[] { "Correct", "Incorrect" },
                            selectionMode = "choice"
                        };

                        return CreateQuestion(
                            questionNumber, questionTypeId, text, data,
                            $"Incorrect. The correct answer is {correct}.");
                    }

                case "DETECTIVE_MATCH_EQUATION":
                    {
                        var candidates = new List<
                            (int target, int start, int takeAway)>();

                        for (int target = 1; target < max; target++)
                        {
                            for (int start = min; start <= max; start++)
                            {
                                int takeAway = start - target;

                                if (takeAway >= 1 && takeAway < start)
                                {
                                    candidates.Add((target, start, takeAway));
                                }
                            }
                        }

                        if (candidates.Count == 0)
                            throw new InvalidOperationException(
                                "No equation-matching questions are available.");

                        var selected = GetUnusedCandidate(candidates,$"SUBTRACTION_DETECTIVE_{code}",x => $"{x.target}:{x.start}:{x.takeAway}",usedGameCombinations);

                        string correctEquation = $"{selected.start} - {selected.takeAway}";

                        var wrongOptions = new List<string>();

                        for (int start = min; start <= max; start++)
                        {
                            for (int takeAway = 1; takeAway < start; takeAway++)
                            {
                                if (start - takeAway == selected.target)
                                    continue;

                                string equation = $"{start} - {takeAway}";

                                if (!wrongOptions.Contains(equation))
                                    wrongOptions.Add(equation);
                            }
                        }

                        if (wrongOptions.Count < 2)
                            throw new InvalidOperationException(
                                "Not enough unique incorrect equations are available.");

                        for (int i = wrongOptions.Count - 1; i > 0; i--)
                        {
                            int j = _random.Next(i + 1);
                            (wrongOptions[i], wrongOptions[j]) =
                                (wrongOptions[j], wrongOptions[i]);
                        }

                        var options = new List<string>
                       {
                        correctEquation,
                        wrongOptions[0],
                        wrongOptions[1]
                        };

                        for (int i = options.Count - 1; i > 0; i--)
                        {
                            int j = _random.Next(i + 1);
                            (options[i], options[j]) = (options[j], options[i]);
                        }

                        string text =
                            $"Which subtraction equation equals {selected.target}?";

                        object data = new
                        {
                            renderKey = "SUBTRACTION_DETECTIVE",
                            questionType = code,
                            targetNumber = selected.target,
                            options,
                            selectionMode = "choice"
                        };

                        return CreateQuestion(
                            questionNumber, questionTypeId, text, data,
                            correctEquation);
                    }

                case "DETECTIVE_NUMBER_CHAIN":
                    {
                        var candidates = new List<
                            (int start, int firstTakeAway, int secondTakeAway)>();

                        for (int start = min; start <= max; start++)
                        {
                            for (int first = 1; first < start - 1; first++)
                            {
                                for (int second = 1; second < start - first; second++)
                                {
                                    int final = start - first - second;

                                    if (final >= 1)
                                        candidates.Add((start, first, second));
                                }
                            }
                        }

                        if (candidates.Count == 0)
                            throw new InvalidOperationException(
                                "No number-chain questions are available.");

                        var selected = GetUnusedCandidate(
                            candidates,
                            $"SUBTRACTION_DETECTIVE_{code}",
                            x => $"{x.start}:{x.firstTakeAway}:{x.secondTakeAway}",
                            usedGameCombinations);

                        int missingNumber = selected.start - selected.firstTakeAway;
                        int finalNumber = missingNumber - selected.secondTakeAway;

                        string text =
                            $"{selected.start} → -{selected.firstTakeAway} → □ " +
                            $"→ -{selected.secondTakeAway} → {finalNumber}. " +
                            "Find the missing number.";

                        object data = new
                        {
                            renderKey = "SUBTRACTION_DETECTIVE",
                            questionType = code,
                            startNumber = selected.start,
                            firstTakeAway = selected.firstTakeAway,
                            secondTakeAway = selected.secondTakeAway,
                            missingNumber,
                            finalNumber,
                            selectionMode = "input",
                            answerType = "number"
                        };

                        return CreateQuestion(questionNumber, questionTypeId, text, data,missingNumber.ToString());
                    }

                default:
                    throw new ArgumentException(
                        $"Unsupported subtraction detective type: {code}");
            }
        }
        private GeneratedQuestion GenerateMentalSubtraction(int questionNumber,int questionTypeId,int levelId,int difficultyId,QuestionType questionType,HashSet<string> usedGameCombinations)
        {
            if (questionType == null)
                throw new ArgumentNullException(nameof(questionType));

            if (usedGameCombinations == null)
                throw new ArgumentNullException(nameof(usedGameCombinations));

            string code = questionType.Code?.Trim().ToUpperInvariant()?? string.Empty;

            string[] supportedTypes =
            {
    "SUBTRACT_WITHIN_ZERO_TEN",
    "SUBTRACT_BY_COUNTING_BACK",
    "SUBTRACT_BY_COUNTING_UP",
    "MISSING_MINUEND_OR_SUBTRAHEND_WITHIN_TEN",
    "SUBTRACT_WITHIN_ONE_TWENTY",
    "SUBTRACT_ONE_DIGIT_FROM_ONE_HUNDREDD_NO_REGROUPING",
    "SUBTRACT_ONE_DIGIT_FROM_ONE_HUNDREED_MISSING_NUMBERS",
    "SUBTRACT_WHOLE_TENS",
    "SUBTRACT_WHOLE_TENS_MISSING_NUMBERS",
    "SUBTRACT_FROM_WHOLE_TENS"
};

            if (!supportedTypes.Contains(code))
            {
                throw new ArgumentException(
                    $"Unsupported mental subtraction question type: {code}");
            }

            if (!supportedTypes.Contains(code))
            {
                throw new ArgumentException(
                    $"Unsupported mental subtraction question type: {code}");
            }

            int actualDifficulty = ResolveDifficulty(difficultyId);

            if (!SubtractionDifficultyConfig.ByGrade.TryGetValue(
                    levelId,
                    out var configuredRanges))
            {
                throw new ArgumentException(
                    $"Subtraction difficulty configuration not found for level {levelId}.");
            }

            if (actualDifficulty < 1 ||
                actualDifficulty > configuredRanges.Length)
            {
                throw new ArgumentException(
                    $"Difficulty {actualDifficulty} is not configured for level {levelId}.");
            }

            DifficultyRange range = configuredRanges[actualDifficulty - 1];

            int configuredMin = Math.Max(1, range.Min);
            int configuredMax = range.Max;

            var candidates =
                new List<(int start, int takeAway, int result, string? missingPosition)>();

            void AddCandidate(int start,int takeAway,string? missingPosition = null)
            {
                if (start < configuredMin || start > configuredMax)
                    return;

                int result = start - takeAway;

                if (result < 0)
                    return;

                candidates.Add((start, takeAway, result, missingPosition));
            }


            if (code == "SUBTRACT_WITHIN_ZERO_TEN")
            {
                int upperBound = Math.Min(10, configuredMax);

                for (int start = configuredMin;
                     start <= upperBound;
                     start++)
                {
                    for (int takeAway = 1;
                         takeAway <= start;
                         takeAway++)
                    {
                        AddCandidate(start, takeAway);
                    }
                }
            }


            else if (code == "SUBTRACT_BY_COUNTING_BACK")
            {
                int maximumSteps = actualDifficulty switch
                {
                    1 => 5,
                    2 => 8,
                    3 => 10,
                    _ => throw new ArgumentOutOfRangeException(nameof(difficultyId))
                };

                for (int start = Math.Max(2, configuredMin);start <= configuredMax;start++)
                {
                    for (int steps = 1;
                         steps <= Math.Min(maximumSteps, start);
                         steps++)
                    {
                        AddCandidate(start, steps);
                    }
                }
            }


            else if (code == "SUBTRACT_BY_COUNTING_UP")
            {
                int maximumSteps = actualDifficulty switch
                {
                    1 => 5,
                    2 => 8,
                    3 => 10,
                    _ => throw new ArgumentOutOfRangeException(nameof(difficultyId))
                };

                for (int lower = configuredMin;
                     lower <= configuredMax;
                     lower++)
                {
                    for (int steps = 1;
                         steps <= maximumSteps &&
                         lower + steps <= configuredMax;
                         steps++)
                    {
                        int upper = lower + steps;

                        AddCandidate(upper, lower);
                    }
                }
            }

            else if (code == "MISSING_MINUEND_OR_SUBTRAHEND_WITHIN_TEN")
            {
                int upperBound = Math.Min(10, configuredMax);

                for (int start = configuredMin;
                     start <= upperBound;
                     start++)
                {
                    for (int takeAway = 1;
                         takeAway < start;
                         takeAway++)
                    {
                        AddCandidate(start, takeAway, "minuend");
                        AddCandidate(start, takeAway, "subtrahend");
                    }
                }
            }


            else if (code == "SUBTRACT_WITHIN_ONE_TWENTY")
            {
                int upperBound = Math.Min(20, configuredMax);

                for (int start = configuredMin;
                     start <= upperBound;
                     start++)
                {
                    for (int takeAway = 1;
                         takeAway < start;
                         takeAway++)
                    {
                        AddCandidate(start, takeAway);
                    }
                }
            }

            else if (
                code == "SUBTRACT_ONE_DIGIT_FROM_ONE_HUNDREDD_NO_REGROUPING" ||
                code == "SUBTRACT_ONE_DIGIT_FROM_ONE_HUNDREED_MISSING_NUMBERS")
            {
                int upperBound = Math.Min(100, configuredMax);

                bool isMissingNumber =
                    code == "SUBTRACT_ONE_DIGIT_FROM_ONE_HUNDREED_MISSING_NUMBERS";

                for (int start = configuredMin;start <= upperBound;start++)
                {
                    for (int takeAway = 1;takeAway <= 9 && takeAway < start;takeAway++)
                    {
                        if (!CanSubtractWithoutBorrowing(start, takeAway))
                            continue;

                        AddCandidate(start,takeAway,isMissingNumber ? "subtrahend" : null);
                    }
                }
            }

            else if (code == "SUBTRACT_WHOLE_TENS" ||code == "SUBTRACT_WHOLE_TENS_MISSING_NUMBERS")
            {
                int firstWholeTen = ((configuredMin + 9) / 10) * 10;

                int lastWholeTen = (configuredMax / 10) * 10;

                bool isMissingNumber =  code == "SUBTRACT_WHOLE_TENS_MISSING_NUMBERS";

                for (int start = firstWholeTen;start <= lastWholeTen;start += 10)
                {
                    for (int takeAway = firstWholeTen;takeAway < start && takeAway <= lastWholeTen;takeAway += 10)
                    {
                        if (isMissingNumber)
                        {
                            AddCandidate(start, takeAway, "minuend");
                            AddCandidate(start, takeAway, "subtrahend");
                            AddCandidate(start, takeAway, "difference");
                        }
                        else
                        {
                            AddCandidate(start, takeAway);
                        }
                    }
                }
            }

            else if (code == "SUBTRACT_FROM_WHOLE_TENS")
            {
                int firstWholeTen = ((configuredMin + 9) / 10) * 10;

                int lastWholeTen = (configuredMax / 10) * 10;

                for (int start = firstWholeTen;start <= lastWholeTen;start += 10)
                {
                    for (int takeAway = 1;takeAway <= 9;takeAway++)
                    {
                        AddCandidate(start, takeAway);
                    }
                }
            }


            if (candidates.Count == 0)
            {
                throw new InvalidOperationException(
                    $"No candidates are available for {code}, " +
                    $"level {levelId}, difficulty {actualDifficulty}, " +
                    $"configured range {range.Min}-{range.Max}. " +
                    "Check whether the configured range supports this category.");
            }

            var selected = GetUnusedCandidate(candidates,$"MENTAL_SUBTRACTION_{code}",x => $"{x.start}:{x.takeAway}:{x.missingPosition}",usedGameCombinations);

            int startNumber = selected.start;
            int takeAwayNumber = selected.takeAway;
            int resultNumber = selected.result;
            string? missingPosition = selected.missingPosition;


            string equation;
            string questionText;
            string answer;

            switch (missingPosition)
            {
                case "minuend":
                    equation = $"? - {takeAwayNumber} = {resultNumber}";
                    answer = startNumber.ToString();
                    questionText = $"{equation}. Find the missing number.";
                    break;

                case "subtrahend":
                    equation = $"{startNumber} - ? = {resultNumber}";
                    answer = takeAwayNumber.ToString();
                    questionText = $"{equation}. Find the missing number.";
                    break;

                case "difference":
                    equation = $"{startNumber} - {takeAwayNumber} = ?";
                    answer = resultNumber.ToString();
                    questionText = $"{equation}. Find the missing number.";
                    break;

                default:
                    equation = $"{startNumber} - {takeAwayNumber} = ?";
                    answer = resultNumber.ToString();
                    questionText = equation;
                    break;
            }

            if (code == "SUBTRACT_BY_COUNTING_BACK")
            {
                questionText =
                    $"{startNumber} - {takeAwayNumber} = ?";
            }
            else if (code == "SUBTRACT_BY_COUNTING_UP")
            {
                questionText =
                    $"{startNumber} - {takeAwayNumber} = ?";
            }

            List<int?> countingBackNumbers = code == "SUBTRACT_BY_COUNTING_BACK"
                    ? Enumerable
                        .Range(0, takeAwayNumber + 1)
                        .Select(index =>
                            index == takeAwayNumber
                                ? (int?)null
                                : startNumber - index)
                        .ToList()
                    : new List<int?>();

            List<int> countingUpNumbers = code == "SUBTRACT_BY_COUNTING_UP"
                    ? Enumerable
                        .Range(0, resultNumber + 1)
                        .Select(index => takeAwayNumber + index)
                        .ToList()
                    : new List<int>();

            object data = new
            {
               questionType = code,
               startNumber = missingPosition == "minuend"? (int?)null: startNumber,
               takeAway = missingPosition == "subtrahend"? (int?)null: takeAwayNumber,
               difference = missingPosition == "difference"? (int?)null: resultNumber,
               missingPosition = missingPosition ?? "difference",
               equation,
               countingBackNumbers,
               countingUpNumbers,
               countingSteps =  code == "SUBTRACT_BY_COUNTING_BACK"? (int?)takeAwayNumber: code == "SUBTRACT_BY_COUNTING_UP"? resultNumber: null,
               selectionMode = "input",
               answerType = "number"
            };

            return CreateQuestion(questionNumber,questionTypeId,questionText,data,answer);
        }
    


    }
}
