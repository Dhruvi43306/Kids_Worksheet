using kids_app.Models;
using kids_app.Services.Configurations.Reading;
using Org.BouncyCastle.Asn1.X509.Qualified;
using Org.BouncyCastle.Pqc.Crypto.Lms;
using System.Configuration;
using System.Diagnostics.Metrics;
using System.Text.Json;
using System.Threading.Channels;
using static Mysqlx.Notice.Warning.Types;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace kids_app.Services
{
    public partial class EarlyLevelWorksheetGenerationService
    {
        private GeneratedQuestion GeneratePictureBasedReadingQuestion(int questionNumber, QuestionType questionType, int levelId, int difficultyId, string visualStyleName, List<string> visualIcons, HashSet<int> usedNumbers, HashSet<string> usedGameCombinations)
        {
            if (levelId < 1 || levelId > 4 ||
                difficultyId < 1 || difficultyId > 4)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(levelId),
                    "Invalid learning level or difficulty.");
            }

            if (visualIcons == null || visualIcons.Count < 3)
            {
                throw new InvalidOperationException(
                    "At least three active visual-style items are required.");
            }

            var code = questionType.Code.Trim().ToUpperInvariant();

            var random = Random.Shared;

            var settings = code switch
            {
                "OBSERVE_AND_ANSWER" =>
                    PictureBasedReadingDifficultyConfig
                        .ObserveAndAnswerByLevel[levelId][difficultyId - 1],

                "FIND_HIDDEN_DETAILS" =>
                    PictureBasedReadingDifficultyConfig
                        .FindHiddenDetailsByLevel[levelId][difficultyId - 1],

                "PICTURE_PREDICTION" =>
                    PictureBasedReadingDifficultyConfig
                        .PicturePredictionByLevel[levelId][difficultyId - 1],

                _ => throw new NotSupportedException(
                    $"Unsupported question type: {questionType.Code}")
            };

            var minimumObjects = settings.MinimumSceneObjects;
            var maximumObjects = settings.MaximumSceneObjects;

            var objectCount = random.Next(
                minimumObjects,
                maximumObjects + 1);

            if (visualIcons.Count < objectCount)
            {
                throw new InvalidOperationException(
                    $"Visual style '{visualStyleName}' does not contain enough active items. " +
                    $"Required: {objectCount}, Available: {visualIcons.Count}.");
            }

            // Select different objects for the scene.
            var sceneObjects = visualIcons
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .OrderBy(_ => random.Next())
                .Take(objectCount)
                .ToList();

            if (sceneObjects.Count < objectCount)
            {
                throw new InvalidOperationException(
                    "Not enough unique visual icons are available.");
            }

            var correctAnswer = string.Empty;
            var questionText = string.Empty;
            object questionData;

            switch (code)
            {
                case "OBSERVE_AND_ANSWER":
                    {
                        // Ask the child to count one object in the scene.
                        var targetIcon = sceneObjects[random.Next(sceneObjects.Count)];

                        var targetCount = random.Next(
                            1,
                            Math.Min(4, objectCount) + 1);

                        var displayObjects = sceneObjects
                            .Where(x => x != targetIcon)
                            .ToList();

                        var finalScene = new List<string>();

                        finalScene.AddRange(
                            Enumerable.Repeat(targetIcon, targetCount));

                        finalScene.AddRange(displayObjects);

                        finalScene = finalScene
                            .OrderBy(_ => random.Next())
                            .ToList();

                        var actualCount = finalScene.Count(x => x == targetIcon);

                        questionText =
                            $"Look carefully at the picture. How many {targetIcon} can you see?";

                        correctAnswer = actualCount.ToString();

                        questionData = new
                        {
                            ActivityType = code,
                            VisualStyleName = visualStyleName,
                            SceneObjects = finalScene,
                            TargetIcon = targetIcon,
                            OptionCount = settings.OptionCount,
                            CorrectAnswer = correctAnswer,
                            SceneComplexity = settings.SceneComplexity
                        };

                        break;
                    }

                case "FIND_HIDDEN_DETAILS":
                    {
                        // Select objects that the child must find in the scene.
                        var hiddenCount = Math.Min(
                            settings.HiddenDetailCount,
                            sceneObjects.Count - 1);

                        var hiddenTargets = sceneObjects
                            .OrderBy(_ => random.Next())
                            .Take(hiddenCount)
                            .ToList();

                        // All objects are available in the scene.
                        // The task is to locate the specified objects.
                        questionText =
                            $"Look carefully at the picture. Find these {hiddenCount} hidden details.";

                        correctAnswer = string.Join(",", hiddenTargets);

                        questionData = new
                        {
                            ActivityType = code,
                            VisualStyleName = visualStyleName,
                            SceneObjects = sceneObjects,
                            HiddenTargets = hiddenTargets,
                            HiddenDetailCount = hiddenCount,
                            OptionCount = settings.OptionCount,
                            SceneComplexity = settings.SceneComplexity
                        };

                        break;
                    }

                case "PICTURE_PREDICTION":
                    {
                        // Create a picture sequence and ask what comes next.
                        var sequenceLength = Math.Min(
                            objectCount,
                            Math.Max(3, settings.PredictionComplexity + 2));

                        var sequence = sceneObjects
                            .Take(sequenceLength)
                            .ToList();

                        var answerIcon = sequence[^1];

                        var visibleSequence = sequence
                            .Take(sequence.Count - 1)
                            .ToList();

                        var options = sceneObjects
                            .Where(x => x != answerIcon)
                            .Distinct()
                            .OrderBy(_ => random.Next())
                            .Take(Math.Max(0, settings.OptionCount - 1))
                            .ToList();

                        options.Add(answerIcon);

                        options = options
                            .OrderBy(_ => random.Next())
                            .ToList();

                        questionText =
                            "Look at the picture sequence. Which picture should come next?";

                        correctAnswer = answerIcon;

                        questionData = new
                        {
                            ActivityType = code,
                            VisualStyleName = visualStyleName,
                            Sequence = visibleSequence,
                            Options = options,
                            OptionCount = settings.OptionCount,
                            PredictionComplexity = settings.PredictionComplexity,
                            SceneComplexity = settings.SceneComplexity
                        };

                        break;
                    }

                default:
                    throw new NotSupportedException(
                        $"Unsupported question type: {questionType.Code}");
            }

            // Prevent repeating the same generated combination.
            var combinationKey =
                $"{levelId}_{difficultyId}_{questionType.QuestionTypeId}_" +
                $"{visualStyleName}_{string.Join("_", sceneObjects)}_{correctAnswer}";

            if (!usedGameCombinations.Add(combinationKey))
            {
                throw new InvalidOperationException(
                    "Duplicate picture-based reading question combination.");
            }

            return CreateQuestion(
                questionNumber,
                questionType.QuestionTypeId,
                questionText,
                questionData,
                correctAnswer);
        }


        private GeneratedQuestion GenerateStoryUnderstandingQuestion(int questionNumber, QuestionType questionType, int levelId, int difficultyId)
        {
            var settings = StoryUnderstandingDifficultyConfig.GetSettings(levelId, difficultyId);

            var random = Random.Shared;

            string code = questionType.Code.Trim().ToUpperInvariant();

            string story;
            string question;
            string correctAnswer;
            string characterName = "";
            string questionKind;

            List<string> options;

            // Each entry contains a story, question, correct answer and distractors.
            var characterFeelingStories = new[]
            {
        (
            Story: "Mia planted a small flower in her garden. Every day, she watered it. One morning, she saw a beautiful pink flower blooming. Mia smiled and clapped her hands.",
            Character: "Mia",
            Question: "How did Mia feel when she saw the flower?",
            Answer: "Happy",
            Wrong: new[] { "Sad", "Angry", "Scared" }
        ),
        (
            Story: "Tom was playing with his favourite ball. The ball rolled into a deep puddle. Tom looked at his muddy ball and began to cry.",
            Character: "Tom",
            Question: "How did Tom feel when his ball got muddy?",
            Answer: "Sad",
            Wrong: new[] { "Excited", "Proud", "Sleepy" }
        ),
        (
            Story: "A loud thunderclap shook the house. Lily heard the noise and quickly hid behind her mother.",
            Character: "Lily",
            Question: "How did Lily feel when she heard the thunder?",
            Answer: "Scared",
            Wrong: new[] { "Happy", "Proud", "Bored" }
        ),
        (
            Story: "Sam worked hard to build a tall tower with blocks. His tower stayed standing, and he showed it to his family.",
            Character: "Sam",
            Question: "How did Sam feel about his tower?",
            Answer: "Proud",
            Wrong: new[] { "Angry", "Afraid", "Lonely" }
        ),
        (
            Story: "Riya opened a gift on her birthday. Inside was the bicycle she had wanted for a long time. She jumped with excitement.",
            Character: "Riya",
            Question: "How did Riya feel when she opened the gift?",
            Answer: "Excited",
            Wrong: new[] { "Worried", "Sad", "Tired" }
        ),
        (
            Story: "Arun could not find his favourite storybook. He searched his room and looked under his bed, but it was missing.",
            Character: "Arun",
            Question: "How did Arun probably feel?",
            Answer: "Worried",
            Wrong: new[] { "Relaxed", "Proud", "Excited" }
        )
    };

            var characterActionStories = new[]
            {
        (
            Story: "A bird fell from its nest. Neha carefully picked it up and placed it back in the nest.",
            Character: "Neha",
            Question: "What did Neha do to help the bird?",
            Answer: "She placed it back in the nest.",
            Wrong: new[] { "She chased it away.", "She left it on the ground.", "She took it to school." }
        ),
        (
            Story: "Rahul saw toys scattered across the floor. He picked them up and placed them neatly in a box.",
            Character: "Rahul",
            Question: "What did Rahul do with the toys?",
            Answer: "He put them in a box.",
            Wrong: new[] { "He threw them outside.", "He hid them under the bed.", "He left them on the floor." }
        ),
        (
            Story: "Sara noticed that her grandmother was carrying heavy bags. Sara walked over and helped her carry them.",
            Character: "Sara",
            Question: "How did Sara help her grandmother?",
            Answer: "She carried the bags.",
            Wrong: new[] { "She ran away.", "She played with a ball.", "She closed the door." }
        ),
        (
            Story: "Aman finished reading his book. He closed it gently and returned it to the library shelf.",
            Character: "Aman",
            Question: "What did Aman do after reading?",
            Answer: "He returned the book to the shelf.",
            Wrong: new[] { "He tore the book.", "He left it outside.", "He gave it to a stranger." }
        ),
        (
            Story: "Meera saw a plant bending in the hot sun. She filled a small watering can and watered the plant.",
            Character: "Meera",
            Question: "What did Meera do for the plant?",
            Answer: "She watered it.",
            Wrong: new[] { "She pulled it out.", "She covered it with toys.", "She broke its leaves." }
        ),
        (
            Story: "Dev found a wallet near the playground. He took it to the school teacher so its owner could be found.",
            Character: "Dev",
            Question: "What did Dev do with the wallet?",
            Answer: "He gave it to the teacher.",
            Wrong: new[] { "He hid it.", "He threw it away.", "He kept it without telling anyone." }
        )
    };

            var problemSolutionStories = new[]
            {
        (
            Story: "A rainy day made the path to school very muddy. Tina did not want to dirty her shoes. She wore her rain boots and walked carefully to school.",
            Problem: "The path to school was muddy.",
            Solution: "Tina wore her rain boots."
        ),
        (
            Story: "The classroom was dark because the lights had gone out. The children could not read their books. Their teacher opened the curtains to let sunlight into the room.",
            Problem: "The classroom was too dark to read.",
            Solution: "The teacher opened the curtains."
        ),
        (
            Story: "A little puppy was thirsty after playing in the garden. Ravi noticed it looking for water. He filled a bowl with clean water for the puppy.",
            Problem: "The puppy was thirsty.",
            Solution: "Ravi gave the puppy clean water."
        ),
        (
            Story: "Anaya wanted to draw a picture, but all her crayons were scattered around the room. She collected them and put them into her pencil box.",
            Problem: "Anaya could not find her crayons easily.",
            Solution: "She collected them in her pencil box."
        ),
        (
            Story: "The class had a group project, but the children could not finish it alone. They decided to share the tasks and help one another.",
            Problem: "The children could not finish the project alone.",
            Solution: "They shared the tasks and worked together."
        ),
        (
            Story: "A strong wind blew the clothes off the drying line. Mother noticed the clothes on the ground. She picked them up and moved the drying line to a sheltered place.",
            Problem: "The wind blew the clothes off the line.",
            Solution: "Mother moved the drying line to a sheltered place."
        )
    };

            var moralStories = new[]
            {
        (
            Story: "A thirsty crow found a pot with a little water at the bottom. It could not reach the water with its beak. The crow dropped small stones into the pot. The water rose, and the crow drank it.",
            Moral: "Think carefully and find a way to solve problems.",
            Wrong: new[] { "Never help anyone.", "Give up when something is difficult.", "Waste water whenever you can." }
        ),
        (
            Story: "A boy found a wallet on the road. He gave it to a nearby shopkeeper. The owner returned and was happy to get it back. The boy felt good because he had done the right thing.",
            Moral: "Always be honest.",
            Wrong: new[] { "Keep things that belong to others.", "Never tell the truth.", "Take things without asking." }
        ),
        (
            Story: "A small rabbit saw a turtle struggling to cross a stream. The rabbit found a safe log and helped the turtle cross. The turtle thanked the rabbit.",
            Moral: "Help others when they need you.",
            Wrong: new[] { "Ignore everyone who needs help.", "Only help your friends.", "Laugh at people who struggle." }
        ),
        (
            Story: "Two friends wanted to play with the same toy. They argued at first. Then they decided to take turns. Both friends enjoyed playing together.",
            Moral: "Sharing and taking turns make play fair.",
            Wrong: new[] { "Always take what you want.", "Never share your toys.", "Argue whenever you disagree." }
        ),
        (
            Story: "A girl planted a seed and cared for it every day. At first, nothing appeared. She continued watering it, and soon a tiny plant grew.",
            Moral: "Patience and care can bring good results.",
            Wrong: new[] { "Stop trying when results are slow.", "Plants grow without any care.", "Never look after anything." }
        ),
        (
            Story: "A child saw paper lying in the park. He picked it up and put it in a dustbin. Soon, his friends joined him and helped clean the park.",
            Moral: "Keep your surroundings clean.",
            Wrong: new[] { "Throw rubbish wherever you like.", "Leave all cleaning to others.", "Make public places dirty." }
        )
    };

            switch (code)
            {
                case "CHARACTERFEELING":
                case "CHARACTER_FEELING":
                    {
                        var item = characterFeelingStories[random.Next(characterFeelingStories.Length)];

                        story = item.Story;
                        characterName = item.Character;
                        question = item.Question;
                        correctAnswer = item.Answer;
                        questionKind = "CharacterFeelings";

                        options = new List<string> { correctAnswer };
                        options.AddRange(item.Wrong);
                        break;
                    }

                case "CHARACTERACTION":
                case "CHARACTER_ACTION":
                    {
                        var item = characterActionStories[random.Next(characterActionStories.Length)];

                        story = item.Story;
                        characterName = item.Character;
                        question = item.Question;
                        correctAnswer = item.Answer;
                        questionKind = "CharacterActions";

                        options = new List<string> { correctAnswer };
                        options.AddRange(item.Wrong);
                        break;
                    }

                case "STORY_PROBLAM_AND_SOLUTION":
                case "STORY_PROBLEM_AND_SOLUTION":
                    {
                        var item = problemSolutionStories[random.Next(problemSolutionStories.Length)];

                        story = item.Story;
                        question = "What is the solution to the problem in the story?";
                        correctAnswer = item.Solution;
                        questionKind = "StoryProblemAndSolution";

                        options = new List<string>
            {
                correctAnswer,
                "The character ignored the problem.",
                "The character made the problem worse.",
                "The character left without doing anything."
            };
                        break;
                    }

                case "IDENTIFY_THE_MORAL":
                    {
                        var item = moralStories[random.Next(moralStories.Length)];

                        story = item.Story;
                        question = "What lesson can we learn from this story?";
                        correctAnswer = item.Moral;
                        questionKind = "IdentifyTheMoral";

                        options = new List<string> { correctAnswer };
                        options.AddRange(item.Wrong);
                        break;
                    }

                default:
                    throw new ArgumentException($"Unsupported Story Understanding type: {code}");
            }

            // Apply the configured option count.
            int optionCount = Math.Clamp(
                random.Next(settings.MinOptions, settings.MaxOptions + 1),
                2,
                options.Count);

            // Keep the correct answer and select enough distractors.
            var selectedOptions = new List<string> { correctAnswer };

            selectedOptions.AddRange(
                options
                    .Where(x => x != correctAnswer)
                    .OrderBy(_ => random.Next())
                    .Take(optionCount - 1));

            // Shuffle the final choices so the answer is not always first.
            selectedOptions = selectedOptions
                .OrderBy(_ => random.Next())
                .ToList();

            var questionData = new
            {
                QuestionKind = questionKind,
                Story = story,
                CharacterName = characterName,
                Question = question,
                Options = selectedOptions,
                Problem = code.Contains("PROBLEM", StringComparison.Ordinal)
                    ? problemSolutionStories.FirstOrDefault(x => x.Solution == correctAnswer).Problem
                    : null,
                Solution = code.Contains("PROBLEM", StringComparison.Ordinal)
                    ? correctAnswer
                    : null,
                StorySentenceCount = story
                    .Split('.', StringSplitOptions.RemoveEmptyEntries)
                    .Length,
                LearningLevelId = levelId,
                DifficultyId = difficultyId
            };

            return new GeneratedQuestion
            {
                QuestionNumber = questionNumber,
                QuestionTypeId = questionType.QuestionTypeId,
                QuestionText = question,
                QuestionDataJson = JsonSerializer.Serialize(questionData),
                CorrectAnswer = correctAnswer,
                Marks = 1
            };
        }



        private GeneratedQuestion GenerateStoryInferenceQuestion(int questionNumber, QuestionType questionType, int levelId, int difficultyId, HashSet<string>? usedGameCombinations = null)
        {
            usedGameCombinations ??= new HashSet<string>();

            if (questionType == null)
                throw new ArgumentNullException(nameof(questionType));

            if (string.IsNullOrWhiteSpace(questionType.Code))
                throw new InvalidOperationException("Question type code cannot be empty.");

            var code = questionType.Code.Trim().ToUpperInvariant();

            var templates = new List<(
                string Story,
                string Question,
                string CorrectAnswer,
                string[] WrongAnswers,
                string? StoryEnding,
                string? Clue,
                string? HighlightedText,
                string? ContextHint,
                string? ClueExplanation
            )>();

            // Explicitly typed helper prevents CS0826 tuple array inference errors.
            void AddTemplates(params (
                string Story,
                string Question,
                string CorrectAnswer,
                string[] WrongAnswers,
                string? StoryEnding,
                string? Clue,
                string? HighlightedText,
                string? ContextHint,
                string? ClueExplanation
            )[] items)
            {
                templates.AddRange(items);
            }

            switch (code)
            {
                // -------------------------------------------------
                // 431 - PREDICT THE ENDING
                // -------------------------------------------------
                case "PREDICT_THE_ENDING":

                    AddTemplates(
                        (
                            "Mia planted a small sunflower seed in a pot. Every morning, she watered it and placed it near the sunny window. After many days, a tiny green shoot appeared.",
                            "What will most likely happen next?",
                            "The sunflower will continue growing.",
                            new[]
                            {
                        "The seed will turn into a toy.",
                        "The plant will disappear immediately.",
                        "The pot will begin to fly."
                            },
                            "The sunflower will grow taller and may produce a flower.",
                            null, null, null, null
                        ),
                        (
                            "Ravi heard a soft meowing sound outside his house. He opened the door and saw a little kitten sitting in the rain. The kitten looked cold and hungry.",
                            "What is Ravi most likely to do next?",
                            "He will help the kitten.",
                            new[]
                            {
                        "He will leave the kitten in the rain.",
                        "He will start playing football.",
                        "He will close his eyes and sleep."
                            },
                            "Ravi may bring the kitten inside and give it food.",
                            null, null, null, null
                        ),
                        (
                            "A dark cloud covered the bright sky. The wind began to blow, and leaves moved across the garden. Neha quickly collected the clothes hanging outside.",
                            "What is most likely to happen next?",
                            "It may start raining.",
                            new[]
                            {
                        "The sun will become a flower.",
                        "The wind will stop the clock.",
                        "The garden will turn into a classroom."
                            },
                            "Rain may begin, so Neha is protecting the clothes.",
                            null, null, null, null
                        ),
                        (
                            "Arun practiced riding his bicycle every afternoon. At first, he needed his father's help to balance. After several days, he could ride a little farther without support.",
                            "What will probably happen next?",
                            "Arun will become better at riding his bicycle.",
                            new[]
                            {
                        "Arun will forget how to walk.",
                        "His bicycle will become a boat.",
                        "He will stop learning forever."
                            },
                            "With more practice, Arun may ride confidently on his own.",
                            null, null, null, null
                        ),
                        (
                            "Sara baked cookies with her grandmother. They mixed the ingredients, shaped the dough, and placed the tray in the oven. Soon, a sweet smell filled the kitchen.",
                            "What is likely to happen next?",
                            "The cookies will finish baking.",
                            new[]
                            {
                        "The dough will become a glass.",
                        "The oven will fill with water.",
                        "The cookies will start singing."
                            },
                            "The cookies will be ready to cool and eat.",
                            null, null, null, null
                        )
                    );

                    break;

                // -------------------------------------------------
                // 432 - READ BETWEEN THE LINES
                // -------------------------------------------------
                case "READ_BETWEENTHE_LINE":

                    AddTemplates(
                        (
                            "When the teacher announced the spelling test, Aman looked at his notebook and began turning the pages quickly. He had not practiced the words at home.",
                            "What can you understand about Aman?",
                            "He is worried because he is not prepared.",
                            new[]
                            {
                        "He has already finished the test.",
                        "He wants to become a teacher.",
                        "He does not like reading any books."
                            },
                            null,
                            "Aman quickly searches his notebook after hearing about the test.",
                            null, null, null
                        ),
                        (
                            "Riya looked outside at the children playing. She held her new football close to her chest and smiled when her friends waved at her.",
                            "What does Riya probably want to do?",
                            "She wants to join her friends and play.",
                            new[]
                            {
                        "She wants to go to sleep.",
                        "She wants to hide her football forever.",
                        "She wants to study alone."
                            },
                            null,
                            "Her friends wave, and she smiles while holding a football.",
                            null, null, null
                        ),
                        (
                            "Grandfather put on his glasses, opened the newspaper, and moved his chair closer to the window. He smiled as he read the morning news.",
                            "What can you infer about Grandfather?",
                            "He enjoys reading the newspaper.",
                            new[]
                            {
                        "He is preparing to swim.",
                        "He is looking for his shoes.",
                        "He wants to paint the window."
                            },
                            null,
                            "He opens the newspaper and reads it with a smile.",
                            null, null, null
                        ),
                        (
                            "The classroom became quiet when the principal entered. The children quickly put away their toys and sat straight in their seats.",
                            "What does this tell us about the children?",
                            "They are showing respect and getting ready to listen.",
                            new[]
                            {
                        "They are getting ready to play outside.",
                        "They are waiting for lunch.",
                        "They have forgotten where they are."
                            },
                            null,
                            "The children become quiet and sit properly when the principal enters.",
                            null, null, null
                        ),
                        (
                            "Kabir carried an umbrella even though the sky was still bright. He looked at the grey clouds gathering far away.",
                            "Why did Kabir carry an umbrella?",
                            "He thought it might rain soon.",
                            new[]
                            {
                        "He wanted to use it as a toy.",
                        "He was going swimming.",
                        "He wanted to cover his school bag from the sun."
                            },
                            null,
                            "He notices grey clouds gathering in the distance.",
                            null, null, null
                        )
                    );

                    break;

                // -------------------------------------------------
                // 433 - FIND IMPLIED MEANING
                // -------------------------------------------------
                case "FIND_IMPLIED_MEANING":

                    AddTemplates(
                        (
                            "After running around the playground for an hour, Meera sat under a tree. She drank two glasses of water and wiped her forehead.",
                            "What does the story suggest about Meera?",
                            "She is tired and thirsty.",
                            new[]
                            {
                        "She is feeling cold.",
                        "She is getting ready to swim.",
                        "She has just woken up."
                            },
                            null,
                            null,
                            "She drank two glasses of water and wiped her forehead.",
                            "Think about how people feel after running for a long time.",
                            null
                        ),
                        (
                            "The little boy looked at the tall slide. He climbed one step, stopped, and held the railing tightly. His mother stood nearby and smiled at him.",
                            "How might the boy be feeling?",
                            "He may be nervous or afraid.",
                            new[]
                            {
                        "He is feeling sleepy.",
                        "He is very hungry.",
                        "He is feeling bored with drawing."
                            },
                            null,
                            null,
                            "He stopped and held the railing tightly.",
                            "His actions show that he may not feel completely comfortable.",
                            null
                        ),
                        (
                            "When the music began, Tara tapped her feet, clapped her hands, and moved around the room with a big smile.",
                            "What does Tara's behaviour suggest?",
                            "She is enjoying the music.",
                            new[]
                            {
                        "She is upset about something.",
                        "She wants everyone to be quiet.",
                        "She is trying to fall asleep."
                            },
                            null,
                            null,
                            "She tapped her feet and clapped her hands.",
                            "Think about how people behave when they enjoy a song.",
                            null
                        ),
                        (
                            "The puppy followed its owner from room to room. Whenever the owner sat down, the puppy rested its head on the owner's feet.",
                            "What does this behaviour suggest?",
                            "The puppy feels attached to its owner.",
                            new[]
                            {
                        "The puppy dislikes its owner.",
                        "The puppy wants to become a bird.",
                        "The puppy is searching for a classroom."
                            },
                            null,
                            null,
                            "The puppy follows its owner and rests near their feet.",
                            "Think about what this behaviour tells us about the puppy's feelings.",
                            null
                        ),
                        (
                            "Anaya saw a small plant bending in the hot sun. She brought a watering can and gently poured water near its roots.",
                            "What does Anaya's action suggest?",
                            "She cares about the plant.",
                            new[]
                            {
                        "She wants to damage the plant.",
                        "She is afraid of the garden.",
                        "She wants to hide the watering can."
                            },
                            null,
                            null,
                            "She gently gives water to the plant.",
                            "Her action shows concern for something that needs help.",
                            null
                        )
                    );

                    break;

                // -------------------------------------------------
                // 434 - IDENTIFY HIDDEN CLUES
                // -------------------------------------------------
                case "IDENTIFY_HIDDEN_CLUES":

                    AddTemplates(
                        (
                            "The garden was wet, small puddles covered the path, and drops of water hung from the leaves. Rohan picked up his umbrella before leaving home.",
                            "Which detail is the strongest clue that it rained?",
                            "Small puddles covered the path.",
                            new[]
                            {
                        "Rohan was leaving home.",
                        "The garden had many plants.",
                        "Rohan picked up his school bag."
                            },
                            null, null, null, null,
                            "Puddles form when rainwater collects on the ground."
                        ),
                        (
                            "A basket was empty, crumbs were scattered on the table, and a little dog was licking its mouth near the kitchen.",
                            "Which detail gives a clue that the dog may have eaten the food?",
                            "The dog was licking its mouth near the kitchen.",
                            new[]
                            {
                        "The basket was empty.",
                        "The table was made of wood.",
                        "The kitchen had a window."
                            },
                            null, null, null, null,
                            "The dog's behaviour suggests that it may have just eaten."
                        ),
                        (
                            "The school bell rang. Children closed their books, packed their bags, and stood near the classroom door.",
                            "Which detail tells us that the school day may be ending?",
                            "Children packed their bags.",
                            new[]
                            {
                        "The children had books.",
                        "The classroom had a door.",
                        "The children were standing."
                            },
                            null, null, null, null,
                            "Packing school bags is a clue that students may be preparing to leave."
                        ),
                        (
                            "A cake sat on the kitchen table. There were colourful candles on top, a birthday banner on the wall, and wrapped gifts nearby.",
                            "Which detail is a clue that someone may be celebrating a birthday?",
                            "Colourful candles were on the cake.",
                            new[]
                            {
                        "The kitchen had a table.",
                        "The cake was on a plate.",
                        "There was a wall in the room."
                            },
                            null, null, null, null,
                            "Birthday cakes often have candles as part of a birthday celebration."
                        ),
                        (
                            "A boy entered the house with muddy shoes. His trousers were wet, and he carried a broken umbrella.",
                            "Which detail suggests that the boy was outside in bad weather?",
                            "His trousers were wet.",
                            new[]
                            {
                        "He entered the house.",
                        "He was wearing shoes.",
                        "He carried something."
                            },
                            null, null, null, null,
                            "Wet clothes are a clue that he may have been outside in the rain."
                        )
                    );

                    break;

                default:

                    throw new ArgumentException(
                        $"Unsupported story inference question type: {questionType.Code}");
            }

            // -------------------------------------------------
            // VALIDATE TEMPLATES
            // -------------------------------------------------

            if (templates.Count == 0)
            {
                throw new InvalidOperationException(
                    $"No templates found for question type: {questionType.Code}");
            }

            // -------------------------------------------------
            // PREVENT REPEATING THE SAME TEMPLATE
            // -------------------------------------------------

            var availableTemplates = templates
                .Select((template, index) => new
                {
                    Template = template,
                    Index = index,
                    Key = $"{code}_{levelId}_{difficultyId}_{index}"
                })
                .Where(item => !usedGameCombinations.Contains(item.Key))
                .ToList();

            // If all templates have been used, reuse one rather than failing generation.
            var selectedTemplate = availableTemplates.Count > 0
                ? availableTemplates[Random.Shared.Next(availableTemplates.Count)]
                : templates
                    .Select((template, index) => new
                    {
                        Template = template,
                        Index = index,
                        Key = $"{code}_{levelId}_{difficultyId}_{index}"
                    })
                    .OrderBy(_ => Random.Shared.Next())
                    .First();

            usedGameCombinations.Add(selectedTemplate.Key);

            var selected = selectedTemplate.Template;

            // -------------------------------------------------
            // GENERATE ANSWER OPTIONS
            // -------------------------------------------------

            int optionCount = StoryInferenceDifficultyConfig.GetOptionCount(
                levelId,
                difficultyId);

            if (optionCount < 2)
            {
                throw new InvalidOperationException(
                    $"Invalid option count: {optionCount}. At least two options are required.");
            }

            if (selected.WrongAnswers.Length < optionCount - 1)
            {
                throw new InvalidOperationException(
                    $"Not enough wrong answers for question type {code}. " +
                    $"Required: {optionCount - 1}, Available: {selected.WrongAnswers.Length}.");
            }

            var wrongAnswers = selected.WrongAnswers
                .OrderBy(_ => Random.Shared.Next())
                .Take(optionCount - 1)
                .ToList();

            var options = wrongAnswers
                .Append(selected.CorrectAnswer)
                .OrderBy(_ => Random.Shared.Next())
                .ToList();

            // -------------------------------------------------
            // QUESTION DATA
            // Keep JSON names identical to frontend Payload properties.
            // -------------------------------------------------

            var questionData = new
            {
                QuestionKind = questionType.Code,
                Story = selected.Story,
                Question = selected.Question,
                Options = options,

                StoryEnding = selected.StoryEnding,
                Clue = selected.Clue,
                HighlightedText = selected.HighlightedText,
                ContextHint = selected.ContextHint,
                ClueExplanation = selected.ClueExplanation
            };

            // -------------------------------------------------
            // RETURN GENERATED QUESTION
            // -------------------------------------------------

            return new GeneratedQuestion
            {
                QuestionNumber = questionNumber,
                QuestionTypeId = questionType.QuestionTypeId,
                QuestionText = selected.Question,
                QuestionDataJson = JsonSerializer.Serialize(questionData),
                CorrectAnswer = selected.CorrectAnswer,
                Marks = 1
            };
        }


        private GeneratedQuestion GenerateTextEvidenceQuestion(int questionNumber,QuestionType questionType,int levelId,int difficultyId,HashSet<string>? usedGameCombinations = null)
        {
            var code = questionType.Code?.Trim().ToUpperInvariant();

            var templates = new List<(
                string Passage,
                string Question,
                string Statement,
                string CorrectAnswer,
                string[] WrongAnswers,
                string Evidence,
                string Explanation
            )>();

            switch (code)
            {
                case "FIND_EVIDENCE_IN_TEXT":
                    templates = new()
            {
                (
                    "Maya planted three sunflower seeds in a small pot. She watered the soil every morning. After several days, tiny green leaves appeared.",
                    "Which sentence shows that Maya took care of the seeds?",
                    "",
                    "She watered the soil every morning.",
                    new[] {
                        "Maya planted three sunflower seeds in a small pot.",
                        "After several days, tiny green leaves appeared.",
                        "The pot was small."
                    },
                    "She watered the soil every morning.",
                    "This sentence directly tells us how Maya cared for the seeds."
                ),
                (
                    "Ravi wanted to learn how to ride a bicycle. His father held the bicycle while Ravi practised. Soon, Ravi could ride a short distance without help.",
                    "Which sentence proves that Ravi was practising with help?",
                    "",
                    "His father held the bicycle while Ravi practised.",
                    new[] {
                        "Ravi wanted to learn how to ride a bicycle.",
                        "Soon, Ravi could ride a short distance without help.",
                        "Ravi had a bicycle."
                    },
                    "His father held the bicycle while Ravi practised.",
                    "The sentence explicitly says that his father helped him practise."
                ),
                (
                    "The school garden was full of colourful flowers. Bees visited the flowers during the day. The children watched the bees carefully from a safe distance.",
                    "Which sentence shows that the garden attracted bees?",
                    "",
                    "Bees visited the flowers during the day.",
                    new[] {
                        "The school garden was full of colourful flowers.",
                        "The children watched the bees carefully.",
                        "The children stayed at a safe distance."
                    },
                    "Bees visited the flowers during the day.",
                    "This sentence directly tells us that bees came to the flowers."
                ),
                (
                    "Anaya packed her raincoat before leaving home. Dark clouds covered the sky. On her way to school, rain began to fall.",
                    "Which sentence gives evidence that Anaya expected rainy weather?",
                    "",
                    "Anaya packed her raincoat before leaving home.",
                    new[] {
                        "Dark clouds covered the sky.",
                        "Rain began to fall on her way to school.",
                        "Anaya was going to school."
                    },
                    "Anaya packed her raincoat before leaving home.",
                    "Packing a raincoat suggests that Anaya was preparing for possible rain."
                )
            };
                    break;

                case "IDENTIFY_INCORRECT_INFO":
                    templates = new()
            {
                (
                    "Penguins are birds that cannot fly. They have wings that help them swim. Many penguins live in cold places. They eat fish and other small sea animals.",
                    "Which statement is incorrect according to the passage?",
                    "",
                    "Penguins can fly high in the sky.",
                    new[] {
                        "Penguins are birds.",
                        "Penguins use their wings to swim.",
                        "Penguins eat fish."
                    },
                    "Penguins are birds that cannot fly.",
                    "The passage clearly says that penguins cannot fly."
                ),
                (
                    "A butterfly begins life as an egg. The egg hatches into a caterpillar. The caterpillar changes into a pupa. An adult butterfly comes out of the pupa.",
                    "Which statement does not match the passage?",
                    "",
                    "A butterfly begins life as an adult.",
                    new[] {
                        "A butterfly begins life as an egg.",
                        "An egg hatches into a caterpillar.",
                        "An adult butterfly comes out of the pupa."
                    },
                    "A butterfly begins life as an egg.",
                    "The passage says the butterfly begins as an egg, not as an adult."
                ),
                (
                    "The Sun gives Earth light and heat. Plants need sunlight to grow. The Earth moves around the Sun. The Moon moves around the Earth.",
                    "Which statement is incorrect according to the passage?",
                    "",
                    "The Sun moves around the Moon.",
                    new[] {
                        "The Sun gives Earth light and heat.",
                        "Plants need sunlight to grow.",
                        "The Moon moves around the Earth."
                    },
                    "The Earth moves around the Sun. The Moon moves around the Earth.",
                    "The passage says that Earth moves around the Sun and the Moon moves around Earth."
                ),
                (
                    "A camel can live in dry desert areas. Its broad feet help it walk on sand. Camels have long eyelashes that help protect their eyes from blowing sand.",
                    "Which statement is not supported by the passage?",
                    "",
                    "A camel has narrow feet that sink easily into sand.",
                    new[] {
                        "Camels can live in deserts.",
                        "A camel has broad feet.",
                        "Long eyelashes help protect a camel's eyes."
                    },
                    "Its broad feet help it walk on sand.",
                    "The passage describes the camel's feet as broad, not narrow."
                )
            };
                    break;

                case "FIND_SUPPORTING_SENTENCES":
                    templates = new()
            {
                (
                    "Trees are important for our planet. They provide shade on sunny days. Their roots hold the soil in place. Trees also provide homes for many birds and insects.",
                    "Which sentence supports the idea that trees help prevent soil from moving away?",
                    "",
                    "Their roots hold the soil in place.",
                    new[] {
                        "Trees are important for our planet.",
                        "They provide shade on sunny days.",
                        "Trees also provide homes for many birds and insects."
                    },
                    "Their roots hold the soil in place.",
                    "This sentence supports the idea because tree roots help keep soil in place."
                ),
                (
                    "Exercise keeps our bodies active and strong. Walking, running and cycling are ways to exercise. Exercise can help our hearts stay healthy. Children should make time for active play.",
                    "Which sentence supports the idea that exercise is good for the heart?",
                    "",
                    "Exercise can help our hearts stay healthy.",
                    new[] {
                        "Walking, running and cycling are ways to exercise.",
                        "Children should make time for active play.",
                        "Exercise keeps our bodies active and strong."
                    },
                    "Exercise can help our hearts stay healthy.",
                    "This sentence directly connects exercise with a healthy heart."
                ),
                (
                    "Bees are useful insects. They visit flowers to collect nectar. As they move between flowers, they carry pollen. This helps many plants produce seeds.",
                    "Which sentence supports the idea that bees help plants reproduce?",
                    "",
                    "This helps many plants produce seeds.",
                    new[] {
                        "Bees are useful insects.",
                        "They visit flowers to collect nectar.",
                        "As they move between flowers, they carry pollen."
                    },
                    "As they move between flowers, they carry pollen. This helps many plants produce seeds.",
                    "The sentences explain how bees carry pollen and help plants produce seeds."
                ),
                (
                    "Reading books can teach us new things. Stories introduce us to different people and places. Reading also helps us learn new words. A quiet place can make reading easier.",
                    "Which sentence supports the idea that reading can improve vocabulary?",
                    "",
                    "Reading also helps us learn new words.",
                    new[] {
                        "Reading books can teach us new things.",
                        "Stories introduce us to different people and places.",
                        "A quiet place can make reading easier."
                    },
                    "Reading also helps us learn new words.",
                    "Learning new words is evidence that reading can improve vocabulary."
                )
            };
                    break;

                case "FACT_VERIFICATION":
                    templates = new()
            {
                (
                    "A frog begins life as an egg. The egg hatches into a tadpole. As it grows, the tadpole develops legs and becomes an adult frog.",
                    "How should this statement be classified using the passage?",
                    "A frog begins life as an egg.",
                    "Supported by the text",
                    new[] {
                        "Contradicted by the text",
                        "Not mentioned in the text",
                        "Partly supported by the text"
                    },
                    "A frog begins life as an egg.",
                    "The first sentence directly confirms the statement."
                ),
                (
                    "The library opens at nine o'clock in the morning. Children can borrow books using their library cards. The library closes at four o'clock in the afternoon.",
                    "How should this statement be classified using the passage?",
                    "The library closes at six o'clock in the evening.",
                    "Contradicted by the text",
                    new[] {
                        "Supported by the text",
                        "Not mentioned in the text",
                        "Partly supported by the text"
                    },
                    "The library closes at four o'clock in the afternoon.",
                    "The passage gives a closing time of four o'clock, not six o'clock."
                ),
                (
                    "Dolphins live in water and breathe air through a blowhole. They are mammals, not fish. Dolphins often live in groups called pods.",
                    "How should this statement be classified using the passage?",
                    "Dolphins live in groups called pods.",
                    "Supported by the text",
                    new[] {
                        "Contradicted by the text",
                        "Not mentioned in the text",
                        "Partly supported by the text"
                    },
                    "Dolphins often live in groups called pods.",
                    "The final sentence directly supports the statement."
                ),
                (
                    "Meera planted tomato seeds in her garden. She watered them regularly. After some weeks, small green plants appeared.",
                    "How should this statement be classified using the passage?",
                    "Meera used a red watering can.",
                    "Not mentioned in the text",
                    new[] {
                        "Supported by the text",
                        "Contradicted by the text",
                        "Partly supported by the text"
                    },
                    "She watered them regularly.",
                    "The passage mentions watering the seeds but does not say what colour the watering can was."
                )
            };
                    break;

                default:
                    throw new InvalidOperationException(
                        $"Unsupported text evidence question type: {questionType.Code}");
            }

            if (templates.Count == 0)
            {
                throw new InvalidOperationException(
                    $"No templates found for question type: {questionType.Code}");
            }

            var optionCount = code == "FACT_VERIFICATION"
                ? 4
                : TextEvidenceDifficultyConfig.GetOptionCount(levelId, difficultyId);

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

            var options = selected.WrongAnswers
                .Take(Math.Max(0, optionCount - 1))
                .Append(selected.CorrectAnswer)
                .OrderBy(_ => Random.Shared.Next())
                .ToList();

            var questionData = new
            {
                QuestionKind = code,
                Passage = selected.Passage,
                Question = selected.Question,
                Statement = selected.Statement,
                Options = options,
                Evidence = selected.Evidence,
                Explanation = selected.Explanation
            };

            return new GeneratedQuestion
            {
                QuestionNumber = questionNumber,
                QuestionTypeId = questionType.QuestionTypeId,
                QuestionText = selected.Question,
                QuestionDataJson = JsonSerializer.Serialize(questionData),
                CorrectAnswer = selected.CorrectAnswer,
                Marks = 1
            };
        }


        private GeneratedQuestion GenerateStorySequenceQuestion(int questionNumber,QuestionType questionType,int levelId,int difficultyId,HashSet<string>? usedGameCombinations = null)
        {
            var code = questionType.Code?.Trim().ToUpperInvariant();

            var templates = new List<(
                string Story,
                string[] Events,
                int MissingEventIndex,
                string CorrectAnswer,
                string[] WrongAnswers,
                string Explanation
            )>();

            switch (code)
            {
                case "ARRANGE_MIXED_UP_EVENTS":
                    templates = new()
            {
                (
                    "Riya planted a seed in a pot. She watered the soil. A small shoot appeared. The plant grew several leaves.",
                    new[]
                    {
                        "Riya planted a seed in a pot.",
                        "She watered the soil.",
                        "A small shoot appeared.",
                        "The plant grew several leaves."
                    },
                    -1,
                    "Riya planted a seed in a pot.|||She watered the soil.|||A small shoot appeared.|||The plant grew several leaves.",
                    Array.Empty<string>(),
                    "First Riya planted the seed, then watered it. A shoot appeared before the plant grew leaves."
                ),
                (
                    "Aarav woke up in the morning. He brushed his teeth. He ate breakfast. He went to school.",
                    new[]
                    {
                        "Aarav woke up in the morning.",
                        "He brushed his teeth.",
                        "He ate breakfast.",
                        "He went to school."
                    },
                    -1,
                    "Aarav woke up in the morning.|||He brushed his teeth.|||He ate breakfast.|||He went to school.",
                    Array.Empty<string>(),
                    "Aarav woke up first, got ready, ate breakfast and then went to school."
                ),
                (
                    "A caterpillar ate green leaves. It formed a chrysalis. A butterfly developed inside. A butterfly came out.",
                    new[]
                    {
                        "A caterpillar ate green leaves.",
                        "It formed a chrysalis.",
                        "A butterfly developed inside.",
                        "A butterfly came out."
                    },
                    -1,
                    "A caterpillar ate green leaves.|||It formed a chrysalis.|||A butterfly developed inside.|||A butterfly came out.",
                    Array.Empty<string>(),
                    "The caterpillar eats first, forms a chrysalis, changes inside it and finally emerges as a butterfly."
                ),
                (
                    "A family packed their picnic basket. They travelled to the park. They spread a blanket under a tree. They enjoyed their picnic.",
                    new[]
                    {
                        "A family packed their picnic basket.",
                        "They travelled to the park.",
                        "They spread a blanket under a tree.",
                        "They enjoyed their picnic."
                    },
                    -1,
                    "A family packed their picnic basket.|||They travelled to the park.|||They spread a blanket under a tree.|||They enjoyed their picnic.",
                    Array.Empty<string>(),
                    "The family packed before leaving, reached the park, prepared their picnic spot and then ate together."
                )
            };
                    break;

                case "IDENTIFY_MISSING_EVENTS":
                    templates = new()
            {
                (
                    "Mina made a paper boat. She folded the paper carefully. She placed the boat in a puddle. The boat floated on the water.",
                    new[]
                    {
                        "Mina made a paper boat.",
                        "She folded the paper carefully.",
                        "_____",
                        "The boat floated on the water."
                    },
                    2,
                    "She placed the boat in a puddle.",
                    new[]
                    {
                        "She painted a picture.",
                        "She put the paper in a cupboard.",
                        "She picked flowers from the garden."
                    },
                    "Mina had to place the paper boat in the puddle before it could float."
                ),
                (
                    "Kabir baked some cookies. He mixed the ingredients in a bowl. He shaped the cookie dough. The cookies baked in the oven.",
                    new[]
                    {
                        "Kabir baked some cookies.",
                        "He mixed the ingredients in a bowl.",
                        "_____",
                        "The cookies baked in the oven."
                    },
                    2,
                    "He shaped the cookie dough.",
                    new[]
                    {
                        "He watered the garden.",
                        "He washed his bicycle.",
                        "He read a storybook."
                    },
                    "After mixing the ingredients, Kabir shaped the dough before baking the cookies."
                ),
                (
                    "A little bird built a nest. It collected small twigs. It arranged the twigs into a nest. It laid eggs in the nest.",
                    new[]
                    {
                        "A little bird built a nest.",
                        "It collected small twigs.",
                        "_____",
                        "It laid eggs in the nest."
                    },
                    2,
                    "It arranged the twigs into a nest.",
                    new[]
                    {
                        "It swam across a river.",
                        "It ate a piece of bread.",
                        "It played with a ball."
                    },
                    "The bird arranged the twigs to make the nest before laying eggs in it."
                ),
                (
                    "Tara prepared to wash her hands. She turned on the tap. She rubbed her hands with soap. She rinsed and dried her hands.",
                    new[]
                    {
                        "Tara prepared to wash her hands.",
                        "She turned on the tap.",
                        "_____",
                        "She rinsed and dried her hands."
                    },
                    2,
                    "She rubbed her hands with soap.",
                    new[]
                    {
                        "She put on her shoes.",
                        "She closed the window.",
                        "She packed her school bag."
                    },
                    "After turning on the tap, Tara used soap before rinsing and drying her hands."
                )
            };
                    break;

                case "COMPLETE_THE_STORY_TIMELINE":
                    templates = new()
            {
                (
                    "Neha visited her grandmother. She travelled by bus. Her grandmother welcomed her. They made a cake together.",
                    new[]
                    {
                        "Neha travelled by bus.",
                        "Her grandmother welcomed her.",
                        "_____",
                        "They made a cake together."
                    },
                    2,
                    "Neha arrived at her grandmother's home.",
                    new[]
                    {
                        "Neha went swimming.",
                        "Neha bought a new bicycle.",
                        "Neha returned to school."
                    },
                    "Neha had to arrive at her grandmother's home before they could make a cake together."
                ),
                (
                    "A boy found a small puppy. He gave it some water. He took it to a safe place. He called a nearby animal helper.",
                    new[]
                    {
                        "A boy found a small puppy.",
                        "_____",
                        "He took it to a safe place.",
                        "He called a nearby animal helper."
                    },
                    1,
                    "He gave it some water.",
                    new[]
                    {
                        "He flew a kite.",
                        "He went to the market.",
                        "He planted a tree."
                    },
                    "After finding the puppy, the boy gave it water before taking it somewhere safe."
                ),
                (
                    "Sara wanted to send a letter. She wrote a letter. She put it inside an envelope. She posted the letter.",
                    new[]
                    {
                        "Sara wanted to send a letter.",
                        "She wrote a letter.",
                        "_____",
                        "She posted the letter."
                    },
                    2,
                    "She put it inside an envelope.",
                    new[]
                    {
                        "She made a sandwich.",
                        "She watered a plant.",
                        "She opened a storybook."
                    },
                    "Sara placed the written letter in an envelope before posting it."
                ),
                (
                    "The children planned a class garden. They prepared the soil. They planted flower seeds. They watered the garden.",
                    new[]
                    {
                        "The children planned a class garden.",
                        "They prepared the soil.",
                        "_____",
                        "They watered the garden."
                    },
                    2,
                    "They planted flower seeds.",
                    new[]
                    {
                        "They cleaned their shoes.",
                        "They played a board game.",
                        "They painted the classroom wall."
                    },
                    "The children planted seeds after preparing the soil and watered them afterwards."
                )
            };
                    break;

                default:
                    throw new InvalidOperationException(
                        $"Unsupported story sequence question type: {questionType.Code}");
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

            var events = selected.Events.ToList();

            // Only Arrange Mixed-Up Events should shuffle the event sequence.
            if (code == "ARRANGE_MIXED_UP_EVENTS")
            {
                events = events
                    .OrderBy(_ => Random.Shared.Next())
                    .ToList();
            }

            var optionCount = StorySequenceDifficultyConfig.GetOptionCount(
                levelId,
                difficultyId);

            var options = code == "ARRANGE_MIXED_UP_EVENTS"
                ? new List<string>()
                : selected.WrongAnswers
                    .Take(Math.Max(0, optionCount - 1))
                    .Append(selected.CorrectAnswer)
                    .OrderBy(_ => Random.Shared.Next())
                    .ToList();

            var question = code switch
            {
                "ARRANGE_MIXED_UP_EVENTS" =>
                    "Arrange the events in the correct order.",

                "IDENTIFY_MISSING_EVENTS" =>
                    "Which event is missing from the story?",

                "COMPLETE_THE_STORY_TIMELINE" =>
                    "Choose the event that completes the timeline.",

                _ => throw new InvalidOperationException(
                    $"Unsupported story sequence question type: {code}")
            };

            var questionData = new
            {
                QuestionKind = code,
                Story = selected.Story,
                Question = question,
                Events = events,
                Options = options,
                MissingEventIndex = selected.MissingEventIndex,
                Explanation = selected.Explanation
            };

            var correctAnswer = code == "ARRANGE_MIXED_UP_EVENTS"
                ? string.Join("|||", selected.Events)
                : selected.CorrectAnswer;

            return new GeneratedQuestion
            {
                QuestionNumber = questionNumber,
                QuestionTypeId = questionType.QuestionTypeId,
                QuestionText = question,
                QuestionDataJson = JsonSerializer.Serialize(questionData),
                CorrectAnswer = correctAnswer,
                Marks = 1
            };
        }

    }
}
