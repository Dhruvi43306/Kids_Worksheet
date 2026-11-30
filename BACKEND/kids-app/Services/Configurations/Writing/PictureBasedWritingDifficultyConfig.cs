using System.Collections.Generic;

namespace kids_app.Services
{
    public class PictureBasedWritingSettings
    {
        public int ExerciseCount { get; set; }
        public int WritingLines { get; set; }
        public int DetailCount { get; set; }
        public bool ShowGuide { get; set; }
        public bool IsMixed { get; set; }
    }

    public static class PictureBasedWritingDifficultyConfig
    {
        private static PictureBasedWritingSettings Create(
            int exerciseCount,
            int writingLines,
            int detailCount,
            bool showGuide,
            bool isMixed = false)
        {
            return new PictureBasedWritingSettings
            {
                ExerciseCount = exerciseCount,
                WritingLines = writingLines,
                DetailCount = detailCount,
                ShowGuide = showGuide,
                IsMixed = isMixed
            };
        }

        public static readonly Dictionary<int, Dictionary<int, PictureBasedWritingSettings>>
            DifficultySettings = new()
            {
                // LEVEL 1
                [1] = new()
                {
                    [1] = Create(3, 2, 2, true),
                    [2] = Create(4, 3, 3, true),
                    [3] = Create(4, 4, 3, false),
                    [4] = Create(5, 4, 4, false, true)
                },

                // LEVEL 2
                [2] = new()
                {
                    [1] = Create(4, 3, 2, true),
                    [2] = Create(4, 4, 3, true),
                    [3] = Create(5, 5, 4, false),
                    [4] = Create(5, 5, 4, false, true)
                },

                // LEVEL 3
                [3] = new()
                {
                    [1] = Create(4, 4, 3, true),
                    [2] = Create(5, 5, 4, true),
                    [3] = Create(5, 6, 5, false),
                    [4] = Create(6, 6, 5, false, true)
                },

                // LEVEL 4
                [4] = new()
                {
                    [1] = Create(5, 5, 3, true),
                    [2] = Create(5, 6, 4, true),
                    [3] = Create(6, 7, 5, false),
                    [4] = Create(6, 8, 5, false, true)
                }
            };
    }
}