
namespace kids_app.Services.Configurations.Reading
{
    public static class WordBuildingDifficultyConfig
    {
        private static readonly int[,] OptionCounts =
        {
            { 3, 3, 3, 4 },
            { 3, 3, 4, 4 },
            { 3, 4, 4, 4 },
            { 4, 4, 4, 4 }
        };

        public static int GetOptionCount(int levelId, int difficultyId)
        {
            if (levelId < 1 || levelId > 4)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(levelId),
                    "Level ID must be between 1 and 4.");
            }

            if (difficultyId < 1 || difficultyId > 4)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(difficultyId),
                    "Difficulty ID must be between 1 and 4.");
            }

            return OptionCounts[levelId - 1, difficultyId - 1];
        }
    }
}
