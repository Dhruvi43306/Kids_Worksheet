using System.Collections.Generic;

namespace kids_app.Services
{
    public class WordBuildingSettings
    {
        public int WordCount { get; set; }
        public int MissingLetterCount { get; set; }
        public int ShuffleCount { get; set; }
        public int GivenLetterCount { get; set; }
        public bool ShowGuide { get; set; }
        public bool IsMixed { get; set; }
    }

    public static class WordBuildingDifficultyConfig
    {
        private static WordBuildingSettings Create(
            int wordCount,
            int missingLetterCount,
            int shuffleCount,
            int givenLetterCount,
            bool showGuide,
            bool isMixed = false)
        {
            return new WordBuildingSettings
            {
                WordCount = wordCount,
                MissingLetterCount = missingLetterCount,
                ShuffleCount = shuffleCount,
                GivenLetterCount = givenLetterCount,
                ShowGuide = showGuide,
                IsMixed = isMixed
            };
        }

        public static readonly Dictionary<int, Dictionary<int, WordBuildingSettings>>
            DifficultySettings = new()
            {
                // LEVEL 1
                [1] = new()
                {
                    [1] = Create(4, 1, 1, 1, true),
                    [2] = Create(5, 1, 1, 2, true),
                    [3] = Create(5, 2, 2, 1, false),
                    [4] = Create(6, 2, 2, 2, false, true)
                },

                // LEVEL 2
                [2] = new()
                {
                    [1] = Create(5, 1, 1, 2, true),
                    [2] = Create(6, 2, 2, 2, true),
                    [3] = Create(6, 2, 3, 1, false),
                    [4] = Create(7, 2, 3, 2, false, true)
                },

                // LEVEL 3
                [3] = new()
                {
                    [1] = Create(6, 2, 2, 2, true),
                    [2] = Create(7, 2, 3, 2, true),
                    [3] = Create(7, 3, 3, 1, false),
                    [4] = Create(8, 3, 4, 2, false, true)
                },

                // LEVEL 4
                [4] = new()
                {
                    [1] = Create(6, 2, 3, 2, true),
                    [2] = Create(7, 3, 3, 2, true),
                    [3] = Create(8, 3, 4, 1, false),
                    [4] = Create(8, 4, 4, 2, false, true)
                }
            };
    }
}