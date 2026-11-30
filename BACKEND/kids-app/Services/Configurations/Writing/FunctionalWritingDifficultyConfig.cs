namespace kids_app.Services
{
    public class FunctionalWritingSettings
    {
        public int ExerciseCount { get; set; }
        public int WritingLines { get; set; }
        public int PromptCount { get; set; }
        public bool ShowGuide { get; set; }
        public bool IsMixed { get; set; }
    }

    public static class FunctionalWritingDifficultyConfig
    {
        private static FunctionalWritingSettings Create(
            int exerciseCount,
            int writingLines,
            int promptCount,
            bool showGuide,
            bool isMixed = false)
        {
            return new FunctionalWritingSettings
            {
                ExerciseCount = exerciseCount,
                WritingLines = writingLines,
                PromptCount = promptCount,
                ShowGuide = showGuide,
                IsMixed = isMixed
            };
        }

        public static readonly Dictionary<int, Dictionary<int, FunctionalWritingSettings>>
            DifficultySettings = new()
            {
                [1] = new()
                {
                    [1] = Create(3, 3, 2, true),
                    [2] = Create(4, 4, 3, true),
                    [3] = Create(4, 5, 3, false),
                    [4] = Create(5, 5, 4, false, true)
                },

                [2] = new()
                {
                    [1] = Create(4, 4, 2, true),
                    [2] = Create(4, 5, 3, true),
                    [3] = Create(5, 6, 4, false),
                    [4] = Create(5, 6, 4, false, true)
                },

                [3] = new()
                {
                    [1] = Create(4, 5, 3, true),
                    [2] = Create(5, 6, 4, true),
                    [3] = Create(5, 7, 5, false),
                    [4] = Create(6, 7, 5, false, true)
                },

                [4] = new()
                {
                    [1] = Create(5, 6, 3, true),
                    [2] = Create(5, 7, 4, true),
                    [3] = Create(6, 8, 5, false),
                    [4] = Create(6, 8, 5, false, true)
                }
            };
    }
}