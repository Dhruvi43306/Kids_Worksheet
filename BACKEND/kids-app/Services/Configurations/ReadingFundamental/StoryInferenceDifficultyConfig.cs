
namespace kids_app.Services.Configurations.Reading
{
    public static class StoryInferenceDifficultyConfig
    {
        // Key: LevelId, then DifficultyId.
        // DifficultyId: 1 = Easy, 2 = Medium, 3 = Hard, 4 = Challenge.
        public static readonly Dictionary<int, Dictionary<int, int>> OptionCounts = new()
        {
            [1] = new()
            {
                [1] = 3,
                [2] = 3,
                [3] = 3,
                [4] = 4
            },
            [2] = new()
            {
                [1] = 3,
                [2] = 3,
                [3] = 4,
                [4] = 4
            },
            [3] = new()
            {
                [1] = 3,
                [2] = 4,
                [3] = 4,
                [4] = 4
            },
            [4] = new()
            {
                [1] = 4,
                [2] = 4,
                [3] = 4,
                [4] = 4
            }
        };

        public static int GetOptionCount(int levelId, int difficultyId)
        {
            if (OptionCounts.TryGetValue(levelId, out var difficulties) &&
                difficulties.TryGetValue(difficultyId, out var count))
            {
                return count;
            }

            throw new ArgumentException(
                $"Invalid reading level or difficulty. LevelId: {levelId}, DifficultyId: {difficultyId}"
            );
        }
    }
}
