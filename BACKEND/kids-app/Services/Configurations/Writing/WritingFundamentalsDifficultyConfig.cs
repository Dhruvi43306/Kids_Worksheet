namespace kids_app.Services.Configurations.Writing
{
    public sealed record WritingLetterDifficultySettings(int TraceLetterCount,int MissingLetterCount,int AlphabetSequenceLength,int CopyLetterCount,bool ShowTracingGuide,bool ShowLetterHint);

    public static class WritingFundamentalsDifficultyConfig
    {
        public static readonly string[] LowercaseLetters =
            "abcdefghijklmnopqrstuvwxyz".Select(c => c.ToString()).ToArray();

        // Learning Level -> Difficulty -> Settings
        public static readonly Dictionary<int, Dictionary<int, WritingLetterDifficultySettings>>
            DifficultySettings = new()
            {
                [1] = new()
                {
                    [1] = new(1, 1, 3, 1, true, true),
                    [2] = new(1, 1, 4, 2, true, true),
                    [3] = new(2, 1, 5, 2, true, false),
                    [4] = new(2, 2, 5, 3, true, false)
                },

                [2] = new()
                {
                    [1] = new(1, 1, 4, 2, true, true),
                    [2] = new(2, 1, 5, 2, true, false),
                    [3] = new(2, 2, 6, 3, false, false),
                    [4] = new(3, 2, 6, 4, false, false)
                },

                [3] = new()
                {
                    [1] = new(2, 1, 5, 2, true, false),
                    [2] = new(2, 2, 6, 3, false, false),
                    [3] = new(3, 2, 7, 4, false, false),
                    [4] = new(3, 3, 8, 5, false, false)
                },

                [4] = new()
                {
                    [1] = new(2, 2, 6, 3, false, false),
                    [2] = new(3, 2, 7, 4, false, false),
                    [3] = new(3, 3, 8, 5, false, false),
                    [4] = new(4, 3, 10, 6, false, false)
                }
            };

        public sealed record AlphabetWritingDifficultySettings(int AlphabetOrderCount,int MissingLetterCount,int AlphabetSequenceLength,int UpperLowerPairCount,int IdentifyLetterCount,bool ShowAlphabetHint,bool ShowCaseHint);

        public static readonly Dictionary<int, Dictionary<int, AlphabetWritingDifficultySettings>>
            AlphabetWritingSettings = new()
            {
                [1] = new()
                {
                    [1] = new(3, 1, 3, 2, 1, true, true),
                    [2] = new(4, 1, 4, 3, 2, true, true),
                    [3] = new(5, 2, 5, 3, 2, true, false),
                    [4] = new(6, 2, 6, 4, 3, false, false)
                },
                [2] = new()
                {
                    [1] = new(4, 1, 4, 3, 2, true, true),
                    [2] = new(5, 2, 5, 3, 3, true, false),
                    [3] = new(6, 2, 6, 4, 3, false, false),
                    [4] = new(7, 3, 7, 5, 4, false, false)
                },
                [3] = new()
                {
                    [1] = new(5, 2, 5, 3, 3, true, false),
                    [2] = new(6, 2, 6, 4, 4, false, false),
                    [3] = new(7, 3, 7, 5, 4, false, false),
                    [4] = new(8, 3, 8, 6, 5, false, false)
                },
                [4] = new()
                {
                    [1] = new(6, 2, 6, 4, 4, false, false),
                    [2] = new(7, 3, 7, 5, 4, false, false),
                    [3] = new(8, 3, 8, 6, 5, false, false),
                    [4] = new(10, 4, 10, 7, 6, false, false)
                }
            };
    }
}