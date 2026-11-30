using System.Collections.Generic;

namespace kids_app.Services
{
    public class StoryWritingSettings
    {
        public int StoryCount { get; set; }
        public int WritingLines { get; set; }
        public int EventCount { get; set; }
        public int ClueCount { get; set; }
        public bool ShowGuide { get; set; }
        public bool IsMixed { get; set; }
    }

    public static class StoryWritingDifficultyConfig
    {
        private static StoryWritingSettings Create(
            int storyCount,
            int writingLines,
            int eventCount,
            int clueCount,
            bool showGuide,
            bool isMixed = false)
        {
            return new StoryWritingSettings
            {
                StoryCount = storyCount,
                WritingLines = writingLines,
                EventCount = eventCount,
                ClueCount = clueCount,
                ShowGuide = showGuide,
                IsMixed = isMixed
            };
        }

        public static readonly Dictionary<int, Dictionary<int, StoryWritingSettings>>
            DifficultySettings = new()
            {
                // LEVEL 1
                [1] = new()
                {
                    [1] = Create(2, 2, 3, 2, true),
                    [2] = Create(3, 3, 3, 3, true),
                    [3] = Create(3, 4, 4, 3, false),
                    [4] = Create(4, 4, 4, 4, false, true)
                },

                // LEVEL 2
                [2] = new()
                {
                    [1] = Create(3, 3, 3, 3, true),
                    [2] = Create(3, 4, 4, 3, true),
                    [3] = Create(4, 5, 4, 4, false),
                    [4] = Create(4, 5, 5, 4, false, true)
                },

                // LEVEL 3
                [3] = new()
                {
                    [1] = Create(3, 4, 4, 3, true),
                    [2] = Create(4, 5, 4, 4, true),
                    [3] = Create(4, 6, 5, 5, false),
                    [4] = Create(5, 7, 5, 5, false, true)
                },

                // LEVEL 4
                [4] = new()
                {
                    [1] = Create(4, 5, 4, 4, true),
                    [2] = Create(4, 6, 5, 5, true),
                    [3] = Create(5, 7, 5, 5, false),
                    [4] = Create(5, 8, 6, 6, false, true)
                }
            };
    }
}