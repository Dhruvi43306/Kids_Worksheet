using kids_app.Models;
using kids_app.Services.Configurations.Reading;
using System.Text.Json;

namespace kids_app.Services
{
    public partial class EarlyLevelWorksheetGenerationService
    {

        private GeneratedQuestion GenerateWordMysteryQuestion(int questionNumber,QuestionType questionType,int levelId,int difficultyId,HashSet<string>? usedGameCombinations = null)
        {
            var code = questionType.Code?.Trim().ToUpperInvariant();

            var templates = new List<(
                string Word,
                string Clue,
                string Hint,
                string Explanation
            )>();

            switch (code)
            {
                case "FIND_THE_HIDDEN_WORD":
                    templates = new()
            {
                (
                    "APPLE",
                    "Find the fruit hidden in the letter grid.",
                    "It is a fruit that can be red or green.",
                    "APPLE is hidden horizontally in the letter grid."
                ),
                (
                    "TIGER",
                    "Find the wild animal hidden in the letter grid.",
                    "It has orange fur with black stripes.",
                    "TIGER is hidden horizontally in the letter grid."
                ),
                (
                    "PLANT",
                    "Find the living thing that grows in soil.",
                    "It needs sunlight and water to grow.",
                    "PLANT is hidden horizontally in the letter grid."
                ),
                (
                    "CHAIR",
                    "Find the object people sit on.",
                    "It usually has a seat and legs.",
                    "CHAIR is hidden horizontally in the letter grid."
                ),
                (
                    "CLOUD",
                    "Find what you see floating in the sky.",
                    "It can bring rain.",
                    "CLOUD is hidden horizontally in the letter grid."
                ),
                (
                    "BREAD",
                    "Find the food often made from flour.",
                    "People may eat it for breakfast.",
                    "BREAD is hidden horizontally in the letter grid."
                )
            };
                    break;

                case "DECODE_WORD_CLUES":
                    templates = new()
            {
                (
                    "RAINBOW",
                    "I appear in the sky after rain. I have many beautiful colours. What am I?",
                    "I have seven commonly named colours.",
                    "A rainbow can appear when sunlight shines through water droplets."
                ),
                (
                    "ELEPHANT",
                    "I am a very large land animal. I have a long trunk and big ears. Who am I?",
                    "I am known for my trunk.",
                    "An elephant is a large animal with a trunk."
                ),
                (
                    "UMBRELLA",
                    "You open me when it rains. I help keep you dry. What am I?",
                    "You can carry me in your hand.",
                    "An umbrella protects people from rain."
                ),
                (
                    "BUTTERFLY",
                    "I have colourful wings. I visit flowers and begin life as a caterpillar. Who am I?",
                    "I am an insect with wings.",
                    "A butterfly develops from a caterpillar."
                ),
                (
                    "PENCIL",
                    "You use me to write and draw. I can be sharpened when my tip becomes dull. What am I?",
                    "I am commonly kept in a school bag.",
                    "A pencil is used for writing and drawing."
                ),
                (
                    "GIRAFFE",
                    "I am a tall animal with a very long neck and spots. Who am I?",
                    "I can reach leaves high in trees.",
                    "A giraffe is recognised by its long neck and spotted body."
                )
            };
                    break;

                case "GUESS_THE_MYSTERY_WORD":
                    templates = new()
            {
                (
                    "MOON",
                    "I shine in the night sky. I look bright, but I do not make my own light. What am I?",
                    "You can sometimes see me during the day too.",
                    "The Moon reflects light from the Sun."
                ),
                (
                    "DOCTOR",
                    "I help sick people feel better. I examine patients and may give medicine. Who am I?",
                    "I work in a hospital or clinic.",
                    "A doctor helps people with their health."
                ),
                (
                    "PENGUIN",
                    "I am a bird that cannot fly. I swim well and have a black-and-white body. Who am I?",
                    "I am often associated with icy places.",
                    "A penguin is a flightless bird that is an excellent swimmer."
                ),
                (
                    "CLOCK",
                    "I have hands or numbers. I help you know when it is time for school, meals or sleep. What am I?",
                    "You can find me on a wall or wrist.",
                    "A clock tells us the time."
                ),
                (
                    "GARDEN",
                    "Flowers and plants grow in me. People may water me and remove weeds. What am I?",
                    "You might find me outside a home.",
                    "A garden is a place where plants and flowers grow."
                ),
                (
                    "DOLPHIN",
                    "I live in the sea. I am a mammal and use a blowhole to breathe. Who am I?",
                    "I am known for being intelligent and playful.",
                    "A dolphin is a marine mammal that breathes air."
                )
            };
                    break;

                default:
                    throw new InvalidOperationException(
                        $"Unsupported word mystery question type: {questionType.Code}");
            }

            if (templates.Count == 0)
            {
                throw new InvalidOperationException(
                    $"No templates found for question type: {questionType.Code}");
            }

            var availableTemplates = templates
                .Select((template, index) => new
                {
                    Template = template,
                    Index = index
                })
                .Where(x =>
                    usedGameCombinations == null ||
                    !usedGameCombinations.Contains(
                        $"{code}_{levelId}_{difficultyId}_{x.Index}"))
                .ToList();

            var selectedItem = availableTemplates.Count > 0
                ? availableTemplates[Random.Shared.Next(availableTemplates.Count)]
                : new
                {
                    Template = templates[Random.Shared.Next(templates.Count)],
                    Index = -1
                };

            if (usedGameCombinations != null && selectedItem.Index >= 0)
            {
                usedGameCombinations.Add(
                    $"{code}_{levelId}_{difficultyId}_{selectedItem.Index}");
            }

            var selected = selectedItem.Template;

            var optionCount = WordMysteryDifficultyConfig.GetOptionCount(
                levelId,
                difficultyId);

            var allWords = templates
                .Select(x => x.Word)
                .Where(x => !string.Equals(
                    x,
                    selected.Word,
                    StringComparison.OrdinalIgnoreCase))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(_ => Random.Shared.Next())
                .ToList();

            var options = allWords
                .Take(Math.Max(0, optionCount - 1))
                .Append(selected.Word)
                .OrderBy(_ => Random.Shared.Next())
                .ToList();

            var question = code switch
            {
                "FIND_THE_HIDDEN_WORD" =>
                    "Find the hidden word in the letter grid.",

                "DECODE_WORD_CLUES" =>
                    "Read the clue and decode the correct word.",

                "GUESS_THE_MYSTERY_WORD" =>
                    "Read the clues and guess the mystery word.",

                _ => throw new InvalidOperationException(
                    $"Unsupported word mystery question type: {code}")
            };

            string? grid = null;

            if (code == "FIND_THE_HIDDEN_WORD")
            {
                var letters = selected.Word.ToCharArray().ToList();

                // Add distractor letters to make the word-search grid.
                const string extraLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

                while (letters.Count < 25)
                {
                    letters.Add(extraLetters[
                        Random.Shared.Next(extraLetters.Length)]);
                }

                // Place the target word horizontally in a five-column grid.
                var row = Random.Shared.Next(0, 5);
                var startColumn = Random.Shared.Next(0, 6 - selected.Word.Length);

                var gridLetters = letters
                    .Take(25)
                    .ToArray();

                for (int i = 0; i < selected.Word.Length; i++)
                {
                    gridLetters[row * 5 + startColumn + i] = selected.Word[i];
                }

                // Shuffle only cells outside the target word.
                var targetPositions = Enumerable.Range(
                        row * 5 + startColumn,
                        selected.Word.Length)
                    .ToHashSet();

                var otherPositions = Enumerable.Range(0, 25)
                    .Where(i => !targetPositions.Contains(i))
                    .OrderBy(_ => Random.Shared.Next())
                    .ToList();

                var otherLetters = otherPositions
                    .Select(i => gridLetters[i])
                    .OrderBy(_ => Random.Shared.Next())
                    .ToList();

                for (int i = 0; i < otherPositions.Count; i++)
                {
                    gridLetters[otherPositions[i]] = otherLetters[i];
                }

                grid = new string(gridLetters);
            }

            var questionData = new
            {
                QuestionKind = code,
                Word = code == "FIND_THE_HIDDEN_WORD" ? grid : selected.Word,
                Clue = selected.Clue,
                Question = question,
                Options = options,
                Hint = selected.Hint,
                Explanation = selected.Explanation
            };

            return new GeneratedQuestion
            {
                QuestionNumber = questionNumber,
                QuestionTypeId = questionType.QuestionTypeId,
                QuestionText = question,
                QuestionDataJson = JsonSerializer.Serialize(questionData),
                CorrectAnswer = selected.Word,
                Marks = 1
            };
        }


        private GeneratedQuestion GenerateWordRelationshipsQuestion(int questionNumber,QuestionType questionType,int levelId,int difficultyId,HashSet<string>? usedGameCombinations = null)
        {
            var code = questionType.Code?.Trim().ToUpperInvariant();

            var templates = new List<(
                string Question,
                string Relationship,
                string Answer,
                string[] WrongAnswers,
                string Hint,
                string Explanation
            )>();

            switch (code)
            {
                case "WORD_ANALOGIES":
                    templates.AddRange(new[]
                    {
                (
                    "Bird : Nest :: Bee : ?",
                    "A nest is the home of a bird.",
                    "Hive",
                    new[] { "Den", "Stable", "Cave", "Pond" },
                    "Think about where bees live together.",
                    "A bird lives in a nest, and bees live together in a hive."
                ),
                (
                    "Puppy : Dog :: Kitten : ?",
                    "A puppy is a young dog.",
                    "Cat",
                    new[] { "Cow", "Horse", "Goat", "Sheep" },
                    "A kitten grows into this animal.",
                    "A puppy is a young dog, and a kitten is a young cat."
                ),
                (
                    "Hand : Glove :: Foot : ?",
                    "A glove is worn on a hand.",
                    "Sock",
                    new[] { "Hat", "Shirt", "Belt", "Scarf" },
                    "You wear it on your foot.",
                    "A glove covers a hand, and a sock covers a foot."
                ),
                (
                    "Day : Sun :: Night : ?",
                    "The Sun is commonly seen during the day.",
                    "Moon",
                    new[] { "Cloud", "Rainbow", "Tree", "Flower" },
                    "Look at the night sky.",
                    "The Sun is associated with daytime, while the Moon is associated with nighttime."
                ),
                (
                    "Fish : Water :: Bird : ?",
                    "Fish live in water.",
                    "Air",
                    new[] { "Soil", "Sand", "Fire", "Rock" },
                    "Birds fly through it.",
                    "Fish live in water, while birds fly through the air."
                ),
                (
                    "Teacher : School :: Doctor : ?",
                    "A teacher commonly works in a school.",
                    "Hospital",
                    new[] { "Farm", "Factory", "Library", "Airport" },
                    "Think about where doctors treat patients.",
                    "Teachers commonly work in schools, and doctors commonly work in hospitals."
                ),
                (
                    "Knife : Cut :: Pencil : ?",
                    "A knife is used to cut things.",
                    "Write",
                    new[] { "Cook", "Wash", "Sleep", "Drive" },
                    "Think about what you do with a pencil.",
                    "A knife is used for cutting, and a pencil is used for writing."
                ),
                (
                    "Hot : Cold :: Big : ?",
                    "Hot and cold are opposites.",
                    "Small",
                    new[] { "Tall", "Wide", "Long", "Heavy" },
                    "Find the opposite of big.",
                    "Hot is the opposite of cold, and big is the opposite of small."
                )
            });
                    break;

                case "COMPLETE_WORD_RELATIONSHIPS":
                    templates.AddRange(new[]
                    {
                (
                    "Complete the relationship: Cow : Calf :: Horse : ?",
                    "A calf is a young cow.",
                    "Foal",
                    new[] { "Puppy", "Kitten", "Lamb", "Chick" },
                    "Think about the name of a baby horse.",
                    "A baby cow is called a calf, and a baby horse is called a foal."
                ),
                (
                    "Complete the relationship: Water : Thirst :: Food : ?",
                    "Water helps satisfy thirst.",
                    "Hunger",
                    new[] { "Sleep", "Cold", "Fear", "Noise" },
                    "What feeling does food help satisfy?",
                    "Water helps satisfy thirst, while food helps satisfy hunger."
                ),
                (
                    "Complete the relationship: Monday : Tuesday :: Friday : ?",
                    "Tuesday comes after Monday.",
                    "Saturday",
                    new[] { "Sunday", "Thursday", "Wednesday", "Monday" },
                    "Which day comes after Friday?",
                    "Tuesday follows Monday, and Saturday follows Friday."
                ),
                (
                    "Complete the relationship: Book : Read :: Song : ?",
                    "We read a book.",
                    "Listen",
                    new[] { "Draw", "Build", "Cook", "Paint" },
                    "What do you do when you hear a song?",
                    "We read books and listen to songs."
                ),
                (
                    "Complete the relationship: Morning : Breakfast :: Evening : ?",
                    "Breakfast is commonly eaten in the morning.",
                    "Dinner",
                    new[] { "Lunch", "Snack", "Dessert", "Juice" },
                    "Think about the meal commonly eaten in the evening.",
                    "Breakfast is a morning meal, and dinner is commonly an evening meal."
                ),
                (
                    "Complete the relationship: Painter : Paintbrush :: Writer : ?",
                    "A painter uses a paintbrush.",
                    "Pen",
                    new[] { "Hammer", "Spoon", "Ball", "Ruler" },
                    "What tool can a writer use?",
                    "A painter uses a paintbrush, and a writer can use a pen."
                ),
                (
                    "Complete the relationship: Seed : Plant :: Egg : ?",
                    "A seed can grow into a plant.",
                    "Bird",
                    new[] { "Stone", "Cloud", "Chair", "River" },
                    "Think of an animal that can hatch from an egg.",
                    "A seed can grow into a plant, and a bird can hatch from an egg."
                ),
                (
                    "Complete the relationship: Shoes : Feet :: Gloves : ?",
                    "Shoes are worn on feet.",
                    "Hands",
                    new[] { "Ears", "Eyes", "Head", "Knees" },
                    "Where do you wear gloves?",
                    "Shoes are worn on feet, and gloves are worn on hands."
                )
            });
                    break;

                case "IDENTIFY_RELATED_WORDS":
                    templates.AddRange(new[]
                    {
                (
                    "Which word is related to a doctor?",
                    "A doctor helps people when they are sick.",
                    "Hospital",
                    new[] { "Playground", "Garden", "Airport", "Forest" },
                    "Think about where a doctor works.",
                    "A hospital is a place where doctors treat patients."
                ),
                (
                    "Which word is related to a farmer?",
                    "A farmer grows crops and looks after farm animals.",
                    "Field",
                    new[] { "Cinema", "Classroom", "Airport", "Museum" },
                    "Think about where crops grow.",
                    "Farmers often grow crops in fields."
                ),
                (
                    "Which word is related to a kitchen?",
                    "People prepare and cook food in a kitchen.",
                    "Stove",
                    new[] { "Pillow", "Blackboard", "Swing", "Helmet" },
                    "Think about an appliance used for cooking.",
                    "A stove is commonly used to cook food in a kitchen."
                ),
                (
                    "Which word is related to a garden?",
                    "A garden is a place where plants and flowers grow.",
                    "Flower",
                    new[] { "Train", "Pencil", "Shoe", "Clock" },
                    "Think about something that grows in a garden.",
                    "Flowers are commonly grown in gardens."
                ),
                (
                    "Which word is related to a classroom?",
                    "Children learn and study in a classroom.",
                    "Blackboard",
                    new[] { "Refrigerator", "Steering wheel", "Pillow", "Spoon" },
                    "Think about something a teacher may write on.",
                    "A blackboard is commonly used for teaching in classrooms."
                ),
                (
                    "Which word is related to a rainy day?",
                    "Rain falls from clouds.",
                    "Umbrella",
                    new[] { "Sunglasses", "Fan", "Sandals", "Kite" },
                    "Think about something that protects you from rain.",
                    "An umbrella helps protect people from rain."
                ),
                (
                    "Which word is related to a library?",
                    "A library is a place where people borrow and read books.",
                    "Books",
                    new[] { "Vegetables", "Shoes", "Toys", "Tools" },
                    "Think about what you find on library shelves.",
                    "Libraries contain books for reading and learning."
                ),
                (
                    "Which word is related to a railway station?",
                    "People catch trains at a railway station.",
                    "Train",
                    new[] { "Boat", "Bicycle", "Helicopter", "Tractor" },
                    "Think about the vehicle that stops at a railway station.",
                    "Trains arrive at and leave from railway stations."
                )
            });
                    break;

                default:
                    throw new InvalidOperationException(
                        $"Unsupported word relationship question type: {questionType.Code}");
            }

            if (templates.Count == 0)
            {
                throw new InvalidOperationException(
                    $"No templates found for question type: {questionType.Code}");
            }

            // Select a template that has not already been used in this worksheet.
            var availableTemplates = templates
                .Select((template, index) => new { Template = template, Index = index })
                .Where(x =>
                    usedGameCombinations == null ||
                    !usedGameCombinations.Contains(
                        $"{code}_{levelId}_{difficultyId}_{x.Index}"))
                .ToList();

            var selectedItem = availableTemplates.Count > 0
                ? availableTemplates[Random.Shared.Next(availableTemplates.Count)]
                : new
                {
                    Template = templates[Random.Shared.Next(templates.Count)],
                    Index = -1
                };

            if (usedGameCombinations != null && selectedItem.Index >= 0)
            {
                usedGameCombinations.Add(
                    $"{code}_{levelId}_{difficultyId}_{selectedItem.Index}");
            }

            var selected = selectedItem.Template;

            var optionCount = WordRelationshipsDifficultyConfig.GetOptionCount(
                levelId,
                difficultyId);

            var options = selected.WrongAnswers
                .OrderBy(_ => Random.Shared.Next())
                .Take(optionCount - 1)
                .Append(selected.Answer)
                .OrderBy(_ => Random.Shared.Next())
                .ToList();

            var questionData = new
            {
                QuestionKind = code,
                Question = selected.Question,
                Relationship = selected.Relationship,
                Options = options,
                Hint = selected.Hint,
                Explanation = selected.Explanation
            };

            return new GeneratedQuestion
            {
                QuestionNumber = questionNumber,
                QuestionTypeId = questionType.QuestionTypeId,
                QuestionText = selected.Question,
                QuestionDataJson = JsonSerializer.Serialize(questionData),
                CorrectAnswer = selected.Answer,
                Marks = 1
            };
        }


        private GeneratedQuestion GenerateWordUsageQuestion(int questionNumber,QuestionType questionType,int levelId,int difficultyId,HashSet<string>? usedGameCombinations = null)
        {
            var code = questionType.Code?.Trim().ToUpperInvariant();

            var templates = new List<(
                string Sentence,
                string TargetWord,
                string Answer,
                string[] WrongAnswers,
                string Hint,
                string Explanation
            )>();

            switch (code)
            {
                case "CHOOSE_THE_BEST_WORD":
                    templates.AddRange(new[]
                    {
                (
                    "The sun is very ____ today.",
                    "",
                    "bright",
                    new[] { "hungry", "soft", "sleepy", "round" },
                    "Think about how the sun looks in the sky.",
                    "Bright describes the strong light from the sun."
                ),
                (
                    "The little bird can ____ in the sky.",
                    "",
                    "fly",
                    new[] { "swim", "read", "cook", "sleep" },
                    "Think about how birds move through the air.",
                    "Birds use their wings to fly."
                ),
                (
                    "Please ____ your hands before eating.",
                    "",
                    "wash",
                    new[] { "draw", "paint", "throw", "kick" },
                    "Think about keeping your hands clean.",
                    "We wash our hands to remove dirt and germs."
                ),
                (
                    "The baby is ____ because it has not eaten.",
                    "",
                    "hungry",
                    new[] { "shiny", "empty", "tall", "quiet" },
                    "Think about how someone feels when they need food.",
                    "Hungry means needing or wanting food."
                ),
                (
                    "The rabbit runs ____ across the garden.",
                    "",
                    "quickly",
                    new[] { "silently", "heavily", "sadly", "carefully" },
                    "Think about how fast the rabbit moves.",
                    "Quickly describes doing something at a fast speed."
                ),
                (
                    "We wear a coat when the weather is ____.",
                    "",
                    "cold",
                    new[] { "delicious", "sleepy", "noisy", "hungry" },
                    "Think about weather that makes us feel chilly.",
                    "A coat helps keep us warm when it is cold."
                ),
                (
                    "The children were ____ when they saw the puppy.",
                    "",
                    "excited",
                    new[] { "broken", "empty", "careless", "wooden" },
                    "Think about feeling very happy and interested.",
                    "Excited describes a feeling of happiness and enthusiasm."
                ),
                (
                    "Please speak ____ in the library.",
                    "",
                    "quietly",
                    new[] { "angrily", "loudly", "quickly", "roughly" },
                    "Think about how people should behave in a library.",
                    "Quietly means making very little noise."
                )
            });
                    break;

                case "REPLACE_THE_UNDERLINED_WORD":
                    templates.AddRange(new[]
                    {
                (
                    "The elephant is a <b>big</b> animal.",
                    "big",
                    "large",
                    new[] { "tiny", "short", "weak", "thin" },
                    "Choose a word that means almost the same as big.",
                    "Large is a synonym of big."
                ),
                (
                    "The girl is <b>happy</b> today.",
                    "happy",
                    "glad",
                    new[] { "angry", "sad", "tired", "afraid" },
                    "Choose another word for feeling happy.",
                    "Glad means feeling pleased or happy."
                ),
                (
                    "The rabbit is <b>quick</b>.",
                    "quick",
                    "fast",
                    new[] { "slow", "weak", "lazy", "late" },
                    "Choose a word that means moving quickly.",
                    "Fast and quick have similar meanings."
                ),
                (
                    "The water is <b>cold</b>.",
                    "cold",
                    "chilly",
                    new[] { "warm", "hot", "boiling", "dry" },
                    "Choose a word that describes low temperature.",
                    "Chilly means somewhat cold."
                ),
                (
                    "The puppy is <b>small</b>.",
                    "small",
                    "tiny",
                    new[] { "huge", "giant", "enormous", "wide" },
                    "Choose a word that means very small.",
                    "Tiny means very small."
                ),
                (
                    "The old man is <b>kind</b>.",
                    "kind",
                    "caring",
                    new[] { "cruel", "selfish", "rude", "mean" },
                    "Choose a word that describes someone who cares about others.",
                    "Caring describes someone who shows kindness."
                ),
                (
                    "The room is <b>clean</b>.",
                    "clean",
                    "tidy",
                    new[] { "dirty", "messy", "broken", "crowded" },
                    "Choose a word that means neat and organised.",
                    "Tidy means clean and organised."
                ),
                (
                    "The boy was <b>brave</b>.",
                    "brave",
                    "courageous",
                    new[] { "fearful", "weak", "careless", "shy" },
                    "Choose a word that means showing courage.",
                    "Courageous means brave."
                )
            });
                    break;

                case "GUESS_MEANING_FROM_CONTEXT":
                    templates.AddRange(new[]
                    {
                (
                    "Riya was exhausted after running for a long time. She sat down to rest.",
                    "exhausted",
                    "Very tired",
                    new[] { "Very happy", "Very hungry", "Very excited", "Very cold" },
                    "What might someone feel after running for a long time?",
                    "Exhausted means extremely tired."
                ),
                (
                    "The tiny ant carried a crumb that was much bigger than its head.",
                    "tiny",
                    "Very small",
                    new[] { "Very large", "Very noisy", "Very fast", "Very bright" },
                    "Look at how the ant is described.",
                    "Tiny means extremely small."
                ),
                (
                    "The room was silent. Nobody spoke or made a sound.",
                    "silent",
                    "Without noise",
                    new[] { "Full of colour", "Very crowded", "Very bright", "Full of music" },
                    "Notice what nobody was doing.",
                    "Silent means making no sound."
                ),
                (
                    "The generous boy shared his lunch with a friend who had no food.",
                    "generous",
                    "Willing to share",
                    new[] { "Always angry", "Very sleepy", "Afraid of people", "Very careless" },
                    "Think about what the boy did with his lunch.",
                    "Generous describes someone who willingly gives or shares."
                ),
                (
                    "The road was slippery after the heavy rain, so the driver moved slowly.",
                    "slippery",
                    "Easy to slide on",
                    new[] { "Very dry", "Full of holes", "Very narrow", "Extremely hot" },
                    "Why did the driver move slowly after the rain?",
                    "Slippery describes a surface that is easy to slide on."
                ),
                (
                    "Mina was delighted when she received a gift on her birthday.",
                    "delighted",
                    "Very pleased",
                    new[] { "Very upset", "Very tired", "Very worried", "Very hungry" },
                    "Think about how Mina might feel when receiving a birthday gift.",
                    "Delighted means extremely pleased or happy."
                ),
                (
                    "The enormous whale looked much bigger than the little boat.",
                    "enormous",
                    "Extremely large",
                    new[] { "Very tiny", "Very quiet", "Very slow", "Very weak" },
                    "Compare the size of the whale and the boat.",
                    "Enormous means extremely large."
                ),
                (
                    "The curious child asked many questions about the stars and planets.",
                    "curious",
                    "Eager to learn",
                    new[] { "Afraid of everything", "Very sleepy", "Unkind to others", "Not interested" },
                    "Why did the child ask so many questions?",
                    "Curious means wanting to know or learn more."
                )
            });
                    break;

                default:
                    throw new InvalidOperationException(
                        $"Unsupported word usage question type: {questionType.Code}");
            }

            if (templates.Count == 0)
            {
                throw new InvalidOperationException(
                    $"No templates found for question type: {questionType.Code}");
            }

            var availableTemplates = templates
                .Select((template, index) => new
                {
                    Template = template,
                    Index = index
                })
                .Where(x =>
                    usedGameCombinations == null ||
                    !usedGameCombinations.Contains(
                        $"{code}_{levelId}_{difficultyId}_{x.Index}"))
                .ToList();

            var selectedItem = availableTemplates.Count > 0
                ? availableTemplates[Random.Shared.Next(availableTemplates.Count)]
                : new
                {
                    Template = templates[Random.Shared.Next(templates.Count)],
                    Index = -1
                };

            if (usedGameCombinations != null && selectedItem.Index >= 0)
            {
                usedGameCombinations.Add(
                    $"{code}_{levelId}_{difficultyId}_{selectedItem.Index}");
            }

            var selected = selectedItem.Template;

            var optionCount = WordUsageDifficultyConfig.GetOptionCount(
                levelId,
                difficultyId);

            var options = selected.WrongAnswers
                .OrderBy(_ => Random.Shared.Next())
                .Take(optionCount - 1)
                .Append(selected.Answer)
                .OrderBy(_ => Random.Shared.Next())
                .ToList();

            var question = code switch
            {
                "CHOOSE_THE_BEST_WORD" =>
                    "Choose the best word to complete the sentence.",

                "REPLACE_THE_UNDERLINED_WORD" =>
                    "Choose a word that has a similar meaning to the underlined word.",

                "GUESS_MEANING_FROM_CONTEXT" =>
                    "Read the sentence and choose the meaning of the highlighted word.",

                _ => throw new InvalidOperationException(
                    $"Unsupported word usage question type: {code}")
            };

            var questionData = new
            {
                QuestionKind = code,
                Question = question,
                Sentence = selected.Sentence,
                TargetWord = selected.TargetWord,
                Options = options,
                Hint = selected.Hint,
                Explanation = selected.Explanation
            };

            return new GeneratedQuestion
            {
                QuestionNumber = questionNumber,
                QuestionTypeId = questionType.QuestionTypeId,
                QuestionText = question,
                QuestionDataJson = JsonSerializer.Serialize(questionData),
                CorrectAnswer = selected.Answer,
                Marks = 1
            };
        }

        
private sealed record WordBuildingTemplate(
    string Question,
    string RootWord,
    string Prefix,
    string Suffix,
    string[] WordParts,
    string Answer,
    string[] WrongAnswers,
    string Hint,
    string Explanation
);

    // Place this method inside your generation service class.
    private GeneratedQuestion GenerateWordBuildingQuestiones(int questionNumber,int questionTypeId,string code,int levelId,int difficultyId,HashSet<string>? usedGameCombinations = null)
    {
        // Validate that the database ID matches the question code.
        var expectedQuestionTypeId = code switch
        {
            "BUILD_WORDS_FROM_ROOTS" => 451,
            "PREFIX_AND_SUFFIX_CHALLENGES" => 452,
            "CREATE_NEW_WORDS" => 453,
            _ => throw new ArgumentException(
                $"Unsupported word building code: {code}")
        };

        if (questionTypeId != expectedQuestionTypeId)
        {
            throw new ArgumentException(
                $"Question type ID {questionTypeId} does not match code {code}.");
        }

            // Validate level and difficulty and get the configured option count.
            int optionCount =
         kids_app.Services.Configurations.Reading.WordBuildingDifficultyConfig
             .GetOptionCount(levelId, difficultyId);

            WordBuildingTemplate[] templates = code switch
        {
            // ---------------------------------------------------------
            // 451 - BUILD WORDS FROM ROOTS
            // ---------------------------------------------------------
            "BUILD_WORDS_FROM_ROOTS" => new[]
            {
            new WordBuildingTemplate(
                "Which word can be made by adding the ending to 'help'?",
                "help", "", "ful", new[] { "help", "ful" },
                "Helpful",
                new[] { "Helpless", "Helping", "Helper" },
                "Think of an ending that means full of.",
                "Help + ful = helpful."
            ),
            new WordBuildingTemplate(
                "Which word can be made by adding the ending to 'care'?",
                "care", "", "ful", new[] { "care", "ful" },
                "Careful",
                new[] { "Careless", "Caring", "Career" },
                "The ending means full of care.",
                "Care + ful = careful."
            ),
            new WordBuildingTemplate(
                "Which word can be made by adding the ending to 'kind'?",
                "kind", "", "ness", new[] { "kind", "ness" },
                "Kindness",
                new[] { "Kindly", "Kinder", "Unkind" },
                "The ending changes a describing word into a naming word.",
                "Kind + ness = kindness."
            ),
            new WordBuildingTemplate(
                "Which word names a person who teaches?",
                "teach", "", "er", new[] { "teach", "er" },
                "Teacher",
                new[] { "Teaching", "Teachable", "Teachful" },
                "Think of a person who works in a school.",
                "Teach + er = teacher."
            ),
            new WordBuildingTemplate(
                "Which word tells how a quick action is done?",
                "quick", "", "ly", new[] { "quick", "ly" },
                "Quickly",
                new[] { "Quicker", "Quickest", "Quickness" },
                "The ending changes an adjective into an adverb.",
                "Quick + ly = quickly."
            ),
            new WordBuildingTemplate(
                "Which word can be made from the root word 'enjoy'?",
                "enjoy", "", "ment", new[] { "enjoy", "ment" },
                "Enjoyment",
                new[] { "Enjoyful", "Enjoyer", "Enjoying" },
                "The ending makes a naming word.",
                "Enjoy + ment = enjoyment."
            ),
            new WordBuildingTemplate(
                "Which word means without hope?",
                "hope", "", "less", new[] { "hope", "less" },
                "Hopeless",
                new[] { "Hopeful", "Hoping", "Hoper" },
                "The ending means without.",
                "Hope + less = hopeless."
            ),
            new WordBuildingTemplate(
                "Which word names the state of being dark?",
                "dark", "", "ness", new[] { "dark", "ness" },
                "Darkness",
                new[] { "Darkly", "Darker", "Darkest" },
                "The ending makes a naming word.",
                "Dark + ness = darkness."
            )
        },

            // ---------------------------------------------------------
            // 452 - PREFIX AND SUFFIX CHALLENGES
            // ---------------------------------------------------------
            "PREFIX_AND_SUFFIX_CHALLENGES" => new[]
            {
            new WordBuildingTemplate(
                "Add a prefix to 'happy' to make its opposite.",
                "happy", "un", "", new[] { "un", "happy" },
                "Unhappy",
                new[] { "Happily", "Happiness", "Reappear" },
                "The prefix means not.",
                "Un + happy = unhappy."
            ),
            new WordBuildingTemplate(
                "Add a prefix to 'kind' to make its opposite.",
                "kind", "un", "", new[] { "un", "kind" },
                "Unkind",
                new[] { "Kindness", "Kindly", "Rekindle" },
                "Use a prefix that means not.",
                "Un + kind = unkind."
            ),
            new WordBuildingTemplate(
                "Add a prefix to 'write' to show doing it again.",
                "write", "re", "", new[] { "re", "write" },
                "Rewrite",
                new[] { "Writer", "Writing", "Unwritten" },
                "The prefix means again.",
                "Re + write = rewrite."
            ),
            new WordBuildingTemplate(
                "Add a suffix to 'hope' to mean full of hope.",
                "hope", "", "ful", new[] { "hope", "ful" },
                "Hopeful",
                new[] { "Hopeless", "Hoping", "Hoped" },
                "The suffix means full of.",
                "Hope + ful = hopeful."
            ),
            new WordBuildingTemplate(
                "Add a suffix to 'care' to mean without care.",
                "care", "", "less", new[] { "care", "less" },
                "Careless",
                new[] { "Careful", "Caring", "Career" },
                "The suffix means without.",
                "Care + less = careless."
            ),
            new WordBuildingTemplate(
                "Add a prefix to 'play' to show playing again.",
                "play", "re", "", new[] { "re", "play" },
                "Replay",
                new[] { "Player", "Playful", "Playing" },
                "The prefix means again.",
                "Re + play = replay."
            ),
            new WordBuildingTemplate(
                "Add a suffix to 'thank' to make a describing word.",
                "thank", "", "ful", new[] { "thank", "ful" },
                "Thankful",
                new[] { "Thankless", "Thanking", "Thanker" },
                "The suffix means full of.",
                "Thank + ful = thankful."
            ),
            new WordBuildingTemplate(
                "Add a prefix to 'appear' to make its opposite.",
                "appear", "dis", "", new[] { "dis", "appear" },
                "Disappear",
                new[] { "Reappear", "Appearance", "Appearing" },
                "The prefix means opposite or away.",
                "Dis + appear = disappear."
            )
        },

            // ---------------------------------------------------------
            // 453 - CREATE NEW WORDS
            // ---------------------------------------------------------
            "CREATE_NEW_WORDS" => new[]
            {
            new WordBuildingTemplate(
                "Join the two word parts to create a meaningful word.",
                "", "", "", new[] { "sun", "shine" },
                "Sunshine",
                new[] { "Sunset", "Sunlight", "Moonshine" },
                "Join the two parts together.",
                "Sun + shine = sunshine."
            ),
            new WordBuildingTemplate(
                "Join the two word parts to create a meaningful word.",
                "", "", "", new[] { "rain", "bow" },
                "Rainbow",
                new[] { "Raincoat", "Rainfall", "Snowball" },
                "Think of colourful colours in the sky after rain.",
                "Rain + bow = rainbow."
            ),
            new WordBuildingTemplate(
                "Join the two word parts to create a meaningful word.",
                "", "", "", new[] { "tooth", "brush" },
                "Toothbrush",
                new[] { "Toothpaste", "Hairbrush", "Toothache" },
                "Think of something used to clean teeth.",
                "Tooth + brush = toothbrush."
            ),
            new WordBuildingTemplate(
                "Join the two word parts to create a meaningful word.",
                "", "", "", new[] { "play", "ground" },
                "Playground",
                new[] { "Playtime", "Groundwork", "Playful" },
                "Think of a place where children play.",
                "Play + ground = playground."
            ),
            new WordBuildingTemplate(
                "Join the two word parts to create a meaningful word.",
                "", "", "", new[] { "butter", "fly" },
                "Butterfly",
                new[] { "Buttercup", "Dragonfly", "Firefly" },
                "Think of a colourful flying insect.",
                "Butter + fly = butterfly."
            ),
            new WordBuildingTemplate(
                "Join the two word parts to create a meaningful word.",
                "", "", "", new[] { "bed", "room" },
                "Bedroom",
                new[] { "Bathroom", "Classroom", "Bedtime" },
                "Think of the room where you sleep.",
                "Bed + room = bedroom."
            ),
            new WordBuildingTemplate(
                "Join the two word parts to create a meaningful word.",
                "", "", "", new[] { "star", "fish" },
                "Starfish",
                new[] { "Goldfish", "Fishbowl", "Starling" },
                "Think of a sea animal shaped like a star.",
                "Star + fish = starfish."
            ),
            new WordBuildingTemplate(
                "Join the two word parts to create a meaningful word.",
                "", "", "", new[] { "foot", "ball" },
                "Football",
                new[] { "Footpath", "Basketball", "Footprint" },
                "Think of a popular ball game.",
                "Foot + ball = football."
            )
        },

            _ => throw new ArgumentException(
                $"Unsupported word building code: {code}")
        };

        // -------------------------------------------------------------
        // SELECT A TEMPLATE WITHOUT REPEATING DURING THIS RUN
        // -------------------------------------------------------------
        var availableIndexes = Enumerable.Range(0, templates.Length)
            .Where(index =>
                usedGameCombinations == null ||
                !usedGameCombinations.Contains(
                    $"{code}_{levelId}_{difficultyId}_{index}"))
            .ToList();

        int selectedIndex = availableIndexes.Count > 0
            ? availableIndexes[Random.Shared.Next(availableIndexes.Count)]
            : Random.Shared.Next(templates.Length);

        usedGameCombinations?.Add(
            $"{code}_{levelId}_{difficultyId}_{selectedIndex}");

        var selected = templates[selectedIndex];

        // -------------------------------------------------------------
        // BUILD AND SHUFFLE OPTIONS
        // -------------------------------------------------------------
        var wrongAnswers = selected.WrongAnswers
            .Where(answer => !string.Equals(
                answer,
                selected.Answer,
                StringComparison.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(_ => Random.Shared.Next())
            .Take(optionCount - 1)
            .ToList();

        var options = wrongAnswers
            .Append(selected.Answer)
            .OrderBy(_ => Random.Shared.Next())
            .ToList();

        // -------------------------------------------------------------
        // QUESTION DATA JSON
        // -------------------------------------------------------------
        var questionData = new
        {
            QuestionKind = code,
            Question = selected.Question,
            RootWord = selected.RootWord,
            Prefix = selected.Prefix,
            Suffix = selected.Suffix,
            WordParts = selected.WordParts,
            Options = options,
            Hint = selected.Hint,
            Explanation = selected.Explanation
        };

        return new GeneratedQuestion
        {
            QuestionNumber = questionNumber,
            QuestionTypeId = questionTypeId,
            QuestionText = selected.Question,
            QuestionDataJson = JsonSerializer.Serialize(questionData),
            CorrectAnswer = selected.Answer,
            Marks = 1
        };
    }


}
}
