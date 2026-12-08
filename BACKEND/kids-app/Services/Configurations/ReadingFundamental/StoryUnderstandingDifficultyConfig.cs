
namespace kids_app.Services.Configurations.Reading
{
    public class StoryDifficultySettings
    {
        public int MinStorySentences { get; set; }
        public int MaxStorySentences { get; set; }
        public int MinOptions { get; set; }
        public int MaxOptions { get; set; }
        public int VocabularyLevel { get; set; }
    }

    public static class StoryUnderstandingDifficultyConfig
    {
        // Keys: Learning Level ID, then Difficulty ID.
        // Difficulty IDs: 1 = Easy, 2 = Medium, 3 = Hard, 4 = Advanced.
        public static readonly Dictionary<int, Dictionary<int, StoryDifficultySettings>>
            Settings = new()
            {
                [1] = new()
                {
                    [1] = new() { MinStorySentences = 2, MaxStorySentences = 3, MinOptions = 2, MaxOptions = 2, VocabularyLevel = 1 },
                    [2] = new() { MinStorySentences = 3, MaxStorySentences = 4, MinOptions = 2, MaxOptions = 3, VocabularyLevel = 1 },
                    [3] = new() { MinStorySentences = 3, MaxStorySentences = 4, MinOptions = 3, MaxOptions = 3, VocabularyLevel = 2 },
                    [4] = new() { MinStorySentences = 4, MaxStorySentences = 5, MinOptions = 3, MaxOptions = 4, VocabularyLevel = 2 }
                },

                [2] = new()
                {
                    [1] = new() { MinStorySentences = 3, MaxStorySentences = 4, MinOptions = 2, MaxOptions = 3, VocabularyLevel = 1 },
                    [2] = new() { MinStorySentences = 4, MaxStorySentences = 5, MinOptions = 3, MaxOptions = 3, VocabularyLevel = 2 },
                    [3] = new() { MinStorySentences = 5, MaxStorySentences = 6, MinOptions = 3, MaxOptions = 4, VocabularyLevel = 2 },
                    [4] = new() { MinStorySentences = 6, MaxStorySentences = 7, MinOptions = 4, MaxOptions = 4, VocabularyLevel = 3 }
                },

                [3] = new()
                {
                    [1] = new() { MinStorySentences = 4, MaxStorySentences = 5, MinOptions = 3, MaxOptions = 3, VocabularyLevel = 2 },
                    [2] = new() { MinStorySentences = 5, MaxStorySentences = 6, MinOptions = 3, MaxOptions = 4, VocabularyLevel = 2 },
                    [3] = new() { MinStorySentences = 6, MaxStorySentences = 7, MinOptions = 4, MaxOptions = 4, VocabularyLevel = 3 },
                    [4] = new() { MinStorySentences = 7, MaxStorySentences = 8, MinOptions = 4, MaxOptions = 4, VocabularyLevel = 3 }
                },

                [4] = new()
                {
                    [1] = new() { MinStorySentences = 5, MaxStorySentences = 6, MinOptions = 3, MaxOptions = 4, VocabularyLevel = 2 },
                    [2] = new() { MinStorySentences = 6, MaxStorySentences = 7, MinOptions = 4, MaxOptions = 4, VocabularyLevel = 3 },
                    [3] = new() { MinStorySentences = 7, MaxStorySentences = 8, MinOptions = 4, MaxOptions = 4, VocabularyLevel = 3 },
                    [4] = new() { MinStorySentences = 8, MaxStorySentences = 10, MinOptions = 4, MaxOptions = 4, VocabularyLevel = 4 }
                }
            };

        public static StoryDifficultySettings GetSettings(int levelId, int difficultyId)
        {
            if (!Settings.TryGetValue(levelId, out var levelSettings) ||
                !levelSettings.TryGetValue(difficultyId, out var settings))
            {
                throw new ArgumentException(
                    $"Story Understanding settings not found for Level {levelId}, Difficulty {difficultyId}.");
            }

            return settings;
        }
    }
}
