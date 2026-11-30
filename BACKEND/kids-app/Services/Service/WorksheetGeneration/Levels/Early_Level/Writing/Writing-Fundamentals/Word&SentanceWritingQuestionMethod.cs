using kids_app.Models;
using kids_app.Services.Configurations.Writing;

namespace kids_app.Services
{
    public partial class EarlyLevelWorksheetGenerationService
    {
        private GeneratedQuestion GenerateWordBuildingQuestion(int questionNumber,int questionTypeId,string questionTypeCode,int levelId,int difficultyId,HashSet<string> usedGameCombinations)
        {
            if (usedGameCombinations == null)
                throw new ArgumentNullException(nameof(usedGameCombinations));

            questionTypeCode = (questionTypeCode ?? string.Empty)
                .Trim()
                .ToUpperInvariant();

            int actualDifficulty = ResolveDifficulty(difficultyId);

            if (!WordBuildingDifficultyConfig.DifficultySettings.TryGetValue(
                    levelId, out var levelSettings) ||
                !levelSettings.TryGetValue(actualDifficulty, out var settings))
            {
                throw new InvalidOperationException(
                    $"Word building settings not found for Level {levelId}, Difficulty {actualDifficulty}.");
            }

            var wordPools = new Dictionary<int, List<(string Word, string Icon)>>
            {
                [1] = new()
        {
            ("CAT", "🐱"), ("DOG", "🐶"), ("SUN", "☀️"),
            ("HAT", "👒"), ("PEN", "🖊️"), ("CUP", "🥤"),
            ("BAG", "🎒"), ("MAP", "🗺️"), ("BED", "🛏️"),
            ("PIG", "🐷"), ("BOX", "📦"), ("FOX", "🦊"),
            ("JAM", "🍓"), ("HEN", "🐔"), ("BUS", "🚌"),
            ("CAR", "🚗"), ("BAT", "🦇"), ("POT", "🪴"),
            ("FAN", "🪭"), ("BEE", "🐝"), ("RED", "🔴"),
            ("COW", "🐄"), ("ANT", "🐜"), ("EGG", "🥚"),
            ("BUN", "🍞")
        },
                [2] = new()
        {
            ("APPLE", "🍎"), ("GRAPE", "🍇"), ("PLANT", "🪴"),
            ("HOUSE", "🏠"), ("SMILE", "😊"), ("WATER", "💧"),
            ("GREEN", "🟢"), ("HAPPY", "😄"), ("TRAIN", "🚂"),
            ("CHAIR", "🪑"), ("BREAD", "🍞"), ("CLOUD", "☁️"),
            ("LIGHT", "💡"), ("FLOWER", "🌸"), ("BRUSH", "🖌️"),
            ("TABLE", "🪵"), ("RIVER", "🏞️"), ("CLOCK", "🕒"),
            ("SCHOOL", "🏫"), ("ORANGE", "🍊"), ("WINDOW", "🪟"),
            ("FRIEND", "🧑‍🤝‍🧑"), ("RABBIT", "🐰"),
            ("CRAYON", "🖍️"), ("BANANA", "🍌")
        },
                [3] = new()
        {
            ("GARDEN", "🌻"), ("ANIMAL", "🐾"), ("PLANET", "🪐"),
            ("BASKET", "🧺"), ("MARKET", "🏪"), ("MORNING", "🌅"),
            ("PICTURE", "🖼️"), ("TEACHER", "👩‍🏫"), ("RAINBOW", "🌈"),
            ("POCKET", "👖"), ("KITCHEN", "🍳"), ("LIBRARY", "📚"),
            ("BLANKET", "🛌"), ("DOLPHIN", "🐬"), ("JOURNEY", "🛣️"),
            ("FOREST", "🌳"), ("CHICKEN", "🐔"), ("VILLAGE", "🏘️"),
            ("STATION", "🚉"), ("SUNSHINE", "🌞"), ("COUNTRY", "🌍"),
            ("DIAMOND", "💎"), ("BIRTHDAY", "🎂"),
            ("BUTTERFLY", "🦋"), ("CHOCOLATE", "🍫")
        },
                [4] = new()
        {
            ("BEAUTIFUL", "🌺"), ("ADVENTURE", "🏕️"),
            ("IMPORTANT", "⭐"), ("WONDERFUL", "🌈"),
            ("FAVORITE", "❤️"), ("CAREFULLY", "🔍"),
            ("REMEMBER", "🧠"), ("DISCOVER", "🔭"),
            ("ELEPHANT", "🐘"), ("BUILDING", "🏢"),
            ("TOMORROW", "🌅"), ("FRIENDLY", "🤝"),
            ("CREATIVE", "🎨"), ("SENTENCE", "📝"),
            ("MOVEMENT", "🏃"), ("KNOWLEDGE", "📚"),
            ("TREASURE", "💰"), ("COMPLETE", "✅"),
            ("SURPRISE", "🎁"), ("TOGETHER", "👨‍👩‍👧"),
            ("PRACTICE", "✏️"), ("EXERCISE", "🏋️"),
            ("IMAGINE", "💭"), ("CELEBRATE", "🎉"),
            ("CHARACTER", "🎭")
        }
            };

            if (!wordPools.TryGetValue(levelId, out var words))
            {
                throw new InvalidOperationException(
                    $"Word pool not found for Level {levelId}.");
            }

            var availableWords = words
                .OrderBy(_ => Random.Shared.Next())
                .ToList();

            string questionText;
            object data;
            string correctAnswer;

            switch (questionTypeCode)
            {
                case "WRITE_THE_NAME_OF_THE_PIC":
                    {
                        var selected = availableWords
                            .Take(settings.WordCount)
                            .ToList();

                        var items = selected.Select(x => new
                        {
                            picture = x.Icon,
                            word = x.Word,
                            writingLines = 2,
                            showGuide = settings.ShowGuide
                        }).ToList();

                        questionText = "Look at each picture and write its name.";
                        data = new
                        {
                            renderKey = "WriteTheNameOfThePic",
                            items,
                            showGuide = settings.ShowGuide
                        };

                        correctAnswer = string.Join(", ", selected.Select(x => x.Word));
                        break;
                    }

                case "COMPLETE_MISSING_LETTER_WORDS":
                    {
                        var selected = availableWords
                            .Take(settings.WordCount)
                            .ToList();

                        var items = selected.Select(x =>
                        {
                            string word = x.Word;
                            int missingCount = Math.Min(
                                settings.MissingLetterCount,
                                Math.Max(1, word.Length - 1));

                            var positions = Enumerable.Range(0, word.Length)
                                .OrderBy(_ => Random.Shared.Next())
                                .Take(missingCount)
                                .OrderBy(p => p)
                                .ToList();

                            char[] display = word.ToCharArray();

                            foreach (int position in positions)
                                display[position] = '_';

                            return new
                            {
                                picture = x.Icon,
                                word = word,
                                incompleteWord = new string(display),
                                missingPositions = positions,
                                missingLetters = positions.Select(p => word[p].ToString()).ToList(),
                                writingLines = 1
                            };
                        }).ToList();

                        questionText = "Complete each word by filling in the missing letters.";
                        data = new
                        {
                            renderKey = "CompleteMissingLettersInWords",
                            items,
                            showGuide = settings.ShowGuide
                        };

                        correctAnswer = string.Join(", ", selected.Select(x => x.Word));
                        break;
                    }

                case "REARRANGE_LETTERS_TO_MAKE_WORDS":
                    {
                        var selected = availableWords
                            .Take(settings.WordCount)
                            .ToList();

                        var items = selected.Select(x =>
                        {
                            string word = x.Word;
                            string shuffled = word;

                            int attempts = 0;

                            do
                            {
                                shuffled = new string(word
                                    .OrderBy(_ => Random.Shared.Next())
                                    .ToArray());

                                attempts++;
                            }
                            while (shuffled == word &&
                                   word.Length > 1 &&
                                   attempts < 20);

                            return new
                            {
                                picture = x.Icon,
                                word = word,
                                scrambledLetters = shuffled.ToCharArray()
                                    .Select(c => c.ToString())
                                    .ToList(),
                                writingLines = 2
                            };
                        }).ToList();

                        questionText = "Rearrange the letters to make the correct word.";
                        data = new
                        {
                            renderKey = "RearrangeLettersToMakeWords",
                            items,
                            showGuide = settings.ShowGuide
                        };

                        correctAnswer = string.Join(", ", selected.Select(x => x.Word));
                        break;
                    }

                case "WRITE_WORDS_USING_GIVEN_LETTERS":
                    {
                        var selected = availableWords
                            .Take(settings.WordCount)
                            .ToList();

                        var items = selected.Select(x =>
                        {
                            string word = x.Word;

                            int givenCount = Math.Min(
                                settings.GivenLetterCount,
                                Math.Max(1, word.Length - 1));

                            var givenPositions = Enumerable.Range(0, word.Length)
                                .OrderBy(_ => Random.Shared.Next())
                                .Take(givenCount)
                                .OrderBy(p => p)
                                .ToList();

                            var givenLetters = givenPositions
                                .Select(p => new
                                {
                                    position = p,
                                    letter = word[p].ToString()
                                })
                                .ToList();

                            return new
                            {
                                picture = x.Icon,
                                word = word,
                                letterCount = word.Length,
                                givenLetters,
                                writingLines = 2
                            };
                        }).ToList();

                        questionText = "Use the given letters and write the complete word.";
                        data = new
                        {
                            renderKey = "WriteWordsUsingGivenLetters",
                            items,
                            showGuide = settings.ShowGuide
                        };

                        correctAnswer = string.Join(", ", selected.Select(x => x.Word));
                        break;
                    }

                default:
                    throw new InvalidOperationException(
                        $"Unsupported word building question type: {questionTypeCode}");
            }

            string combination = questionTypeCode + "|" + levelId + "|" +
                actualDifficulty + "|" + correctAnswer;

            if (!usedGameCombinations.Add(combination))
            {
                throw new InvalidOperationException(
                    "This word building combination has already been used.");
            }

            return CreateQuestion(
                questionNumber,
                questionTypeId,
                questionText,
                data,
                correctAnswer);
        }

        private GeneratedQuestion GenerateSentenceWritingQuestion(int questionNumber,int questionTypeId,string questionTypeCode,int levelId,int difficultyId,HashSet<string> usedGameCombinations)
        {
            if (usedGameCombinations == null)
                throw new ArgumentNullException(nameof(usedGameCombinations));

            questionTypeCode = (questionTypeCode ?? string.Empty)
                .Trim()
                .ToUpperInvariant();

            int actualDifficulty = ResolveDifficulty(difficultyId);

            if (!SentenceWritingDifficultyConfig.DifficultySettings.TryGetValue(
                    levelId, out var levelSettings) ||
                !levelSettings.TryGetValue(actualDifficulty, out var settings))
            {
                throw new InvalidOperationException(
                    $"Sentence writing settings not found for Level {levelId}, Difficulty {actualDifficulty}.");
            }

            var sentencePools = new Dictionary<int, List<string>>
            {
                [1] = new()
        {
            "The cat is big.",
            "I like my dog.",
            "The sun is hot.",
            "I see a red ball.",
            "The bird can fly.",
            "My bag is blue.",
            "The boy is happy.",
            "I eat an apple.",
            "She has a doll.",
            "The cow gives milk.",
            "We play outside.",
            "The fish can swim.",
            "I have a book.",
            "The cup is full.",
            "He runs fast.",
            "The duck is yellow.",
            "I see a tree.",
            "My hat is red.",
            "The baby is small.",
            "We like flowers.",
            "The car is fast.",
            "I can jump high.",
            "The moon is bright.",
            "She has a pen.",
            "The dog is brown."
        },

                [2] = new()
        {
            "The children play in the garden.",
            "My mother cooks tasty food.",
            "The rabbit eats a carrot.",
            "We go to school every day.",
            "The birds sit on trees.",
            "I drink water after running.",
            "The little boy rides a bicycle.",
            "She reads a story book.",
            "The flowers grow in sunlight.",
            "My friend likes drawing pictures.",
            "The farmer grows vegetables.",
            "A butterfly flies over flowers.",
            "The train moves very quickly.",
            "We visit our grandparents.",
            "The puppy sleeps on the mat.",
            "I clean my room daily.",
            "The teacher writes on the board.",
            "The rain falls from clouds.",
            "He eats breakfast in the morning.",
            "We play games together.",
            "The elephant has a long trunk.",
            "My sister sings a song.",
            "The stars shine at night.",
            "The shop sells fresh fruits.",
            "I help my father."
        },

                [3] = new()
        {
            "The children carefully planted seeds in the garden.",
            "My little brother enjoys reading adventure stories.",
            "The colourful butterfly landed on a flower.",
            "We visited the museum during our school trip.",
            "The farmer collected vegetables from the field.",
            "A friendly teacher explained the difficult lesson.",
            "The birds built their nests in the trees.",
            "My grandmother prepared delicious food for everyone.",
            "The students completed their homework before dinner.",
            "The puppy happily played with its favourite toy.",
            "The rainbow appeared after the heavy rain.",
            "Our family travelled to the beautiful mountains.",
            "The gardener watered all the plants carefully.",
            "The children discovered a hidden treasure box.",
            "My friend shared his lunch with me.",
            "The little girl painted a wonderful picture.",
            "The library contains many interesting books.",
            "We watched the animals at the wildlife park.",
            "The strong wind moved the leaves around.",
            "The boy practised spelling words every afternoon.",
            "The fishermen sailed across the quiet lake.",
            "She decorated the room with colourful balloons.",
            "The scientist studied different kinds of plants.",
            "The villagers celebrated the harvest festival.",
            "The students listened carefully to the instructions."
        },

                [4] = new()
        {
            "The curious children explored the ancient castle together.",
            "My brother carefully organized his science project.",
            "The volunteers helped clean the neighbourhood park.",
            "The adventurous travellers discovered a hidden waterfall.",
            "Our teacher encouraged everyone to express their ideas.",
            "The little squirrel collected nuts for the winter.",
            "The astronauts carefully examined the distant planet.",
            "The talented musician performed beautifully on stage.",
            "The students discussed their discoveries after the experiment.",
            "The friendly neighbours welcomed the new family warmly.",
            "The colourful decorations transformed the classroom completely.",
            "The photographer captured amazing pictures of wildlife.",
            "The explorers crossed the forest before sunset.",
            "The children learned important lessons about teamwork.",
            "My favourite author writes exciting adventure stories.",
            "The responsible students recycled plastic bottles at school.",
            "The villagers worked together to repair the bridge.",
            "The clever detective solved the mysterious puzzle.",
            "The gardener planted beautiful flowers along the pathway.",
            "The family prepared a special meal for their guests.",
            "The energetic children participated in the sports competition.",
            "The scientists discovered an interesting new species.",
            "The travellers remembered their wonderful journey.",
            "The artist created a masterpiece using different colours.",
            "The community organized a celebration for everyone."
        }
            };

            if (!sentencePools.TryGetValue(levelId, out var pool))
                throw new InvalidOperationException($"Sentence pool not found for Level {levelId}.");

            string questionText;
            object data;
            string correctAnswer;

            List<string> selectedSentences = new();

            // Select unique worksheet sentence combinations.
            for (int attempt = 0; attempt < 50; attempt++)
            {
                selectedSentences = pool
                    .OrderBy(_ => Random.Shared.Next())
                    .Take(Math.Min(settings.SentenceCount, pool.Count))
                    .ToList();

                string combination = questionTypeCode + "|" +
                    levelId + "|" + actualDifficulty + "|" +
                    string.Join("|", selectedSentences);

                if (usedGameCombinations.Add(combination))
                    break;

                selectedSentences.Clear();
            }

            if (selectedSentences.Count == 0)
            {
                throw new InvalidOperationException(
                    "Unable to generate a unique sentence writing worksheet. " +
                    "All available combinations may have been used.");
            }

            switch (questionTypeCode)
            {
                case "COMPLETE_MISSING_WORDS_IN_SENTENCES":
                    {
                        var items = selectedSentences.Select(sentence =>
                        {
                            var words = sentence.Split(
                                ' ',
                                StringSplitOptions.RemoveEmptyEntries);

                            int eligibleCount = Math.Max(1, words.Length - 2);

                            int blankCount = Math.Min(
                                settings.MissingWordCount,
                                eligibleCount);

                            var positions = Enumerable.Range(1, eligibleCount)
                                .OrderBy(_ => Random.Shared.Next())
                                .Take(blankCount)
                                .ToList();

                            var missingWords = new List<string>();

                            for (int i = 0; i < positions.Count; i++)
                            {
                                int position = positions[i];

                                missingWords.Add(words[position]);

                                words[position] = "_____";
                            }

                            return new
                            {
                                originalSentence = sentence,
                                incompleteSentence = string.Join(" ", words),
                                missingWords,
                                writingLines = 1
                            };
                        }).ToList();

                        questionText =
                            "Complete the sentences by filling in the missing words.";

                        data = new
                        {
                            renderKey = "CompleteMissingWordsInSentences",
                            items,
                            showGuide = settings.ShowGuide
                        };

                        correctAnswer = string.Join(
                            " | ",
                            selectedSentences);
                        break;
                    }

                case "WRITE_SENTENCES_USING_GIVEN_WORDS":
                    {
                        var items = selectedSentences.Select(sentence =>
                        {
                            var words = sentence
                                .TrimEnd('.', '!', '?')
                                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

                            int givenCount = Math.Min(
                                settings.GivenWordCount,
                                words.Length);

                            var givenWords = words
                                .OrderBy(_ => Random.Shared.Next())
                                .Take(givenCount)
                                .Select(w => w.Trim(',', '.', '!', '?'))
                                .Distinct(StringComparer.OrdinalIgnoreCase)
                                .ToList();

                            return new
                            {
                                givenWords,
                                referenceSentence = sentence,
                                writingLines = 3
                            };
                        }).ToList();

                        questionText =
                            "Write a meaningful sentence using the given words.";

                        data = new
                        {
                            renderKey = "WriteSentencesUsingGivenWords",
                            items,
                            showGuide = settings.ShowGuide
                        };

                        correctAnswer = string.Join(
                            " | ",
                            selectedSentences);
                        break;
                    }

                case "CORRECT_THE_JUMBLE_SENTENCES":
                    {
                        var items = selectedSentences.Select(sentence =>
                        {
                            string cleanSentence = sentence.TrimEnd('.', '!', '?');

                            var words = cleanSentence.Split(
                                ' ',
                                StringSplitOptions.RemoveEmptyEntries);

                            var shuffledWords = words
                                .OrderBy(_ => Random.Shared.Next())
                                .ToList();

                            // Avoid returning the original order.
                            int attempts = 0;

                            while (string.Join(" ", shuffledWords) ==
                                   string.Join(" ", words) &&
                                   words.Length > 1 &&
                                   attempts < 20)
                            {
                                shuffledWords = words
                                    .OrderBy(_ => Random.Shared.Next())
                                    .ToList();

                                attempts++;
                            }

                            return new
                            {
                                originalSentence = sentence,
                                jumbledWords = shuffledWords,
                                writingLines = 2
                            };
                        }).ToList();

                        questionText =
                            "Arrange the jumbled words to make correct sentences.";

                        data = new
                        {
                            renderKey = "CorrectTheJumbledSentences",
                            items,
                            showGuide = settings.ShowGuide
                        };

                        correctAnswer = string.Join(
                            " | ",
                            selectedSentences);
                        break;
                    }

                default:
                    throw new InvalidOperationException(
                        $"Unsupported sentence writing question type: {questionTypeCode}");
            }

            return CreateQuestion(
                questionNumber,
                questionTypeId,
                questionText,
                data,
                correctAnswer);
        }

        private GeneratedQuestion GenerateGuidedSentenceWritingQuestion(int questionNumber,int questionTypeId,string questionTypeCode,int levelId,int difficultyId,HashSet<string> usedGameCombinations)
        {
            if (usedGameCombinations == null)
                throw new ArgumentNullException(nameof(usedGameCombinations));

            questionTypeCode = (questionTypeCode ?? string.Empty)
                .Trim()
                .ToUpperInvariant();

            int actualDifficulty = ResolveDifficulty(difficultyId);

            if (!GuidedSentenceWritingDifficultyConfig.DifficultySettings.TryGetValue(
                    levelId, out var levelSettings) ||
                !levelSettings.TryGetValue(actualDifficulty, out var settings))
            {
                throw new InvalidOperationException(
                    $"Guided sentence writing settings not found for Level {levelId}, Difficulty {actualDifficulty}.");
            }

            var pools = new Dictionary<int, List<(string Picture, string Object, string[] Clues, string Starter, string Answer)>>
            {
                [1] = new()
        {
            ("🐶", "dog", new[] { "dog", "run" }, "The dog ______.", "The dog runs."),
            ("🐱", "cat", new[] { "cat", "sleep" }, "The cat ______.", "The cat sleeps."),
            ("🍎", "apple", new[] { "apple", "red" }, "The apple is ______.", "The apple is red."),
            ("☀️", "sun", new[] { "sun", "shine" }, "The sun ______.", "The sun shines."),
            ("⚽", "ball", new[] { "ball", "play" }, "I play with ______.", "I play with a ball."),
            ("🐟", "fish", new[] { "fish", "swim" }, "The fish ______.", "The fish swims."),
            ("🌳", "tree", new[] { "tree", "green" }, "The tree is ______.", "The tree is green."),
            ("🚌", "bus", new[] { "bus", "school" }, "The bus goes to ______.", "The bus goes to school."),
            ("🐄", "cow", new[] { "cow", "milk" }, "The cow gives ______.", "The cow gives milk."),
            ("🌸", "flower", new[] { "flower", "beautiful" }, "The flower is ______.", "The flower is beautiful."),
            ("🧢", "cap", new[] { "cap", "head" }, "I wear a cap on my ______.", "I wear a cap on my head."),
            ("🥛", "milk", new[] { "milk", "drink" }, "I drink ______.", "I drink milk."),
            ("🐦", "bird", new[] { "bird", "fly" }, "The bird can ______.", "The bird can fly."),
            ("🏠", "house", new[] { "house", "live" }, "I live in a ______.", "I live in a house."),
            ("🌧️", "rain", new[] { "rain", "fall" }, "The rain ______.", "The rain falls."),
            ("🪑", "chair", new[] { "chair", "sit" }, "I sit on a ______.", "I sit on a chair."),
            ("🍌", "banana", new[] { "banana", "yellow" }, "The banana is ______.", "The banana is yellow."),
            ("🐰", "rabbit", new[] { "rabbit", "jump" }, "The rabbit can ______.", "The rabbit can jump."),
            ("🦆", "duck", new[] { "duck", "water" }, "The duck swims in ______.", "The duck swims in water."),
            ("🕯️", "candle", new[] { "candle", "light" }, "The candle gives ______.", "The candle gives light."),
            ("🚗", "car", new[] { "car", "drive" }, "I drive a ______.", "I drive a car."),
            ("🥚", "egg", new[] { "egg", "eat" }, "I eat an ______.", "I eat an egg."),
            ("🪁", "kite", new[] { "kite", "fly" }, "The kite can ______.", "The kite can fly."),
            ("🐘", "elephant", new[] { "elephant", "big" }, "The elephant is ______.", "The elephant is big."),
            ("🍰", "cake", new[] { "cake", "birthday" }, "I eat cake on my ______.", "I eat cake on my birthday.")
        },

                [2] = new()
        {
            ("🐕🌳", "dog", new[] { "dog", "park", "play" }, "The dog ______.", "The dog plays in the park."),
            ("👧📚", "girl", new[] { "girl", "read", "book" }, "The girl ______.", "The girl reads a book."),
            ("🐦🌳", "bird", new[] { "bird", "nest", "tree" }, "The bird ______.", "The bird sits in a tree."),
            ("🍎🧺", "apple", new[] { "apple", "basket", "fruit" }, "The apple ______.", "The apple is in the basket."),
            ("🚲👦", "boy", new[] { "boy", "ride", "bicycle" }, "The boy ______.", "The boy rides a bicycle."),
            ("🌧️☂️", "rain", new[] { "rain", "umbrella", "wet" }, "I use ______.", "I use an umbrella in the rain."),
            ("🐝🌸", "bee", new[] { "bee", "flower", "collect" }, "The bee ______.", "The bee collects nectar from flowers."),
            ("👩🍳", "mother", new[] { "mother", "cook", "food" }, "My mother ______.", "My mother cooks food."),
            ("🐈🪑", "cat", new[] { "cat", "chair", "sleep" }, "The cat ______.", "The cat sleeps on the chair."),
            ("🏫👧", "school", new[] { "school", "children", "learn" }, "Children ______.", "Children learn at school."),
            ("🌻☀️", "flower", new[] { "flower", "sunlight", "grow" }, "The flower ______.", "The flower grows in sunlight."),
            ("🐟🌊", "fish", new[] { "fish", "water", "swim" }, "The fish ______.", "The fish swims in water."),
            ("🧒🍌", "child", new[] { "child", "banana", "eat" }, "The child ______.", "The child eats a banana."),
            ("🚂👨‍👩‍👧", "train", new[] { "train", "family", "travel" }, "The family ______.", "The family travels by train."),
            ("🐄🌾", "cow", new[] { "cow", "grass", "eat" }, "The cow ______.", "The cow eats grass."),
            ("🧹🏠", "child", new[] { "child", "room", "clean" }, "The child ______.", "The child cleans the room."),
            ("🦋🌺", "butterfly", new[] { "butterfly", "flower", "colourful" }, "The butterfly ______.", "The butterfly is colourful."),
            ("👨‍🌾🥕", "farmer", new[] { "farmer", "vegetables", "grow" }, "The farmer ______.", "The farmer grows vegetables."),
            ("🐶🦴", "puppy", new[] { "puppy", "bone", "chew" }, "The puppy ______.", "The puppy chews a bone."),
            ("🌙⭐", "night", new[] { "night", "stars", "shine" }, "The stars ______.", "The stars shine at night."),
            ("👧🎨", "girl", new[] { "girl", "picture", "paint" }, "The girl ______.", "The girl paints a picture."),
            ("🍉☀️", "watermelon", new[] { "watermelon", "summer", "eat" }, "We ______.", "We eat watermelon in summer."),
            ("🐢🐢", "turtle", new[] { "turtle", "slow", "walk" }, "The turtle ______.", "The turtle walks slowly."),
            ("🧒🤝", "children", new[] { "children", "friend", "help" }, "The children ______.", "The children help their friend."),
            ("🌳🐿️", "squirrel", new[] { "squirrel", "tree", "climb" }, "The squirrel ______.", "The squirrel climbs the tree.")
        },

                [3] = new()
        {
            ("🏞️🚶", "hikers", new[] { "hikers", "mountain", "explore", "nature" }, "Write a sentence describing the scene.", "The hikers explore the mountain."),
            ("🐝🌻🌞", "bee", new[] { "bee", "flower", "sunny", "nectar" }, "Write a sentence describing the scene.", "The bee collects nectar from a flower on a sunny day."),
            ("👨‍🌾🌱💧", "farmer", new[] { "farmer", "plant", "water", "garden" }, "Write a sentence describing the scene.", "The farmer waters the plants in the garden."),
            ("👧📖🛋️", "girl", new[] { "girl", "read", "story", "sofa" }, "Write a sentence describing the scene.", "The girl reads a story on the sofa."),
            ("🐦🪺🌳", "birds", new[] { "birds", "nest", "tree", "build" }, "Write a sentence describing the scene.", "The birds build a nest in the tree."),
            ("🚴🌳☀️", "children", new[] { "children", "bicycle", "park", "ride" }, "Write a sentence describing the scene.", "The children ride bicycles in the park."),
            ("🐘🌊", "elephant", new[] { "elephant", "river", "drink", "water" }, "Write a sentence describing the scene.", "The elephant drinks water from the river."),
            ("🧑‍🍳🍲", "chef", new[] { "chef", "cook", "delicious", "meal" }, "Write a sentence describing the scene.", "The chef cooks a delicious meal."),
            ("🐶🏡", "puppy", new[] { "puppy", "garden", "play", "happy" }, "Write a sentence describing the scene.", "The happy puppy plays in the garden."),
            ("🌧️👧☂️", "girl", new[] { "girl", "rain", "umbrella", "walk" }, "Write a sentence describing the scene.", "The girl walks with an umbrella in the rain."),
            ("🦋🌼", "butterfly", new[] { "butterfly", "colourful", "flower", "land" }, "Write a sentence describing the scene.", "The colourful butterfly lands on a flower."),
            ("👩‍🏫🧒📚", "teacher", new[] { "teacher", "students", "lesson", "explain" }, "Write a sentence describing the scene.", "The teacher explains the lesson to the students."),
            ("🧒🧹🏫", "children", new[] { "children", "classroom", "clean", "together" }, "Write a sentence describing the scene.", "The children clean their classroom together."),
            ("🐒🌴🍌", "monkey", new[] { "monkey", "tree", "banana", "eat" }, "Write a sentence describing the scene.", "The monkey eats a banana in the tree."),
            ("🚣🌊", "boat", new[] { "boat", "lake", "row", "family" }, "Write a sentence describing the scene.", "The family rows a boat across the lake."),
            ("🌈🌧️", "rainbow", new[] { "rainbow", "rain", "colourful", "sky" }, "Write a sentence describing the scene.", "A colourful rainbow appears in the sky after the rain."),
            ("🐕🦮", "dog", new[] { "dog", "walk", "owner", "street" }, "Write a sentence describing the scene.", "The dog walks along the street with its owner."),
            ("🍎🍐🧺", "fruit", new[] { "fruit", "basket", "fresh", "collect" }, "Write a sentence describing the scene.", "The basket contains fresh fruits."),
            ("🏕️🔥", "campers", new[] { "campers", "campfire", "night", "gather" }, "Write a sentence describing the scene.", "The campers gather around the campfire at night."),
            ("🐬🌊", "dolphin", new[] { "dolphin", "ocean", "jump", "water" }, "Write a sentence describing the scene.", "The dolphin jumps out of the ocean water."),
            ("🧒🌱", "children", new[] { "children", "seed", "plant", "garden" }, "Write a sentence describing the scene.", "The children plant seeds in the garden."),
            ("🐻🍯", "bear", new[] { "bear", "honey", "sweet", "eat" }, "Write a sentence describing the scene.", "The bear eats sweet honey."),
            ("🛒🥦", "family", new[] { "family", "market", "vegetables", "buy" }, "Write a sentence describing the scene.", "The family buys vegetables at the market."),
            ("🧑‍🚒🔥", "firefighter", new[] { "firefighter", "fire", "safety", "help" }, "Write a sentence describing the scene.", "The firefighter helps people during a fire."),
            ("🧒🎂🎉", "children", new[] { "children", "birthday", "cake", "celebrate" }, "Write a sentence describing the scene.", "The children celebrate a birthday with cake.")
        },

                [4] = new()
        {
            ("🌳🐿️🍂", "squirrel", new[] { "squirrel", "autumn", "collect", "nuts", "prepare" }, "Write a sentence describing the scene.", "The squirrel collects nuts to prepare for autumn."),
            ("🌊🐢♻️", "volunteers", new[] { "volunteers", "beach", "clean", "plastic", "protect" }, "Write a sentence describing the scene.", "The volunteers clean the beach to protect marine animals."),
            ("👩‍🔬🔬🧪", "scientist", new[] { "scientist", "experiment", "carefully", "discover", "result" }, "Write a sentence describing the scene.", "The scientist carefully studies the experiment results."),
            ("🏫🌱🧒", "students", new[] { "students", "school", "garden", "grow", "vegetables" }, "Write a sentence describing the scene.", "The students grow vegetables in their school garden."),
            ("🐘🌳🌿", "elephant", new[] { "elephant", "forest", "vegetation", "search", "food" }, "Write a sentence describing the scene.", "The elephant searches the forest for food."),
            ("🧑‍🚀🪐🚀", "astronaut", new[] { "astronaut", "space", "planet", "explore", "mission" }, "Write a sentence describing the scene.", "The astronaut explores a distant planet during the mission."),
            ("👨‍🍳🥗🥕", "chef", new[] { "chef", "fresh", "ingredients", "prepare", "healthy" }, "Write a sentence describing the scene.", "The chef prepares a healthy meal using fresh ingredients."),
            ("🌧️🌱🌻", "plants", new[] { "plants", "rainwater", "growth", "environment", "healthy" }, "Write a sentence describing the scene.", "Rainwater helps plants grow and keeps the environment healthy."),
            ("🏞️🧑‍🤝‍🧑🚶", "friends", new[] { "friends", "nature", "hiking", "beautiful", "landscape" }, "Write a sentence describing the scene.", "The friends enjoy hiking through the beautiful landscape."),
            ("📚👧💡", "student", new[] { "student", "library", "research", "knowledge", "discover" }, "Write a sentence describing the scene.", "The student discovers useful information while researching in the library."),
            ("🐝🌸🌍", "bees", new[] { "bees", "pollination", "flowers", "important", "ecosystem" }, "Write a sentence describing the scene.", "Bees play an important role in pollinating flowers."),
            ("🏘️🤝🧹", "community", new[] { "community", "neighbourhood", "organize", "clean", "together" }, "Write a sentence describing the scene.", "The community organizes a neighbourhood cleanup together."),
            ("🌲🐦🌿", "birds", new[] { "birds", "forest", "habitat", "protect", "wildlife" }, "Write a sentence describing the scene.", "Protecting the forest helps preserve bird habitats."),
            ("🚲🌳🌍", "children", new[] { "children", "bicycle", "environment", "transportation", "healthy" }, "Write a sentence describing the scene.", "Riding bicycles is a healthy and environmentally friendly way to travel."),
            ("🐢🌊🛡️", "turtle", new[] { "turtle", "ocean", "plastic", "pollution", "danger" }, "Write a sentence describing the scene.", "Plastic pollution can put ocean turtles in danger."),
            ("🎨🖼️🧒", "artist", new[] { "artist", "imagination", "colourful", "painting", "create" }, "Write a sentence describing the scene.", "The artist creates a colourful painting using imagination."),
            ("🌾👨‍🌾🚜", "farmer", new[] { "farmer", "harvest", "crop", "season", "carefully" }, "Write a sentence describing the scene.", "The farmer carefully harvests crops during the season."),
            ("🏥👩‍⚕️🧑", "doctor", new[] { "doctor", "patient", "health", "care", "medicine" }, "Write a sentence describing the scene.", "The doctor helps the patient improve their health."),
            ("⛺🌲🌌", "campers", new[] { "campers", "forest", "stars", "night", "observe" }, "Write a sentence describing the scene.", "The campers observe the stars during the quiet night."),
            ("📦♻️🌍", "children", new[] { "children", "recycle", "materials", "reduce", "waste" }, "Write a sentence describing the scene.", "The children recycle materials to reduce waste."),
            ("🐕🦺🧑", "guide dog", new[] { "guide dog", "person", "help", "safely", "travel" }, "Write a sentence describing the scene.", "A guide dog helps a person travel safely."),
            ("🌻🦋🐝", "garden", new[] { "garden", "flowers", "butterflies", "bees", "attract" }, "Write a sentence describing the scene.", "The garden attracts butterflies and bees with its flowers."),
            ("🏛️🧒📷", "children", new[] { "children", "museum", "history", "learn", "exhibit" }, "Write a sentence describing the scene.", "The children learn about history by exploring museum exhibits."),
            ("🏞️💧🌳", "river", new[] { "river", "water", "wildlife", "environment", "important" }, "Write a sentence describing the scene.", "The river provides water for wildlife and the environment."),
            ("🎭🧑‍🤝‍🧑🎉", "performers", new[] { "performers", "stage", "audience", "celebrate", "talent" }, "Write a sentence describing the scene.", "The performers share their talents with the audience on stage.")
        }
            };

            if (!pools.TryGetValue(levelId, out var pool))
                throw new InvalidOperationException($"Sentence writing pool not found for Level {levelId}.");

            string questionText;
            object data;
            string correctAnswer;

            var selected = new List<(string Picture, string Object, string[] Clues, string Starter, string Answer)>();

            // Find a unique combination of exercises.
            for (int attempt = 0; attempt < 50; attempt++)
            {
                selected = pool
                    .OrderBy(_ => Random.Shared.Next())
                    .Take(Math.Min(settings.ExerciseCount, pool.Count))
                    .ToList();

                string combination = questionTypeCode + "|" +
                    levelId + "|" + actualDifficulty + "|" +
                    string.Join("|", selected.Select(x => x.Object + ":" + x.Answer));

                if (usedGameCombinations.Add(combination))
                    break;

                selected.Clear();
            }

            if (selected.Count == 0)
            {
                throw new InvalidOperationException(
                    "Unable to generate a unique guided sentence writing worksheet.");
            }

            switch (questionTypeCode)
            {
                case "DESCRIBE_PIC_IN_ONE_SENTENCE":
                    {
                        var items = selected.Select(x => new
                        {
                            picture = x.Picture,
                            clues = x.Clues.Take(settings.PictureClueCount).ToList(),
                            writingLines = levelId <= 2 ? 2 : 3,
                            sampleAnswer = x.Answer,
                            showGuide = settings.ShowGuide
                        }).ToList();

                        questionText =
                            "Look at each picture and describe it in one sentence.";

                        data = new
                        {
                            renderKey = "DescribePictureInOneSentence",
                            items,
                            showGuide = settings.ShowGuide
                        };

                        correctAnswer = string.Join(" | ", selected.Select(x => x.Answer));
                        break;
                    }

                case "WRITE_SENTENCES_ABOUT_OBJECT":
                    {
                        var items = selected.Select(x => new
                        {
                            picture = x.Picture,
                            objectName = x.Object,
                            prompt = levelId == 1
                                ? $"Write one sentence about the {x.Object}."
                                : $"Describe the {x.Object} in a sentence.",
                            writingLines = levelId <= 2 ? 2 : 3,
                            sampleAnswer = x.Answer,
                            showGuide = settings.ShowGuide
                        }).ToList();

                        questionText =
                            "Write a meaningful sentence about each object.";

                        data = new
                        {
                            renderKey = "WriteSentenceAboutObject",
                            items,
                            showGuide = settings.ShowGuide
                        };

                        correctAnswer = string.Join(" | ", selected.Select(x => x.Answer));
                        break;
                    }

                case "WRITE_SENTENCE_USING_PIC_CLUES":
                    {
                        var items = selected.Select(x => new
                        {
                            picture = x.Picture,
                            clues = x.Clues.Take(settings.PictureClueCount).ToList(),
                            writingLines = levelId <= 2 ? 2 : 3,
                            sampleAnswer = x.Answer,
                            showGuide = settings.ShowGuide
                        }).ToList();

                        questionText =
                            "Use the picture clues to write a meaningful sentence.";

                        data = new
                        {
                            renderKey = "WriteSentencesUsingPictureClues",
                            items,
                            showGuide = settings.ShowGuide
                        };

                        correctAnswer = string.Join(" | ", selected.Select(x => x.Answer));
                        break;
                    }

                case "COMPLETE_THE_GIVEN_SENTENCE":
                    {
                        var items = selected.Select(x => new
                        {
                            picture = x.Picture,
                            sentenceStarter = x.Starter,
                            writingLines = levelId <= 2 ? 2 : 3,
                            sampleAnswer = x.Answer,
                            showGuide = settings.ShowGuide
                        }).ToList();

                        questionText =
                            "Complete each sentence with your own words.";

                        data = new
                        {
                            renderKey = "CompleteTheGivenSentence",
                            items,
                            showGuide = settings.ShowGuide
                        };

                        correctAnswer = string.Join(" | ", selected.Select(x => x.Answer));
                        break;
                    }

                default:
                    throw new InvalidOperationException(
                        $"Unsupported guided sentence writing question type: {questionTypeCode}");
            }

            return CreateQuestion(
                questionNumber,
                questionTypeId,
                questionText,
                data,
                correctAnswer);
        }
    }
}
