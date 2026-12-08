
namespace kids_app.Services.Configurations.Reading
{
    public static class SyllableDifficultyConfig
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
    }
}
