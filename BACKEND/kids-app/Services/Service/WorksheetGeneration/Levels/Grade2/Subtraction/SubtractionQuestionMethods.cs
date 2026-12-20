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
    
        private GeneratedQuestion GenerateSubtractionPixelMystery(int questionNumber,int questionTypeId,int levelId,int difficultyId,QuestionType questionType,HashSet<string> usedGameCombinations)
        {
            if (questionType == null)
                throw new ArgumentNullException(nameof(questionType));

            if (usedGameCombinations == null)
                throw new ArgumentNullException(nameof(usedGameCombinations));

            string code =
                questionType.Code?.Trim().ToUpperInvariant() ?? string.Empty;

            string[] supportedCodes =
            {
                    "PIXEL_COLOR_BY_DIFFERENCE",
                    "PIXEL_FIX_BROKEN_SQUARES",
                    "PIXEL_MATCH_DIFFERENCE",
                    "PIXEL_MISSING_EQUATION"
            };

            if (!supportedCodes.Contains(code))
            {
                throw new ArgumentException(
                    $"Unsupported Pixel Mystery question type: {code}");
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

            const int rows = 4;
            const int columns = 4;
            const int cellCount = rows * columns;

            // A small pixel-art rocket pattern.
            // The correct layout is kept out of the visible question data.
            string[,] pixelLayout =
            {
                { "BLUE", "BLUE", "YELLOW", "BLUE" },
                { "BLUE", "RED",  "CYAN",   "RED"  },
                { "RED",  "RED",  "RED",    "ORANGE" },
                { "BLUE", "RED",  "ORANGE", "BLUE" }
            };

            var colors = new List<(string Name, string Hex)>
           {
                ("BLUE",   "#60A5FA"),
                ("RED",    "#F87171"),
                ("YELLOW", "#FACC15"),
                ("CYAN",   "#22D3EE"),
                ("ORANGE", "#FB923C")
        };

            int maxDifference = Math.Min(
                max - min,
                Math.Max(5, max / 4));

            if (maxDifference < colors.Count)
            {
                throw new InvalidOperationException(
                    "The current number range is too small for the Pixel Mystery palette.");
            }

            var possibleDifferences = Enumerable
                .Range(1, maxDifference)
                .ToList();

            Shuffle(possibleDifferences);

            var selectedDifferences = possibleDifferences
                .Take(colors.Count)
                .OrderBy(x => x)
                .ToList();
            var colorFrequency = colors
                .Select(color =>
                {
                    int count = 0;

                    for (int row = 0; row < rows; row++)
                    {
                        for (int column = 0; column < columns; column++)
                        {
                            if (pixelLayout[row, column] == color.Name)
                                count++;
                        }
                    }

                    return new
                    {
                        color.Name,
                        Count = count
                    };
                })
                .OrderByDescending(x => x.Count)
                .ThenBy(x => x.Name)
                .ToList();

            var differenceByColor = new Dictionary<string, int>();

            for (int i = 0; i < colorFrequency.Count; i++)
            {
                differenceByColor[colorFrequency[i].Name] =
                    selectedDifferences[i];
            }

            foreach (var frequency in colorFrequency)
            {
                int difference = differenceByColor[frequency.Name];

                int availableEquationCount =
                    max - min - difference + 1;

                if (availableEquationCount < frequency.Count)
                {
                    throw new InvalidOperationException(
                        $"Not enough unique equations for color {frequency.Name}. " +
                        "Use a larger number range or a smaller pixel pattern.");
                }
            }

            var colorKey = colors
                .Select(color => new
                {
                    color = color.Name,
                    hex = color.Hex,
                    difference = differenceByColor[color.Name]
                })
                .ToArray();

            string keyPrefix =
                $"SUBTRACTION_PIXEL_MYSTERY:{code}:L{levelId}:D{actualDifficulty}";

            (int Start, int TakeAway, int Result) CreateEquation(
                int result,
                HashSet<string> usedEquations)
            {
                int lowestStart = min + result;

                if (lowestStart > max)
                {
                    throw new InvalidOperationException(
                        $"Cannot create an equation for difference {result}.");
                }

                var availableStarts = Enumerable
                    .Range(lowestStart, max - lowestStart + 1)
                    .Where(start =>
                        !usedEquations.Contains($"{start}:{start - result}"))
                    .ToList();

                if (availableStarts.Count == 0)
                {
                    throw new InvalidOperationException(
                        $"No unused equations remain for difference {result}.");
                }

                int first = availableStarts[
                    _random.Next(availableStarts.Count)];

                int second = first - result;

                usedEquations.Add($"{first}:{second}");

                return (first, second, result);
            }

            List<(
                string Id,
                int Row,
                int Column,
                int Start,
                int TakeAway,
                int Result,
                string ExpectedColor)> BuildGrid(
                    HashSet<string> usedEquations)
            {
                var cells = new List<(
                    string Id,
                    int Row,
                    int Column,
                    int Start,
                    int TakeAway,
                    int Result,
                    string ExpectedColor)>();

                for (int row = 0; row < rows; row++)
                {
                    for (int column = 0; column < columns; column++)
                    {
                        int index = row * columns + column;

                        string expectedColor = pixelLayout[row, column];

                        int result = differenceByColor[expectedColor];

                        var equation = CreateEquation(result, usedEquations);

                        cells.Add((
                            $"PIXEL_{index + 1:D2}",
                            row,
                            column,
                            equation.Start,
                            equation.TakeAway,
                            equation.Result,
                            expectedColor));
                    }
                }

                return cells;
            }

            string GridSignature(
                IEnumerable<(string Id, int Row, int Column,
                    int Start, int TakeAway, int Result, string ExpectedColor)> cells)
            {
                return string.Join(
                    "|",
                    cells.Select(x => $"{x.Start}-{x.TakeAway}"));
            }


            if (code == "PIXEL_COLOR_BY_DIFFERENCE")
            {
                for (int attempt = 0; attempt < 200; attempt++)
                {
                    var usedEquations = new HashSet<string>();
                    var cells = BuildGrid(usedEquations);

                    string combinationKey =
                        $"{keyPrefix}:{GridSignature(cells)}";

                    if (!usedGameCombinations.Add(combinationKey))
                        continue;

                    var correctColors = cells.ToDictionary(
                        x => x.Id,
                        x => x.ExpectedColor);

                    string questionText =
                        "Solve each subtraction equation and select its matching color. " +
                        "Color all the pixels to reveal the hidden picture.";

                    object data = new
                    {
                        renderKey = "SUBTRACTION_PIXEL_MYSTERY",
                        questionType = code,
                        puzzleTitle = "Reveal the Hidden Picture",
                        instructions =
                            "Solve each equation. Match its difference to the color key.",
                        rows,
                        columns,
                        colorKey,
                        cells = cells.Select(x => new
                        {
                            id = x.Id,
                            row = x.Row,
                            column = x.Column,
                            equation = $"{x.Start} - {x.TakeAway} = ?",
                            colorOptions = colors.Select(c => c.Name).ToArray()
                        }).ToArray(),
                        answerMode = "pixel-colors"
                    };

                    return CreateQuestion(
                        questionNumber,
                        questionTypeId,
                        questionText,
                        data,
                        System.Text.Json.JsonSerializer.Serialize(correctColors));
                }

                throw new InvalidOperationException(
                    "Could not generate a unique Pixel Color puzzle.");
            }


            if (code == "PIXEL_FIX_BROKEN_SQUARES")
            {
                for (int attempt = 0; attempt < 200; attempt++)
                {
                    var usedEquations = new HashSet<string>();
                    var cells = BuildGrid(usedEquations);

                    var shuffledIndices = Enumerable
                        .Range(0, cellCount)
                        .ToList();

                    Shuffle(shuffledIndices);

                    var brokenIndices = shuffledIndices
                        .Take(4)
                        .ToHashSet();

                    var correctRepairs = new Dictionary<string, string>();
                    var visibleCells = new List<object>();
                    var signature = new List<string>();

                    foreach (var cell in cells)
                    {
                        bool isBroken = brokenIndices.Contains(
                            cell.Row * columns + cell.Column);

                        string shownColor = cell.ExpectedColor;

                        if (isBroken)
                        {
                            var alternatives = colors
                                .Select(c => c.Name)
                                .Where(name => name != cell.ExpectedColor)
                                .ToList();

                            shownColor = alternatives[
                                _random.Next(alternatives.Count)];

                            correctRepairs[cell.Id] = cell.ExpectedColor;
                        }

                        visibleCells.Add(new
                        {
                            id = cell.Id,
                            row = cell.Row,
                            column = cell.Column,
                            equation = $"{cell.Start} - {cell.TakeAway} = ?",
                            shownColor
                        });

                        signature.Add(
                            $"{cell.Start}-{cell.TakeAway}-{shownColor}");
                    }

                    string combinationKey =
                        $"{keyPrefix}:{string.Join("|", signature)}";

                    if (!usedGameCombinations.Add(combinationKey))
                        continue;

                    string questionText =
                        "Four pixels are colored incorrectly. Use the equations and " +
                        "color key to identify and repair the four broken pixels.";

                    object data = new
                    {
                        renderKey = "SUBTRACTION_PIXEL_MYSTERY",
                        questionType = code,
                        puzzleTitle = "Repair the Broken Pixels",
                        instructions =
                            "Check each equation against the color key. Fix the four " +
                            "pixels whose displayed colors are incorrect.",
                        rows,
                        columns,
                        colorKey,
                        cells = visibleCells,
                        brokenPixelCount = 4,
                        answerMode = "repair-pixels"
                    };

                    return CreateQuestion(
                        questionNumber,
                        questionTypeId,
                        questionText,
                        data,
                        System.Text.Json.JsonSerializer.Serialize(correctRepairs));
                }

                throw new InvalidOperationException(
                    "Could not generate a unique Broken Pixels puzzle.");
            }

            if (code == "PIXEL_MATCH_DIFFERENCE")
            {
                for (int attempt = 0; attempt < 200; attempt++)
                {
                    int targetDifference = selectedDifferences[
                        _random.Next(selectedDifferences.Count)];

                    var distractorDifferences = Enumerable
                        .Range(1, max - min)
                        .Where(x => x != targetDifference)
                        .ToList();

                    if (distractorDifferences.Count < 6)
                        continue;

                    Shuffle(distractorDifferences);

                    var usedEquations = new HashSet<string>();

                    var rawCards = new List<(
                        int Start,
                        int TakeAway,
                        int Result,
                        bool IsMatch)>();

                    for (int i = 0; i < 2; i++)
                    {
                        var equation = CreateEquation(
                            targetDifference,
                            usedEquations);

                        rawCards.Add((
                            equation.Start,
                            equation.TakeAway,
                            equation.Result,
                            true));
                    }

                    foreach (int difference in distractorDifferences.Take(6))
                    {
                        var equation = CreateEquation(
                            difference,
                            usedEquations);

                        rawCards.Add((
                            equation.Start,
                            equation.TakeAway,
                            equation.Result,
                            false));
                    }

                    Shuffle(rawCards);

                    string combinationKey =
                        $"{keyPrefix}:{targetDifference}:" +
                        string.Join("|", rawCards.Select(x =>
                            $"{x.Start}-{x.TakeAway}"));

                    if (!usedGameCombinations.Add(combinationKey))
                        continue;

                    var cards = rawCards
                        .Select((x, index) => new
                        {
                            id = $"PIXEL_{index + 1:D2}",
                            row = index / 4,
                            column = index % 4,
                            equation = $"{x.Start} - {x.TakeAway}"
                        })
                        .ToArray();

                    var answerIds = rawCards
                        .Select((x, index) => new
                        {
                            x.IsMatch,
                            id = $"PIXEL_{index + 1:D2}"
                        })
                        .Where(x => x.IsMatch)
                        .Select(x => x.id)
                        .ToArray();

                    string questionText =
                        $"Find the two pixel cards whose subtraction answers equal " +
                        $"{targetDifference}.";

                    object data = new
                    {
                        renderKey = "SUBTRACTION_PIXEL_MYSTERY",
                        questionType = code,
                        puzzleTitle = "Find the Matching Pixels",
                        instructions =
                            "Solve each equation. Select exactly two cards with the target difference.",
                        targetDifference,
                        rows = 2,
                        columns = 4,
                        cells = cards,
                        requiredSelections = 2,
                        answerMode = "multi-select"
                    };

                    return CreateQuestion(
                        questionNumber,
                        questionTypeId,
                        questionText,
                        data,
                        System.Text.Json.JsonSerializer.Serialize(answerIds));
                }

                throw new InvalidOperationException(
                    "Could not generate a unique Matching Pixels puzzle.");
            }


            if (code == "PIXEL_MISSING_EQUATION")
            {
                for (int attempt = 0; attempt < 200; attempt++)
                {
                    var usedEquations = new HashSet<string>();
                    var cells = BuildGrid(usedEquations);

                    string combinationKey =
                        $"{keyPrefix}:MISSING:{GridSignature(cells)}";

                    if (!usedGameCombinations.Add(combinationKey))
                        continue;

                    var answers = cells.ToDictionary(
                        x => x.Id,
                        x => x.Result);

                    string questionText =
                        "Complete the missing number in every subtraction equation. " +
                        "Use the color key to reveal the hidden picture.";

                    object data = new
                    {
                        renderKey = "SUBTRACTION_PIXEL_MYSTERY",
                        questionType = code,
                        puzzleTitle = "Complete the Missing Pixels",
                        instructions =
                            "Find the missing difference in each equation. " +
                            "Use each correct answer to determine its pixel color.",
                        rows,
                        columns,
                        colorKey,
                        cells = cells.Select(x => new
                        {
                            id = x.Id,
                            row = x.Row,
                            column = x.Column,
                            equation = $"{x.Start} - {x.TakeAway} = ?",
                            missingPart = "difference"
                        }).ToArray(),
                        answerMode = "pixel-missing-numbers",
                        answerType = "number"
                    };

                    return CreateQuestion(
                        questionNumber,
                        questionTypeId,
                        questionText,
                        data,
                        System.Text.Json.JsonSerializer.Serialize(answers));
                }

                throw new InvalidOperationException(
                    "Could not generate a unique Missing Equation puzzle.");
            }

            throw new ArgumentException(
                $"Unsupported Pixel Mystery question type: {code}");
        }
        private GeneratedQuestion GenerateSubtractionEscapeVault(int questionNumber,int questionTypeId,int levelId,int difficultyId,QuestionType questionType,HashSet<string> usedGameCombinations)
        {
            if (questionType == null)
                throw new ArgumentNullException(nameof(questionType));

            if (usedGameCombinations == null)
                throw new ArgumentNullException(nameof(usedGameCombinations));

            string code =
                questionType.Code?.Trim().ToUpperInvariant() ?? string.Empty;

            string[] supportedCodes =
            {
                "VAULT_CIPHER_CODE",
                "VAULT_SECURITY_FILTER",
                "VAULT_LOCK_RANKING",
                "VAULT_NUMBER_TILE_KEY"
            };

            if (!supportedCodes.Contains(code))
            {
                throw new ArgumentException(
                    $"Unsupported subtraction escape-vault question type: {code}",
                    nameof(questionType));
            }

            int actualDifficulty = ResolveDifficulty(difficultyId);

            DifficultyRange range = GetDifficultyRange(
                SubtractionDifficultyConfig.ByGrade,
                levelId,
                actualDifficulty);

            int minStart = Math.Max(1, range.Min);
            int maxNumber = range.Max;

            if (maxNumber - minStart < 3 || maxNumber < 5)
            {
                throw new InvalidOperationException(
                    $"The number range {minStart}-{maxNumber} is too small " +
                    "to generate an Escape Vault puzzle.");
            }

            (int start, int takeAway, int result) CreateEquation(int result)
            {
                int lowestStart = Math.Max(minStart, result + 1);

                if (lowestStart > maxNumber)
                {
                    throw new InvalidOperationException(
                        $"Cannot create a subtraction equation for result {result} " +
                        $"inside range {minStart}-{maxNumber}.");
                }

                int start = _random.Next(lowestStart, maxNumber + 1);

                return (start,start - result,result);
            }

            List<int> PickDistinctResults(
                IEnumerable<int> source,
                int count)
            {
                var values = source.Distinct().ToList();

                if (values.Count < count)
                {
                    throw new InvalidOperationException(
                        $"Not enough distinct results are available for {code}.");
                }

                Shuffle(values);

                return values.Take(count).ToList();
            }


            if (code == "VAULT_CIPHER_CODE")
            {
                var symbols = new List<(string name, string icon)>
        {
            ("STAR", "⭐"),
            ("KEY", "🔑"),
            ("ROCKET", "🚀"),
            ("CROWN", "👑"),
            ("DIAMOND", "💎"),
            ("MOON", "🌙")
        };

                for (int attempt = 0; attempt < 500; attempt++)
                {
                    var results = PickDistinctResults(
                        Enumerable.Range(1, maxNumber - 1),
                        3);

                    Shuffle(symbols);

                    var selectedSymbols = symbols.Take(3).ToList();

                    var equations = results
                        .Select((result, index) =>
                        {
                            var equation = CreateEquation(result);

                            return (start: equation.start,takeAway: equation.takeAway,result: equation.result,symbolName: selectedSymbols[index].name,symbol: selectedSymbols[index].icon);
                        })
                        .ToList();

                    Shuffle(equations);

                    string combinationKey =
                        $"{code}:" +
                        string.Join(
                            "|",
                            equations.Select(x =>
                                $"{x.start}-{x.takeAway}:{x.symbolName}"));

                    if (!usedGameCombinations.Add(combinationKey))
                        continue;

                    string answer = string.Join(
                        "-",
                        equations.Select(x => x.symbolName));

                    string questionText =
                        "The vault needs a three-symbol code. Solve each subtraction " +
                        "equation, then use the number-to-symbol key to reveal the code.";

                    object data = new
                    {
                        renderKey = "SUBTRACTION_ESCAPE_VAULT",
                        questionType = code,
                        puzzleTitle = "Secret Cipher Lock",

                        instructions =
                            "Solve the equations in order. Match each answer to " +
                            "the symbol key, then enter the symbols in the same order.",

                        symbolKey = equations
                            .OrderBy(x => x.result)
                            .Select(x => new
                            {
                                value = x.result,
                                symbolName = x.symbolName,
                                symbol = x.symbol
                            })
                            .ToArray(),

                        equations = equations
                            .Select((x, index) => new
                            {
                                id = $"EQUATION_{index + 1}",
                                equation =
                                    $"{x.start} - {x.takeAway} = ?"
                            })
                            .ToArray(),

                        answerMode = "symbol-sequence",
                        symbolCount = 3
                    };

                    return CreateQuestion(questionNumber,questionTypeId,questionText,data,answer);
                }

                throw new InvalidOperationException(
                    "Could not generate an unused Secret Cipher Lock puzzle.");
            }

            if (code == "VAULT_SECURITY_FILTER")
            {
                int threshold = Math.Min(10,Math.Max(3, maxNumber / 2));

                var matchingResults = Enumerable
                    .Range(1, maxNumber - 1)
                    .Where(x => x % 2 == 1 && x > threshold)
                    .ToList();

                var nonMatchingResults = Enumerable
                    .Range(1, maxNumber - 1)
                    .Where(x => !(x % 2 == 1 && x > threshold))
                    .ToList();

                if (matchingResults.Count < 2 ||
                    nonMatchingResults.Count < 2)
                {
                    throw new InvalidOperationException(
                        $"The range {minStart}-{maxNumber} does not provide enough " +
                        "matching and non-matching results for the Security Scanner.");
                }

                for (int attempt = 0; attempt < 500; attempt++)
                {
                    var selectedResults = PickDistinctResults(
                            matchingResults, 2)
                        .Concat(
                            PickDistinctResults(nonMatchingResults, 2))
                        .ToList();

                    var cards =
                        new List<(string id, int start, int takeAway, int result)>();

                    foreach (int result in selectedResults)
                    {
                        var equation = CreateEquation(result);

                        cards.Add((
                            string.Empty,
                            equation.start,
                            equation.takeAway,
                            equation.result));
                    }

                    Shuffle(cards);

                    for (int i = 0; i < cards.Count; i++)
                    {
                        cards[i] = ($"CARD_{(char)('A' + i)}",cards[i].start,cards[i].takeAway,cards[i].result);
                    }

                    string combinationKey =
                        $"{code}:{threshold}:" +
                        string.Join(
                            "|",
                            cards.Select(x =>
                                $"{x.start}-{x.takeAway}"));

                    if (!usedGameCombinations.Add(combinationKey))
                        continue;

                    string answer = string.Join(
                        ",",
                        cards
                            .Where(x =>
                                x.result % 2 == 1 &&
                                x.result > threshold)
                            .Select(x => x.id)
                            .OrderBy(x => x, StringComparer.Ordinal));

                    string conditionText =
                        $"odd and greater than {threshold}";

                    string questionText =
                        $"The security scanner accepts answers that are {conditionText}. " +
                        "Select every subtraction card that passes the scanner.";

                    object data = new
                    {
                        renderKey = "SUBTRACTION_ESCAPE_VAULT",
                        questionType = code,
                        puzzleTitle = "Security Scanner",

                        instructions =
                            "Select all cards that satisfy the scanner rule.",

                        targetRule = new
                        {
                            parity = "odd",
                            greaterThan = threshold,
                            description = conditionText
                        },

                        cards = cards
                            .Select(x => new
                            {
                                id = x.id,
                                equation = $"{x.start} - {x.takeAway}"
                            })
                            .ToArray(),

                        answerMode = "multi-select",
                        minimumCorrectSelections = 2,
                        maximumCorrectSelections = 2
                    };

                    return CreateQuestion(
                        questionNumber,
                        questionTypeId,
                        questionText,
                        data,
                        answer);
                }

                throw new InvalidOperationException(
                    "Could not generate an unused Security Scanner puzzle.");
            }


            if (code == "VAULT_LOCK_RANKING")
            {
                for (int attempt = 0; attempt < 500; attempt++)
                {
                    var results = PickDistinctResults(
                        Enumerable.Range(1, maxNumber - 1),
                        4);

                    var cards =
                        new List<(string id, int start, int takeAway, int result)>();

                    foreach (int result in results)
                    {
                        var equation = CreateEquation(result);

                        cards.Add((
                            string.Empty,
                            equation.start,
                            equation.takeAway,
                            equation.result));
                    }

                    Shuffle(cards);

                    for (int i = 0; i < cards.Count; i++)
                    {
                        cards[i] = ($"LOCK_{(char)('A' + i)}",cards[i].start,cards[i].takeAway,cards[i].result);
                    }

                    string combinationKey = $"{code}:" + string.Join("|",cards.Select(x =>$"{x.start}-{x.takeAway}"));

                    if (!usedGameCombinations.Add(combinationKey))
                        continue;

                    string answer = string.Join(
                        ",",
                        cards
                            .OrderBy(x => x.result)
                            .Select(x => x.id));

                    string questionText =
                        "Calculate the four lock cards. Arrange them from the smallest " +
                        "subtraction answer to the largest to discover the unlock order.";

                    object data = new
                    {
                        renderKey = "SUBTRACTION_ESCAPE_VAULT",
                        questionType = code,
                        puzzleTitle = "Combination Lock Ranking",

                        instructions =
                            "Put the cards in ascending order: smallest difference " +
                            "first and largest difference last.",

                        cards = cards
                            .Select(x => new
                            {
                                id = x.id,
                                equation = $"{x.start} - {x.takeAway}"
                            })
                            .ToArray(),

                        order = "ascending",
                        answerMode = "order-cards",
                        cardCount = 4
                    };

                    return CreateQuestion(
                        questionNumber,
                        questionTypeId,
                        questionText,
                        data,
                        answer);
                }

                throw new InvalidOperationException(
                    "Could not generate an unused Combination Lock Ranking puzzle.");
            }


            if (code == "VAULT_NUMBER_TILE_KEY")
            {
                var numberPool = Enumerable
                    .Range(minStart, maxNumber - minStart + 1)
                    .ToList();

                for (int attempt = 0; attempt < 1000; attempt++)
                {
                    Shuffle(numberPool);

                    var tileNumbers = numberPool.Take(4).ToList();

                    if (tileNumbers.Distinct().Count() != 4)
                        continue;

                    var positivePairs = (
                        from start in tileNumbers
                        from takeAway in tileNumbers
                        where start > takeAway
                        select (
                            start,
                            takeAway,
                            difference: start - takeAway))
                        .ToList();

                    var uniqueDifferencePairs = positivePairs
                        .Where(pair =>
                            positivePairs.Count(
                                other => other.difference == pair.difference) == 1)
                        .ToList();

                    if (uniqueDifferencePairs.Count == 0)
                        continue;

                    var chosenPair = uniqueDifferencePairs[
                        _random.Next(uniqueDifferencePairs.Count)];

                    var tiles = tileNumbers
                        .Select((number, index) =>
                            (id: $"TILE_{(char)('A' + index)}", number))
                        .ToList();

                    var startTile = tiles.Single(
                        x => x.number == chosenPair.start);

                    var takeAwayTile = tiles.Single(
                        x => x.number == chosenPair.takeAway);

                    int targetDifference = chosenPair.difference;

                    string combinationKey =
                        $"{code}:{targetDifference}:" +
                        string.Join("|", tiles.Select(x => x.number));

                    if (!usedGameCombinations.Add(combinationKey))
                        continue;

                    string questionText =
                        $"The vault key must show a subtraction answer of {targetDifference}. " +
                        "Choose two number tiles and place them in order to build the key.";

                    object data = new
                    {
                        renderKey = "SUBTRACTION_ESCAPE_VAULT",
                        questionType = code,
                        puzzleTitle = "Build the Missing Key",

                        instructions =
                            $"Choose a starting number and a number to subtract " +
                            $"so the answer is {targetDifference}.",

                        targetDifference,

                        numberTiles = tiles
                            .Select(x => new
                            {
                                id = x.id,
                                number = x.number
                            })
                            .ToArray(),

                        @operator = "-",
                        answerMode = "ordered-two-tiles",
                        tileCount = 4
                    };

                    string answer =
                        $"{startTile.id},{takeAwayTile.id}";

                    return CreateQuestion(questionNumber,questionTypeId,questionText,data,answer);
                }

                throw new InvalidOperationException(
                    "Could not generate an unused Build the Missing Key puzzle.");
            }

            throw new ArgumentException(
                $"Unsupported subtraction escape-vault question type: {code}",
                nameof(questionType));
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

        private GeneratedQuestion GenerateSubtractionNumberStrategyLab(int questionNumber, int questionTypeId, int levelId, int difficultyId, QuestionType questionType, HashSet<string> usedGameCombinations)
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
        private GeneratedQuestion GenerateSubtractionNumberPropertiesLab(int questionNumber, int questionTypeId, int levelId, int difficultyId, QuestionType questionType, HashSet<string> usedGameCombinations)
        {
            if (questionType == null)
                throw new ArgumentNullException(nameof(questionType));

            if (usedGameCombinations == null)
                throw new ArgumentNullException(nameof(usedGameCombinations));

            string code =
                questionType.Code?.Trim().ToUpperInvariant() ?? string.Empty;

            int actualDifficulty = ResolveDifficulty(difficultyId);

            DifficultyRange range = GetDifficultyRange(SubtractionNumberPropertiesDifficultyConfig.ByGrade, levelId, actualDifficulty);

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

                    candidates.Add((number, reversed, number - reversed));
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

                return CreateQuestion(questionNumber, questionTypeId, questionText, data, selected.difference.ToString());
            }


            if (code == "NUMERIC_BORROWING_PREDICTOR")
            {
                var candidates = new List<(int minuend, int subtrahend, bool needsBorrow)>();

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

                    candidates.Add((minuend, subtrahend, NeedsBorrowing(minuend, subtrahend)));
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

                return CreateQuestion(questionNumber, questionTypeId, questionText, data, answer);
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

                                arrangements.Add((minuend, subtrahend, minuend - subtrahend));
                            }

                var candidates = new List<(string digits, int minuend, int subtrahend, int difference)>();

                foreach (var entry in arrangementsByDigitSet)
                {
                    int maximumDifference = entry.Value.Max(x => x.difference);

                    var winners = entry.Value
                        .Where(x => x.difference == maximumDifference)
                        .ToList();

                    if (winners.Count != 1)
                        continue;

                    candidates.Add((entry.Key, winners[0].minuend, winners[0].subtrahend, winners[0].difference));
                }

                var selected = GetUnusedCandidate(candidates, keyPrefix, x => x.digits, usedGameCombinations);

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

                return CreateQuestion(questionNumber, questionTypeId, questionText, data, JsonSerializer.Serialize(answer));
            }

            throw new ArgumentException(
                $"Unsupported number-properties question type: {code}");
        }

    }
}
