using System;
using System.Collections.Generic;

namespace kids_app.Services
{
    public class PreWritingSettings
    {
        public int PathCount { get; set; }
        public int Complexity { get; set; }
        public int Spacing { get; set; }
        public int PointCount { get; set; }
        public int PatternRepeatCount { get; set; }
        public bool ShowGuide { get; set; }
        public bool IsMixed { get; set; }
    }

    public static class PreWritingDifficultyConfig
    {
        private static PreWritingSettings Create(
            int pathCount,
            int complexity,
            int spacing,
            int pointCount,
            int patternRepeatCount,
            bool showGuide,
            bool isMixed = false)
        {
            return new PreWritingSettings
            {
                PathCount = pathCount,
                Complexity = complexity,
                Spacing = spacing,
                PointCount = pointCount,
                PatternRepeatCount = patternRepeatCount,
                ShowGuide = showGuide,
                IsMixed = isMixed
            };
        }

        private static readonly Dictionary<string,
            Dictionary<int, Dictionary<int, PreWritingSettings>>> Config = new()
            {
                ["TRACE_STRAIGHT_LINES"] = new()
                {
                    [1] = new()
                    {
                        [1] = Create(4, 1, 30, 2, 1, true),
                        [2] = Create(5, 1, 25, 2, 1, true),
                        [3] = Create(5, 2, 20, 2, 1, false),
                        [4] = Create(6, 2, 20, 2, 1, false, true)
                    },
                    [2] = new()
                    {
                        [1] = Create(5, 1, 30, 2, 1, true),
                        [2] = Create(6, 2, 25, 2, 1, true),
                        [3] = Create(6, 3, 20, 2, 1, false),
                        [4] = Create(7, 3, 20, 2, 1, false, true)
                    },
                    [3] = new()
                    {
                        [1] = Create(6, 2, 25, 2, 1, true),
                        [2] = Create(7, 3, 20, 2, 1, true),
                        [3] = Create(7, 4, 18, 2, 1, false),
                        [4] = Create(8, 4, 18, 2, 1, false, true)
                    },
                    [4] = new()
                    {
                        [1] = Create(6, 2, 25, 2, 1, true),
                        [2] = Create(7, 3, 20, 2, 1, true),
                        [3] = Create(8, 4, 18, 2, 1, false),
                        [4] = Create(8, 5, 15, 2, 1, false, true)
                    }
                },

                ["TRACE_CURVED_LINES"] = new()
                {
                    [1] = new()
                    {
                        [1] = Create(4, 1, 30, 4, 1, true),
                        [2] = Create(5, 1, 25, 5, 1, true),
                        [3] = Create(5, 2, 20, 6, 1, false),
                        [4] = Create(6, 2, 20, 6, 1, false, true)
                    },
                    [2] = new()
                    {
                        [1] = Create(5, 1, 30, 5, 1, true),
                        [2] = Create(6, 2, 25, 6, 1, true),
                        [3] = Create(6, 3, 20, 7, 1, false),
                        [4] = Create(7, 3, 20, 7, 1, false, true)
                    },
                    [3] = new()
                    {
                        [1] = Create(6, 2, 25, 6, 1, true),
                        [2] = Create(7, 3, 20, 7, 1, true),
                        [3] = Create(7, 4, 18, 8, 1, false),
                        [4] = Create(8, 4, 18, 8, 1, false, true)
                    },
                    [4] = new()
                    {
                        [1] = Create(6, 2, 25, 7, 1, true),
                        [2] = Create(7, 3, 20, 8, 1, true),
                        [3] = Create(8, 4, 18, 9, 1, false),
                        [4] = Create(8, 5, 15, 10, 1, false, true)
                    }
                },

                ["TRACE_ZIGZAG_LINES"] = new()
                {
                    [1] = new()
                    {
                        [1] = Create(4, 1, 30, 3, 1, true),
                        [2] = Create(5, 1, 25, 4, 1, true),
                        [3] = Create(5, 2, 20, 5, 1, false),
                        [4] = Create(6, 2, 20, 5, 1, false, true)
                    },
                    [2] = new()
                    {
                        [1] = Create(5, 1, 30, 4, 1, true),
                        [2] = Create(6, 2, 25, 5, 1, true),
                        [3] = Create(6, 3, 20, 6, 1, false),
                        [4] = Create(7, 3, 20, 6, 1, false, true)
                    },
                    [3] = new()
                    {
                        [1] = Create(6, 2, 25, 5, 1, true),
                        [2] = Create(7, 3, 20, 6, 1, true),
                        [3] = Create(7, 4, 18, 7, 1, false),
                        [4] = Create(8, 4, 18, 7, 1, false, true)
                    },
                    [4] = new()
                    {
                        [1] = Create(6, 2, 25, 6, 1, true),
                        [2] = Create(7, 3, 20, 7, 1, true),
                        [3] = Create(8, 4, 18, 8, 1, false),
                        [4] = Create(8, 5, 15, 9, 1, false, true)
                    }
                },

                ["COMPLETE_DROWING_PATTERN"] = new()
                {
                    [1] = new()
                    {
                        [1] = Create(3, 1, 35, 3, 2, true),
                        [2] = Create(4, 1, 30, 4, 2, true),
                        [3] = Create(4, 2, 25, 5, 3, false),
                        [4] = Create(5, 2, 25, 5, 3, false, true)
                    },
                    [2] = new()
                    {
                        [1] = Create(4, 1, 30, 4, 2, true),
                        [2] = Create(5, 2, 25, 5, 3, true),
                        [3] = Create(5, 3, 20, 6, 3, false),
                        [4] = Create(6, 3, 20, 6, 4, false, true)
                    },
                    [3] = new()
                    {
                        [1] = Create(5, 2, 25, 5, 3, true),
                        [2] = Create(6, 3, 20, 6, 3, true),
                        [3] = Create(6, 4, 18, 7, 4, false),
                        [4] = Create(7, 4, 18, 7, 4, false, true)
                    },
                    [4] = new()
                    {
                        [1] = Create(5, 2, 25, 6, 3, true),
                        [2] = Create(6, 3, 20, 7, 4, true),
                        [3] = Create(7, 4, 18, 8, 5, false),
                        [4] = Create(7, 5, 15, 9, 5, false, true)
                    }
                }
            };

        public static PreWritingSettings GetSettings(
            string code,
            int levelId,
            int difficultyId)
        {
            code = (code ?? string.Empty).Trim().ToUpperInvariant();

            if (levelId < 1 || levelId > 4)
                throw new ArgumentException("Invalid pre-writing level.");

            if (difficultyId < 1 || difficultyId > 4)
                throw new ArgumentException("Invalid pre-writing difficulty.");

            if (!Config.TryGetValue(code, out var levelConfig))
                throw new ArgumentException($"Unsupported question type: {code}");

            if (!levelConfig.TryGetValue(levelId, out var difficultyConfig))
                throw new ArgumentException("Level configuration not found.");

            if (!difficultyConfig.TryGetValue(difficultyId, out var settings))
                throw new ArgumentException("Difficulty configuration not found.");

            return settings;
        }
    }
}