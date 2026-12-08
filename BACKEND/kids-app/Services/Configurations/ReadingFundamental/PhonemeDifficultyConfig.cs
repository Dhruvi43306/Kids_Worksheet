
namespace kids_app.Services.Configurations.Reading
{
    public static class PhonemeDifficultyConfig
    {
        public static int GetOptionCount(int levelId, int difficultyId)
        {
            return (levelId, difficultyId) switch
            {
                (1, 1) => 2,
                (1, 2) => 2,
                (1, 3) => 3,
                (1, 4) => 3,

                (2, 1) => 3,
                (2, 2) => 3,
                (2, 3) => 4,
                (2, 4) => 4,

                (3, 1) => 3,
                (3, 2) => 4,
                (3, 3) => 4,
                (3, 4) => 5,

                (4, 1) => 4,
                (4, 2) => 4,
                (4, 3) => 5,
                (4, 4) => 5,

                _ => 3
            };
        }

        public static int GetPhonemeCount(int levelId, int difficultyId)
        {
            return (levelId, difficultyId) switch
            {
                (1, _) => 2,
                (2, _) => difficultyId <= 2 ? 2 : 3,
                (3, _) => difficultyId <= 2 ? 3 : 4,
                (4, _) => difficultyId <= 2 ? 4 : 5,
                _ => 2
            };
        }
    }
}
