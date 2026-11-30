using System;
using System.Collections.Generic;

namespace kids_app.Services
{
    public class WordHandwritingSettings
    {
        public int WordCount { get; set; }
        public int MissingLetterCount { get; set; }
        public int LetterSpacingCount { get; set; }
        public bool ShowGuide { get; set; }
        public bool IsMixed { get; set; }
    }

    public static class WordHandwritingDifficultyConfig
    {
        private static WordHandwritingSettings Create(
            int wordCount,
            int missingLetterCount,
            int letterSpacingCount,
            bool showGuide,
            bool isMixed = false)
        {
            return new WordHandwritingSettings
            {
                WordCount = wordCount,
                MissingLetterCount = missingLetterCount,
                LetterSpacingCount = letterSpacingCount,
                ShowGuide = showGuide,
                IsMixed = isMixed
            };
        }

        public static readonly Dictionary<int, Dictionary<int, WordHandwritingSettings>>
            DifficultySettings = new()
            {
                // LEVEL 1
                [1] = new()
                {
                    [1] = Create(4, 1, 1, true),
                    [2] = Create(5, 1, 1, true),
                    [3] = Create(5, 2, 2, false),
                    [4] = Create(6, 2, 2, false, true)
                },

                // LEVEL 2
                [2] = new()
                {
                    [1] = Create(5, 1, 1, true),
                    [2] = Create(6, 1, 2, true),
                    [3] = Create(6, 2, 2, false),
                    [4] = Create(7, 2, 3, false, true)
                },

                // LEVEL 3
                [3] = new()
                {
                    [1] = Create(6, 1, 2, true),
                    [2] = Create(7, 2, 2, true),
                    [3] = Create(7, 2, 3, false),
                    [4] = Create(8, 3, 3, false, true)
                },

                // LEVEL 4
                [4] = new()
                {
                    [1] = Create(6, 2, 2, true),
                    [2] = Create(7, 2, 3, true),
                    [3] = Create(8, 3, 3, false),
                    [4] = Create(8, 3, 4, false, true)
                }
            };
    }
}