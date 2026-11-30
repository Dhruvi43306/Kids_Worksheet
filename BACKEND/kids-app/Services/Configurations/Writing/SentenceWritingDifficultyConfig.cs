using System.Collections.Generic;

namespace kids_app.Services
{
    public class SentenceWritingSettings
    {
        public int SentenceCount { get; set; }
        public int MissingWordCount { get; set; }
        public int GivenWordCount { get; set; }
        public int JumbledWordCount { get; set; }
        public bool ShowGuide { get; set; }
        public bool IsMixed { get; set; }
    }

    public static class SentenceWritingDifficultyConfig
    {
        private static SentenceWritingSettings Create(
            int sentenceCount,
            int missingWordCount,
            int givenWordCount,
            int jumbledWordCount,
            bool showGuide,
            bool isMixed = false)
        {
            return new SentenceWritingSettings
            {
                SentenceCount = sentenceCount,
                MissingWordCount = missingWordCount,
                GivenWordCount = givenWordCount,
                JumbledWordCount = jumbledWordCount,
                ShowGuide = showGuide,
                IsMixed = isMixed
            };
        }

        public static readonly Dictionary<int, Dictionary<int, SentenceWritingSettings>>
            DifficultySettings = new()
            {
                // LEVEL 1
                [1] = new()
                {
                    [1] = Create(4, 1, 1, 3, true),
                    [2] = Create(5, 1, 1, 4, true),
                    [3] = Create(5, 2, 2, 4, false),
                    [4] = Create(6, 2, 2, 5, false, true)
                },

                // LEVEL 2
                [2] = new()
                {
                    [1] = Create(5, 1, 1, 4, true),
                    [2] = Create(6, 1, 2, 5, true),
                    [3] = Create(6, 2, 2, 6, false),
                    [4] = Create(7, 2, 3, 6, false, true)
                },

                // LEVEL 3
                [3] = new()
                {
                    [1] = Create(6, 1, 2, 5, true),
                    [2] = Create(7, 2, 2, 6, true),
                    [3] = Create(7, 2, 3, 7, false),
                    [4] = Create(8, 3, 3, 7, false, true)
                },

                // LEVEL 4
                [4] = new()
                {
                    [1] = Create(6, 2, 2, 6, true),
                    [2] = Create(7, 2, 3, 7, true),
                    [3] = Create(8, 3, 3, 8, false),
                    [4] = Create(8, 3, 4, 8, false, true)
                }
            };
    }
}