using System.Collections.Generic;

namespace kids_app.Services.Configurations.Writing
{
    public class GuidedSentenceWritingSettings
    {
        public int ExerciseCount { get; set; }
        public int PictureClueCount { get; set; }
        public int GivenWordCount { get; set; }
        public bool ShowGuide { get; set; }
        public bool IsMixed { get; set; }
    }

    public static class GuidedSentenceWritingDifficultyConfig
    {
        private static GuidedSentenceWritingSettings Create(
            int exerciseCount,
            int pictureClueCount,
            int givenWordCount,
            bool showGuide,
            bool isMixed = false)
        {
            return new GuidedSentenceWritingSettings
            {
                ExerciseCount = exerciseCount,
                PictureClueCount = pictureClueCount,
                GivenWordCount = givenWordCount,
                ShowGuide = showGuide,
                IsMixed = isMixed
            };
        }

        public static readonly Dictionary<int, Dictionary<int, GuidedSentenceWritingSettings>>
            DifficultySettings = new()
            {
                // LEVEL 1
                [1] = new()
                {
                    [1] = Create(4, 1, 1, true),
                    [2] = Create(5, 2, 1, true),
                    [3] = Create(5, 2, 2, false),
                    [4] = Create(6, 2, 2, false, true)
                },

                // LEVEL 2
                [2] = new()
                {
                    [1] = Create(5, 2, 1, true),
                    [2] = Create(6, 2, 2, true),
                    [3] = Create(6, 3, 2, false),
                    [4] = Create(7, 3, 3, false, true)
                },

                // LEVEL 3
                [3] = new()
                {
                    [1] = Create(6, 2, 2, true),
                    [2] = Create(7, 3, 2, true),
                    [3] = Create(7, 3, 3, false),
                    [4] = Create(8, 4, 3, false, true)
                },

                // LEVEL 4
                [4] = new()
                {
                    [1] = Create(6, 3, 2, true),
                    [2] = Create(7, 3, 3, true),
                    [3] = Create(8, 4, 3, false),
                    [4] = Create(8, 4, 4, false, true)
                }
            };
    }
}