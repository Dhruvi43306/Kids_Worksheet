using kids_app.Models;

namespace kids_app.Services.Configurations
{
    public class WritingWordsDifficultySettings
    {
        public int WordCount { get; set; }
        public int MinimumWordLength { get; set; }
        public int MaximumWordLength { get; set; }
        public bool ShowWordGuide { get; set; }
    }

    public static class WritingWordsDifficultyConfig
    {
        public static readonly Dictionary<int, Dictionary<int, WritingWordsDifficultySettings>> Settings = new()
        {
            // Level 1
            [1] = new()
            {
                [1] = new() { WordCount = 2, MinimumWordLength = 2, MaximumWordLength = 3, ShowWordGuide = true },
                [2] = new() { WordCount = 3, MinimumWordLength = 2, MaximumWordLength = 3, ShowWordGuide = true },
                [3] = new() { WordCount = 3, MinimumWordLength = 2, MaximumWordLength = 3, ShowWordGuide = false },
                [4] = new() { WordCount = 4, MinimumWordLength = 2, MaximumWordLength = 3, ShowWordGuide = false }
            },

            // Level 2
            [2] = new()
            {
                [1] = new() { WordCount = 3, MinimumWordLength = 3, MaximumWordLength = 4, ShowWordGuide = true },
                [2] = new() { WordCount = 3, MinimumWordLength = 3, MaximumWordLength = 5, ShowWordGuide = true },
                [3] = new() { WordCount = 4, MinimumWordLength = 3, MaximumWordLength = 5, ShowWordGuide = false },
                [4] = new() { WordCount = 4, MinimumWordLength = 3, MaximumWordLength = 6, ShowWordGuide = false }
            },

            // Level 3
            [3] = new()
            {
                [1] = new() { WordCount = 3, MinimumWordLength = 4, MaximumWordLength = 5, ShowWordGuide = true },
                [2] = new() { WordCount = 4, MinimumWordLength = 4, MaximumWordLength = 6, ShowWordGuide = true },
                [3] = new() { WordCount = 4, MinimumWordLength = 4, MaximumWordLength = 7, ShowWordGuide = false },
                [4] = new() { WordCount = 5, MinimumWordLength = 4, MaximumWordLength = 7, ShowWordGuide = false }
            },

            // Level 4
            [4] = new()
            {
                [1] = new() { WordCount = 4, MinimumWordLength = 5, MaximumWordLength = 6, ShowWordGuide = true },
                [2] = new() { WordCount = 4, MinimumWordLength = 5, MaximumWordLength = 7, ShowWordGuide = true },
                [3] = new() { WordCount = 5, MinimumWordLength = 5, MaximumWordLength = 8, ShowWordGuide = false },
                [4] = new() { WordCount = 6, MinimumWordLength = 5, MaximumWordLength = 10, ShowWordGuide = false }
            }
        };

        public static WritingWordsDifficultySettings GetSettings(
            int levelId,
            int difficultyId)
        {
            if (!Settings.TryGetValue(levelId, out var levelSettings))
            {
                throw new ArgumentException(
                    $"Unsupported writing words level: {levelId}",
                    nameof(levelId));
            }

            if (!levelSettings.TryGetValue(difficultyId, out var settings))
            {
                throw new ArgumentException(
                    $"Unsupported writing words difficulty: {difficultyId}",
                    nameof(difficultyId));
            }

            return settings;
        }

        public static List<VisualStyleItem> SelectUniqueItems(
            List<VisualStyleItem> visualStyleItems,
            int levelId,
            int difficultyId,
            HashSet<string> usedGameCombinations)
        {
            var settings = GetSettings(levelId, difficultyId);

            var candidates = visualStyleItems
                .Where(x =>
                    x.IsActive &&
                    !string.IsNullOrWhiteSpace(x.ItemName) &&
                    x.ItemName.Trim().Length >= settings.MinimumWordLength &&
                    x.ItemName.Trim().Length <= settings.MaximumWordLength)
                .GroupBy(x => x.ItemName!.Trim(),
                    StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .ToList();

            if (candidates.Count < settings.WordCount)
            {
                throw new InvalidOperationException(
                    $"Not enough VisualStyleItems for Level {levelId}, " +
                    $"Difficulty {difficultyId}. Required: {settings.WordCount}, " +
                    $"Available: {candidates.Count}.");
            }

            string keyPrefix = $"WRITING_WORDS:{levelId}:{difficultyId}";

            var availableCombinations = new List<List<VisualStyleItem>>();

            void BuildCombinations(
                int startIndex,
                List<VisualStyleItem> current)
            {
                if (current.Count == settings.WordCount)
                {
                    string combinationKey = GetCombinationKey(
                        keyPrefix,
                        current);

                    if (!usedGameCombinations.Contains(combinationKey))
                    {
                        availableCombinations.Add(current.ToList());
                    }

                    return;
                }

                for (int i = startIndex; i < candidates.Count; i++)
                {
                    current.Add(candidates[i]);

                    BuildCombinations(i + 1, current);

                    current.RemoveAt(current.Count - 1);
                }
            }

            BuildCombinations(0, new List<VisualStyleItem>());

            if (availableCombinations.Count == 0)
            {
                throw new InvalidOperationException(
                    $"All unique word combinations have been used for " +
                    $"Level {levelId}, Difficulty {difficultyId}.");
            }

            var selected = availableCombinations[
                Random.Shared.Next(availableCombinations.Count)];

            string selectedKey = GetCombinationKey(
                keyPrefix,
                selected);

            usedGameCombinations.Add(selectedKey);

            return selected;
        }

        private static string GetCombinationKey(
            string keyPrefix,
            List<VisualStyleItem> items)
        {
            var ids = items
                .Select(x => x.VisualStyleItemId)
                .OrderBy(x => x);

            return $"{keyPrefix}:{string.Join(",", ids)}";
        }
    }
}