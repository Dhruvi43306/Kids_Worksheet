
using kids_app.Services.Configurations.Addition;

namespace kids_app.Services.Configurations.Reading
{
    public static class ReadingDifficultyConfig
    {
        public static readonly Dictionary<int, DifficultyRange[]>
            ReadingFundamentalsAlphabetByLevel = new()
        {
            {
                1,
                new[]
                {
                    new DifficultyRange('A', 'M'), // Easy
                    new DifficultyRange('A', 'N'), // Medium
                    new DifficultyRange('A', 'O')  // Hard
                }
            },
            {
                2,
                new[]
                {
                    new DifficultyRange('A', 'P'), // Easy
                    new DifficultyRange('A', 'Q'), // Medium
                    new DifficultyRange('A', 'R')  // Hard
                }
            },
            {
                3,
                new[]
                {
                    new DifficultyRange('A', 'S'), // Easy
                    new DifficultyRange('A', 'T'), // Medium
                    new DifficultyRange('A', 'U')  // Hard
                }
            },
            {
                4,
                new[]
                {
                    new DifficultyRange('A', 'V'), // Easy
                    new DifficultyRange('A', 'W'), // Medium
                    new DifficultyRange('A', 'Z')  // Hard
                }
            }
        };

        //Both properties reference the same dictionary.
        public static readonly Dictionary<int, DifficultyRange[]>
            IdentifyUpperLowerCaseByLevel = ReadingFundamentalsAlphabetByLevel;
    }
}
