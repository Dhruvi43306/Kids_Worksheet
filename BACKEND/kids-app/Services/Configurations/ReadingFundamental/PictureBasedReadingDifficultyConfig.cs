
namespace kids_app.Services.Configurations.Reading
{
    public sealed class PictureBasedReadingDifficultySettings
    {
        public int MinimumSceneObjects { get; init; }
        public int MaximumSceneObjects { get; init; }

        public int OptionCount { get; init; }

        public int HiddenDetailCount { get; init; }

        public int PredictionComplexity { get; init; }

        public string SceneComplexity { get; init; } = string.Empty;
    }

    public static class PictureBasedReadingDifficultyConfig
    {
        // ==========================================
        // OBSERVE AND ANSWER
        // ==========================================

        public static readonly Dictionary<int, PictureBasedReadingDifficultySettings[]>
            ObserveAndAnswerByLevel = new()
        {
            {
                1,
                new[]
                {
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 3,
                        MaximumSceneObjects = 5,
                        OptionCount = 3,
                        SceneComplexity = "simple"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 4,
                        MaximumSceneObjects = 6,
                        OptionCount = 3,
                        SceneComplexity = "simple"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 5,
                        MaximumSceneObjects = 7,
                        OptionCount = 4,
                        SceneComplexity = "moderate"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 6,
                        MaximumSceneObjects = 8,
                        OptionCount = 4,
                        SceneComplexity = "moderate"
                    }
                }
            },
            {
                2,
                new[]
                {
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 5,
                        MaximumSceneObjects = 7,
                        OptionCount = 3,
                        SceneComplexity = "simple"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 6,
                        MaximumSceneObjects = 8,
                        OptionCount = 4,
                        SceneComplexity = "moderate"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 7,
                        MaximumSceneObjects = 10,
                        OptionCount = 4,
                        SceneComplexity = "moderate"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 9,
                        MaximumSceneObjects = 11,
                        OptionCount = 5,
                        SceneComplexity = "detailed"
                    }
                }
            },
            {
                3,
                new[]
                {
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 6,
                        MaximumSceneObjects = 9,
                        OptionCount = 3,
                        SceneComplexity = "moderate"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 8,
                        MaximumSceneObjects = 11,
                        OptionCount = 4,
                        SceneComplexity = "detailed"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 10,
                        MaximumSceneObjects = 13,
                        OptionCount = 5,
                        SceneComplexity = "detailed"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 12,
                        MaximumSceneObjects = 15,
                        OptionCount = 5,
                        SceneComplexity = "complex"
                    }
                }
            },
            {
                4,
                new[]
                {
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 8,
                        MaximumSceneObjects = 11,
                        OptionCount = 4,
                        SceneComplexity = "detailed"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 10,
                        MaximumSceneObjects = 13,
                        OptionCount = 4,
                        SceneComplexity = "detailed"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 12,
                        MaximumSceneObjects = 16,
                        OptionCount = 5,
                        SceneComplexity = "complex"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 14,
                        MaximumSceneObjects = 18,
                        OptionCount = 5,
                        SceneComplexity = "complex"
                    }
                }
            }
        };

        // ==========================================
        // FIND HIDDEN DETAILS
        // ==========================================

        public static readonly Dictionary<int, PictureBasedReadingDifficultySettings[]>
            FindHiddenDetailsByLevel = new()
        {
            {
                1,
                new[]
                {
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 4,
                        MaximumSceneObjects = 6,
                        OptionCount = 3,
                        HiddenDetailCount = 1,
                        SceneComplexity = "simple"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 5,
                        MaximumSceneObjects = 7,
                        OptionCount = 3,
                        HiddenDetailCount = 1,
                        SceneComplexity = "simple"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 6,
                        MaximumSceneObjects = 8,
                        OptionCount = 4,
                        HiddenDetailCount = 2,
                        SceneComplexity = "moderate"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 7,
                        MaximumSceneObjects = 9,
                        OptionCount = 4,
                        HiddenDetailCount = 2,
                        SceneComplexity = "moderate"
                    }
                }
            },
            {
                2,
                new[]
                {
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 6,
                        MaximumSceneObjects = 8,
                        OptionCount = 3,
                        HiddenDetailCount = 1,
                        SceneComplexity = "moderate"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 7,
                        MaximumSceneObjects = 10,
                        OptionCount = 4,
                        HiddenDetailCount = 2,
                        SceneComplexity = "moderate"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 9,
                        MaximumSceneObjects = 12,
                        OptionCount = 4,
                        HiddenDetailCount = 3,
                        SceneComplexity = "detailed"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 11,
                        MaximumSceneObjects = 14,
                        OptionCount = 5,
                        HiddenDetailCount = 3,
                        SceneComplexity = "detailed"
                    }
                }
            },
            {
                3,
                new[]
                {
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 8,
                        MaximumSceneObjects = 11,
                        OptionCount = 3,
                        HiddenDetailCount = 2,
                        SceneComplexity = "moderate"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 10,
                        MaximumSceneObjects = 13,
                        OptionCount = 4,
                        HiddenDetailCount = 3,
                        SceneComplexity = "detailed"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 12,
                        MaximumSceneObjects = 16,
                        OptionCount = 5,
                        HiddenDetailCount = 3,
                        SceneComplexity = "complex"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 14,
                        MaximumSceneObjects = 18,
                        OptionCount = 5,
                        HiddenDetailCount = 4,
                        SceneComplexity = "complex"
                    }
                }
            },
            {
                4,
                new[]
                {
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 10,
                        MaximumSceneObjects = 13,
                        OptionCount = 4,
                        HiddenDetailCount = 3,
                        SceneComplexity = "detailed"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 12,
                        MaximumSceneObjects = 16,
                        OptionCount = 4,
                        HiddenDetailCount = 3,
                        SceneComplexity = "complex"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 14,
                        MaximumSceneObjects = 19,
                        OptionCount = 5,
                        HiddenDetailCount = 4,
                        SceneComplexity = "complex"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 16,
                        MaximumSceneObjects = 22,
                        OptionCount = 5,
                        HiddenDetailCount = 5,
                        SceneComplexity = "complex"
                    }
                }
            }
        };

        // ==========================================
        // PICTURE PREDICTION
        // ==========================================

        public static readonly Dictionary<int, PictureBasedReadingDifficultySettings[]>
            PicturePredictionByLevel = new()
        {
            {
                1,
                new[]
                {
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 3,
                        MaximumSceneObjects = 5,
                        OptionCount = 3,
                        PredictionComplexity = 1,
                        SceneComplexity = "simple"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 4,
                        MaximumSceneObjects = 6,
                        OptionCount = 3,
                        PredictionComplexity = 1,
                        SceneComplexity = "simple"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 5,
                        MaximumSceneObjects = 7,
                        OptionCount = 4,
                        PredictionComplexity = 2,
                        SceneComplexity = "moderate"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 6,
                        MaximumSceneObjects = 8,
                        OptionCount = 4,
                        PredictionComplexity = 2,
                        SceneComplexity = "moderate"
                    }
                }
            },
            {
                2,
                new[]
                {
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 5,
                        MaximumSceneObjects = 7,
                        OptionCount = 3,
                        PredictionComplexity = 1,
                        SceneComplexity = "simple"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 6,
                        MaximumSceneObjects = 9,
                        OptionCount = 4,
                        PredictionComplexity = 2,
                        SceneComplexity = "moderate"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 8,
                        MaximumSceneObjects = 11,
                        OptionCount = 4,
                        PredictionComplexity = 2,
                        SceneComplexity = "detailed"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 10,
                        MaximumSceneObjects = 13,
                        OptionCount = 5,
                        PredictionComplexity = 3,
                        SceneComplexity = "detailed"
                    }
                }
            },
            {
                3,
                new[]
                {
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 6,
                        MaximumSceneObjects = 9,
                        OptionCount = 3,
                        PredictionComplexity = 2,
                        SceneComplexity = "moderate"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 8,
                        MaximumSceneObjects = 12,
                        OptionCount = 4,
                        PredictionComplexity = 2,
                        SceneComplexity = "detailed"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 10,
                        MaximumSceneObjects = 15,
                        OptionCount = 5,
                        PredictionComplexity = 3,
                        SceneComplexity = "complex"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 13,
                        MaximumSceneObjects = 17,
                        OptionCount = 5,
                        PredictionComplexity = 4,
                        SceneComplexity = "complex"
                    }
                }
            },
            {
                4,
                new[]
                {
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 8,
                        MaximumSceneObjects = 11,
                        OptionCount = 4,
                        PredictionComplexity = 2,
                        SceneComplexity = "detailed"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 10,
                        MaximumSceneObjects = 14,
                        OptionCount = 4,
                        PredictionComplexity = 3,
                        SceneComplexity = "complex"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 13,
                        MaximumSceneObjects = 18,
                        OptionCount = 5,
                        PredictionComplexity = 4,
                        SceneComplexity = "complex"
                    },
                    new PictureBasedReadingDifficultySettings
                    {
                        MinimumSceneObjects = 16,
                        MaximumSceneObjects = 22,
                        OptionCount = 5,
                        PredictionComplexity = 4,
                        SceneComplexity = "complex"
                    }
                }
            }
        };
    }
}
