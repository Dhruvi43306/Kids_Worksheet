
namespace kids_app.Services.Configurations.Reading
{
    public static class WordDecodingDifficultyConfig
    {
        public static int GetWordLength(int levelId, int difficultyId)
        {
            return (levelId, difficultyId) switch
            {
                (1, 1) => 2,
                (1, 2) => 3,
                (1, 3) => 3,
                (1, 4) => 4,

                (2, 1) => 3,
                (2, 2) => 4,
                (2, 3) => 4,
                (2, 4) => 5,

                (3, 1) => 4,
                (3, 2) => 5,
                (3, 3) => 5,
                (3, 4) => 6,

                (4, 1) => 5,
                (4, 2) => 6,
                (4, 3) => 6,
                (4, 4) => 7,

                _ => 3
            };
        }

        public static int GetOptionCount(int levelId, int difficultyId)
        {
            return (levelId, difficultyId) switch
            {
                (1, _) => 2,
                (2, _) => 3,
                (3, _) => 4,
                (4, _) => 5,
                _ => 3
            };
        }
    }
}
