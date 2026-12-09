
using System.Text.Json;
using kids_app.Models;

namespace kids_app.Services.AI
{
    public class AiPromptBuilder
    {
        public string BuildPrompt(
            WorksheetTopics topic,
            WorksheetCategory category,
            QuestionType questionType,
            LearningLevel level,
            Difficulty difficulty,
            int questionCount)
        {
            string questionTypeInstructions =
                GetQuestionTypeInstructions(questionType);

            return $$"""
                You are an expert educational worksheet generator
                for children.

                Generate exactly {{questionCount}} unique questions.

                WORKSHEET DETAILS:

                Topic: {{topic.TopicName}}
                Category: {{category.categoryName}}
                Question Type: {{questionType.TypeName}}
                Question Type Code: {{questionType.Code}}
                Learning Level: {{level.LevelName}}
                Difficulty: {{difficulty.Name}}

                QUESTION GENERATION RULES:

                1. Generate exactly {{questionCount}} questions.
                2. Every question must follow the selected question type.
                3. Questions must match the selected learning level.
                4. Questions must match the selected difficulty.
                5. Use simple, child-friendly language.
                6. Generate original and meaningful questions.
                7. Do not repeat questions.
                8. Ensure every correct answer is accurate.
                9. Do not generate unrelated questions.
                10. Return valid JSON only.
                11. Do not include Markdown code fences.
                12. Do not include explanations outside JSON.

                QUESTION TYPE SPECIFIC INSTRUCTIONS:

                {{questionTypeInstructions}}

                REQUIRED JSON FORMAT:

                {
                    "questions": [
                        {
                            "questionText": "Question instruction or text",
                            "questionData": {
                                "instruction": "What the child should do"
                            },
                            "correctAnswer": "Correct answer",
                            "marks": 1
                        }
                    ]
                }

                IMPORTANT:

                - Return exactly {{questionCount}} questions.
                - Every question must contain questionText.
                - Every question must contain questionData as a JSON object.
                - Every question must contain correctAnswer as a string.
                - Every question must contain marks as a positive integer.
                - Follow the questionData structure specified for the selected type.
                """;
        }

        private static string GetQuestionTypeInstructions(
            QuestionType questionType)
        {
            string code = questionType.Code?.Trim().ToUpperInvariant()
                ?? string.Empty;

            switch (code)
            {
                case "IDENTIFY_ANIMAL_USING_THREE_WRITTEN_CLUES":
                case "IDENTIFY_ANIMAL_USING_THREE_WRITTEN_CLUES_IDENTI":

                    return """
                        Generate an animal identification activity using
                        exactly three written clues.

                        Each question must describe one animal using
                        exactly three different clues.

                        The child must identify the animal from the clues.

                        questionData must follow this exact structure:

                        {
                            "instruction": "Read the three clues and identify the animal.",
                            "clues": [
                                "I have a long trunk.",
                                "I have very big ears.",
                                "I am the largest land animal."
                            ]
                        }

                        correctAnswer must contain only the correct animal name.

                        Rules:
                        1. Generate exactly three clues for every question.
                        2. All three clues must describe the same animal.
                        3. Use simple, child-friendly language.
                        4. Do not mention the animal's name in the clues.
                        5. Make clues progressively helpful.
                        6. Avoid repeating the same animal across questions
                           in the same generation request.
                        7. Use animals appropriate for the selected learning level.
                        8. Adjust clue complexity according to the selected difficulty.
                        9. Do not generate multiple-choice options.
                        10. Return valid JSON only.
                        """;

                case "COMPLETE_MISSING_LETTERS_IN_ANIMAL_NAME":
                case "COMPLETE_MISSING_LETTERS_IN_ANIMAL_NAME_IDENTI":

                    return """
                        Generate an animal name spelling activity for children.

                        Each question must contain one animal name with
                        some letters replaced by underscores.

                        questionData must follow this exact structure:

                        {
                            "instruction": "Complete the missing letters to form the animal name.",
                            "wordWithMissingLetters": "EL_PH_NT",
                            "hint": "I am the largest land animal.",
                            "missingLetterCount": 3
                        }

                        correctAnswer must contain the complete animal name:
                        "ELEPHANT"

                        Rules:
                        1. Generate one animal name per question.
                        2. Replace some letters with underscores (_).
                        3. Keep at least one original letter visible.
                        4. Do not remove all letters from the word.
                        5. The number of underscores must match missingLetterCount.
                        6. The correctAnswer must be the complete animal name.
                        7. The hint must help children identify the animal.
                        8. Use different animal names across questions.
                        9. Use simple animal names for early learning levels.
                        10. Increase word length and spelling complexity
                            according to the selected learning level and difficulty.
                        11. Do not include the answer inside the hint.
                        12. Return valid JSON only.
                        """;

                case "COMPARE_ANIMALS":

                    return """
                        Generate an animal comparison activity for children.

                        Each question must contain exactly two different animals.

                        Children must compare the two animals using a simple
                        question about their similarities or differences.
                       
                        questionData must follow this exact structure:

                        {
                            "instruction": "Look at both animals and compare them.",
                            "animal1": "Elephant",
                            "animal2": "Giraffe",
                            "comparisonQuestion": "Which animal has a longer neck?"
                        }

                        correctAnswer must contain a clear and accurate answer
                        to the comparison question.

                        Example:
                        "Giraffe"

                        Rules:
                        1. Generate exactly two different animals.
                        2. Use familiar animals suitable for children.
                        3. Ask one clear comparison question.
                        4. Questions can compare size, height, body covering,
                           habitat, legs, food habits or other animal features.
                        5. Ensure the comparison question has a correct answer.
                        6. Do not ask subjective questions.
                        7. Avoid repeating the same animal pair in one generation.
                        8. Use simple language for early learning levels.
                        9. Increase comparison complexity according to
                           the selected learning level and difficulty.
                        10. Return valid JSON only.
                        """;

                case "CLASSIFY_ANIMALS_BY_FOOD_HABITS":

                    return """
                        Generate an animal food habits classification activity
                        for children.

                        Each question must contain exactly 5 different animal names.

                        Children must classify each animal into one of these
                        three categories:

                        - Herbivore: Eats plants.
                        - Carnivore: Eats other animals.
                        - Omnivore: Eats both plants and animals.

                        questionData must follow this exact structure:

                        {
                            "instruction": "Classify each animal according to what it eats.",
                            "animals": [
                                "Cow",
                                "Lion",
                                "Bear",
                                "Rabbit",
                                "Monkey"
                            ]
                        }

                        correctAnswer must be a JSON array encoded as a string.

                        Each answer must match the animal at the same index.

                        Example correctAnswer:
                        "[\"Herbivore\", \"Carnivore\", \"Omnivore\", \"Herbivore\", \"Omnivore\"]"

                        Rules:
                        1. Generate exactly 5 different animal names per question.
                        2. Use a suitable variety of animals.
                        3. Generate different animal combinations across questions.
                        4. Do not repeat the same animal within one question.
                        5. Use only the three allowed food habit categories.
                        6. Ensure every classification is scientifically accurate.
                        7. Avoid animals whose food habits are ambiguous
                           for the selected educational level.
                        8. Use simple, familiar animals for early levels.
                        9. Increase classification complexity according to
                           the selected learning level and difficulty.
                        10. The animals array and correctAnswer array must
                            contain exactly the same number of items.
                        11. Keep the answer order identical to the animal order.
                        12. Return valid JSON only.
                        """;

                case "CLASSIFY_ANIMALS_BY_BODY_COVERING":

                    return """
                        Generate an animal body covering classification activity
                        for young children.

                        Each question must contain exactly 5 different animals.

                        Children must identify what covers each animal's body.

                        Use only these body covering categories:
                        - Fur / Hair
                        - Feathers
                        - Scales
                        - Shell
                        - Smooth Skin

                        Do not generate multiple-choice questions.
                        Do not ask about only one animal.

                        questionData must follow this exact structure:

                        {
                            "instruction": "Identify what covers each animal's body.",
                            "animals": [
                                "Dog",
                                "Eagle",
                                "Snake",
                                "Turtle",
                                "Frog"
                            ]
                        }

                        correctAnswer must be a JSON array encoded as a string.
                        Answers must follow exactly the same order as the animals.

                        Example:
                        "[\"Fur / Hair\", \"Feathers\", \"Scales\", \"Shell\", \"Smooth Skin\"]"

                        Rules:
                        1. Generate exactly 5 different animal names.
                        2. Every animal must have the correct body covering.
                        3. Use simple, familiar animal names.
                        4. Do not repeat animals within one question.
                        5. Generate different combinations of animals across questions.
                        6. Return valid JSON only.
                        """;

                case "CLASSIFY_MULTI_CATEGORY_ANIMAL_CLASSIFICATION":

                    return """
                        Generate a multi-category animal classification table
                        activity for young children.

                        Each question must contain exactly 5 different animals.

                        Each animal must be classified using these four categories:

                        1. Animal Group: Mammal, Bird, Reptile, Amphibian, Fish
                        2. Habitat: Land, Water, Both Land and Water
                        3. Body Covering: Fur / Hair, Feathers, Scales, Smooth Skin, Shell
                        4. Food Habit: Herbivore, Carnivore, Omnivore

                        questionData must follow this exact structure:

                        {
                            "instruction": "Complete the classification table for each animal.",
                            "categories": [
                                "Animal Group",
                                "Habitat",
                                "Body Covering",
                                "Food Habit"
                            ],
                            "animals": [
                                "Dog",
                                "Eagle",
                                "Snake",
                                "Frog",
                                "Shark"
                            ]
                        }

                        correctAnswer must be a JSON array encoded as a string.

                        Each animal must have exactly four answers.
                        Answer order must match the category order.
                        Animal order must match the animals array.

                        Example:
                        "[[\"Mammal\", \"Land\", \"Fur / Hair\", \"Omnivore\"],
                          [\"Bird\", \"Land\", \"Feathers\", \"Carnivore\"],
                          [\"Reptile\", \"Land\", \"Scales\", \"Carnivore\"],
                          [\"Amphibian\", \"Both Land and Water\", \"Smooth Skin\", \"Carnivore\"],
                          [\"Fish\", \"Water\", \"Scales\", \"Carnivore\"]]"

                        Rules:
                        1. Generate exactly 5 different animals.
                        2. Provide correct classifications for all four categories.
                        3. Use familiar animals suitable for children.
                        4. Do not repeat animals in the same question.
                        5. Keep the same category order for every question.
                        6. Ensure correctAnswer contains exactly 5 rows
                           and exactly 4 answers in each row.
                        7. Ensure classifications are factually accurate.
                        8. Return valid JSON only.
                        """;

                case "CLASSIFY_ANIMALS_BY_HABITAT":
                    return """
                        Generate an animal habitat classification activity
                        for children.

                        Each question must contain exactly 5 different animals.

                        Children must identify the habitat of each animal.

                        Use only these habitat categories:
                        - Land
                        - Water
                        - Air
                        - Both Land and Water

                        questionData must follow this exact structure:

                        {
                            "instruction": "Choose the correct habitat for each animal.",
                            "animals": [
                                "Lion",
                                "Shark",
                                "Eagle",
                                "Frog",
                                "Elephant"
                            ]
                        }

                        correctAnswer must be a JSON array encoded as a string.

                        Each answer must correspond to the animal at the
                        same index in the animals array.

                        Example:
                        "[\"Land\", \"Water\", \"Air\", \"Both Land and Water\", \"Land\"]"

                        Rules:
                        1. Generate exactly 5 different animals.
                        2. Every animal must have the correct habitat.
                        3. Use only the four specified habitat categories.
                        4. Do not repeat animals within one question.
                        5. Generate different animal combinations across questions.
                        6. Use familiar animals for early learning levels.
                        7. Use more varied animals for higher learning levels.
                        8. Adjust animal choices and difficulty according to
                           the selected learning level and difficulty.
                        9. Keep animal names simple and child-friendly.
                        10. Ensure correctAnswer contains exactly 5 answers.
                        11. Return valid JSON only.
                        """;

                case "COMPLETE_THE_MISSING_ANIMAL_HOME":
                    return """
                        Generate an age-appropriate animal home matching question.

                        Requirements:
                        1. Generate exactly 5 familiar animals.
                        2. Each animal must have one well-known natural home.
                        3. Show the animal name and a sentence with its home missing.
                        4. Use one blank (____) for each missing home.
                        5. Keep sentences short and easy for children.
                        6. Do not repeat animals.
                        7. Ensure every answer is factually correct.

                        Return questionData in this exact structure:
                        {
                          "instruction": "Complete each sentence with the correct animal home.",
                          "items": [
                            {
                              "animal": "Bird",
                              "sentence": "A bird lives in a ____."
                            },
                            {
                              "animal": "Lion",
                              "sentence": "A lion lives in a ____."
                            },
                            {
                              "animal": "Rabbit",
                              "sentence": "A rabbit lives in a ____."
                            },
                            {
                              "animal": "Bee",
                              "sentence": "A bee lives in a ____."
                            },
                            {
                              "animal": "Dog",
                              "sentence": "A dog lives in a ____."
                            }
                          ]
                        }

                        Return correctAnswer as a JSON array of strings.
                        Answers must follow the exact same order as items.

                        Example:
                        ["Nest", "Den", "Burrow", "Hive", "Kennel"]
                        """;
                case "CORRECT_THE_INCORRECT_ANIMAL_AND_HOME_PAIR":
                    return """
                        Generate an age-appropriate animal home correction activity.

                        Requirements:
                        1. Generate exactly 5 animal and home pairs.
                        2. Include exactly 2 incorrect animal-home pairs and 3 correct pairs.
                        3. Use familiar animals and their commonly known homes.
                        4. Children must identify whether each pair is correct or incorrect.
                        5. For incorrect pairs, provide the correct home.
                        6. For correct pairs, repeat the given home as the correct answer.
                        7. Use simple words suitable for young children.
                        8. Do not repeat animals.
                        9. Ensure all correct homes are factually accurate.

                        Return questionData in this exact structure:
                        {
                          "instruction": "Look at each animal and its home. Find the incorrect pairs and correct them.",
                          "pairs": [
                            {
                              "animal": "Lion",
                              "givenHome": "Den"
                            },
                            {
                              "animal": "Bird",
                              "givenHome": "Water"
                            },
                            {
                              "animal": "Bee",
                              "givenHome": "Hive"
                            },
                            {
                               "animal": "Rabbit",
                               "givenHome": "Nest"
                             },
                             {
                               "animal": "Dog",
                               "givenHome": "Kennel"
                             }
                           ]
                         }

                         Return correctAnswer as a JSON array of objects.
                         Each object must contain:
                         - status: "Correct" or "Incorrect"
                         - correctHome: the actual correct home

                         Follow the exact same order as pairs.

                         Example:
                         [
                           {"status":"Correct","correctHome":"Den"},
                           {"status":"Incorrect","correctHome":"Nest"},
                           {"status":"Correct","correctHome":"Hive"},
                            {"status":"Incorrect","correctHome":"Burrow"},
                            {"status":"Correct","correctHome":"Kennel"}
                            ]
                        """;

                case "SELECT_THE_CORRECT_HOME_FROM_MULTIPLE_CHOICES":
                    return """
                            Generate an age-appropriate multiple-choice animal home worksheet.

                            Requirements:
                            1. Generate exactly 5 familiar animals.
                            2. Each animal must have one correct, commonly known home.
                            3. Give exactly 4 options for each animal.
                            4. Include exactly one correct option.
                            5. Make the other 3 options incorrect but reasonable animal homes.
                            6. Do not repeat options within the same question.
                            7. Keep animal names and home names simple.
                            8. Do not repeat animals.
                            9. Shuffle the correct option position so it is not always first.
                            10. Ensure all answers are factually correct.

                            Return questionData in this exact structure:
                            {
                              "instruction": "Choose the correct home for each animal.",
                              "items": [
                                {
                                  "animal": "Bird",
                                  "options": ["Nest", "Den", "Hive", "Burrow"]
                                },
                                {
                                  "animal": "Lion",
                                  "options": ["Kennel", "Den", "Nest", "Stable"]
                                },
                                {
                                  "animal": "Bee",
                                  "options": ["Burrow", "Pond", "Hive", "Kennel"]
                                },
                                {
                                  "animal": "Rabbit",
                                  "options": ["Nest", "Burrow", "Stable", "Hive"]
                                },
                                {
                                  "animal": "Dog",
                                  "options": ["Den", "Pond", "Kennel", "Nest"]
                                }
                              ]
                            }

                            Return correctAnswer as a JSON array of strings.
                            Each answer must match the correct option for the corresponding item.
                            Keep the exact same order as items.

                            Example:
                            ["Nest", "Den", "Hive", "Burrow", "Kennel"]
                            """;
                case "SOLVE_ANIMAL_HOME_RIDDLES":
                    return """
                        Generate an age-appropriate animal home riddle for children.

                        Requirements:
                        1. Generate one animal home riddle per question.
                        2. Give exactly 3 short and clear clues.
                        3. The clues must describe one familiar animal home.
                        4. The answer must be one animal home, such as Nest, Den,
                           Hive, Burrow, Kennel, Stable or Pond.
                        5. Make sure all clues lead to only one correct answer.
                        6. Do not mention the answer directly in the clues.
                        7. Use simple language suitable for the selected learning level.
                        8. Adjust clue complexity according to the selected difficulty.

                        Return questionData in this exact structure:
                        {
                          "instruction": "Read all three clues and write the correct animal home.",
                          "clues": [
                            "I am made by birds using small sticks.",
                            "I can be found on a tree.",
                            "Birds lay their eggs inside me."
                          ],
                          "riddleQuestion": "Which animal home am I?"
                        }

                        correctAnswer must contain only the correct animal home.
                        Example:
                        "Nest"

                        Return valid JSON only.
                        """;
                case "IDENTIFY_VEGETABLES_USING_WRITTEN_CLUES":
                    return """
                        Generate a vegetable identification activity using written clues
                        for young children.

                        Each generated question must describe exactly one vegetable
                        using exactly three written clues.

                        The child must identify the vegetable from the clues.

                        questionData must follow this exact structure:

                        {
                            "instruction": "Read the three clues and identify the vegetable.",
                            "clues": [
                                "I am orange in colour.",
                                "I grow under the ground.",
                                "Rabbits like to eat me."
                            ]
                        }

                        correctAnswer must contain only the correct vegetable name.

                        Example:
                        "Carrot"

                        Rules:
                        1. Generate exactly three clues for every question.
                        2. All three clues must describe the same vegetable.
                        3. Do not mention the vegetable name directly in the clues.
                        4. Use simple, child-friendly language.
                        5. Make clues progressively helpful.
                        6. Use familiar vegetables suitable for the selected learning level.
                        7. Avoid repeating the same vegetable across questions
                           in the same generation request.
                        8. Ensure all clues lead to one clear answer.
                        9. Adjust clue complexity according to the selected difficulty.
                        10. Do not generate multiple-choice options.
                        11. Return valid JSON only.
                        """;
                case "COMPLETE_MISSING_LETTERS_VEGES_NAME":
                    return """
                        Generate a vegetable name spelling activity for young children.

                        Each question must contain one vegetable name with some letters
                        replaced by underscores.

                        questionData must follow this exact structure:

                        {
                            "instruction": "Complete the missing letters to form the vegetable name.",
                            "wordWithMissingLetters": "C_RR_T",
                            "hint": "I am orange and grow under the ground.",
                            "missingLetterCount": 2
                        }

                        correctAnswer must contain only the complete vegetable name.

                        Example:
                        "CARROT"

                        Rules:
                        1. Generate exactly one vegetable name per question.
                        2. Replace some letters with underscores (_).
                        3. Keep at least one original letter visible.
                        4. Do not remove all letters from the word.
                        5. The number of underscores must match missingLetterCount.
                        6. The correctAnswer must contain the complete vegetable name.
                        7. The hint must help children identify the vegetable.
                        8. Do not reveal the complete answer in the hint.
                        9. Use different vegetable names across questions.
                        10. Use simple vegetable names for early learning levels.
                        11. Increase word length and spelling complexity according to
                            the selected learning level and difficulty.
                        12. Return valid JSON only.
                        """;

                case "CLASSIFY_VEGES_BY_EDIBLE_PARTS":
                    return """
                        Generate vegetable classification questions
                        for young children.

                        Each question must contain exactly 5 different vegetables.

                        Children must classify each vegetable according to
                        the plant part that we eat.

                        Use only these categories:
                        - Root
                        - Stem
                        - Leaf
                        - Flower
                        - Fruit
                        - Seed
                        - Bulb
                        - Tuber

                        questionData must follow this exact structure:

                        {
                            "instruction": "Choose the correct plant part for each vegetable.",
                            "categories": [
                                "Root",
                                "Stem",
                                "Leaf",
                                "Flower",
                                "Fruit",
                                "Seed",
                                "Bulb",
                                "Tuber"
                            ],
                            "vegetables": [
                                "Carrot",
                                "Spinach",
                                "Celery",
                                "Cauliflower",
                                "Tomato"
                            ]
                        }

                        correctAnswer must be a JSON array encoded as a string.

                        Example:
                        "[\"Root\", \"Leaf\", \"Stem\", \"Flower\", \"Fruit\"]"

                        Rules:
                        1. Generate exactly 5 different vegetables per question.
                        2. Every vegetable must have the correct classification.
                        3. Do not repeat vegetables within one question.
                        4. Use different vegetable combinations across questions.
                        5. Use familiar vegetables suitable for children.
                        6. Ensure all classifications are scientifically accurate.
                        7. The vegetables array and correctAnswer array
                           must contain exactly 5 items.
                        8. The answer order must match the vegetables array exactly.
                        9. Use simple language for early learning levels.
                        10. Adjust vegetable choices and difficulty according
                            to the selected learning level and difficulty.
                        11. Return valid JSON only.
                        """;

                case "DECODE_JUMBLED_VEGES_NAME":
                    return """
                        Generate a vegetable name unscrambling activity for children.

                        Each question must contain one vegetable name with its letters
                        arranged in the wrong order.

                        Children must rearrange the letters to identify the correct vegetable.

                        questionData must follow this exact structure:

                        {
                            "instruction": "Unscramble the letters to find the vegetable name.",
                            "jumbledLetters": "TROCAR",
                            "hint": "I am orange and grow under the ground."
                        }

                        correctAnswer must contain only the correctly arranged vegetable name.

                        Example:
                        "CARROT"

                        Rules:
                        1. Generate exactly one jumbled vegetable name per question.
                        2. Every jumbled word must contain exactly the same letters
                           as its correct vegetable name.
                        3. Do not add or remove letters.
                        4. Keep all letters uppercase.
                        5. Do not show the correct word directly in the question.
                        6. Provide one simple and helpful hint.
                        7. Do not reveal the complete answer in the hint.
                        8. Use different vegetable names across questions.
                        9. Use familiar vegetable names for early learning levels.
                        10. Increase word length and complexity according to
                            the selected learning level and difficulty.
                        11. Ensure every correctAnswer matches its jumbledLetters.
                        12. Return valid JSON only.
                        """;

                case "IDENTIFY_FLOWERS_USING_FEATURES":
                    return """
                    Generate a flower identification activity for young children.

                    Each question must describe exactly one flower using its
                    appearance and other identifying features.

                    The child must identify the flower from the given features.

                    questionData must follow this exact structure:

                    {
                        "instruction": "Read the features and identify the flower.",
                        "features": [
                            "I am usually red.",
                            "I have many soft petals.",
                            "I am often given as a gift."
                        ]
                    }

                    correctAnswer must contain only the correct flower name.

                    Example:
                    "Rose"

                    Rules:
                    1. Generate exactly three features for every question.
                    2. All features must describe the same flower.
                    3. Do not mention the flower name directly in the features.
                    4. Use familiar flowers suitable for children.
                    5. Use different flowers across questions.
                    6. Ensure all features are factually accurate.
                    7. Make the features progressively helpful.
                    8. Avoid clues that could identify multiple flowers equally well.
                    9. Use simple language for early learning levels.
                    10. Adjust feature complexity according to the selected
                        learning level and difficulty.
                    11. Do not generate multiple-choice options.
                    12. Return valid JSON only.
                    """;

                case "IDENTIFY_TREES_FROM_THEIR_LEAF_DES":
                    return """
                    Generate a tree identification activity using leaf descriptions
                    for young children.

                    Each question must describe exactly one tree using three
                    characteristics of its leaves.

                    Children must identify the tree from its leaf descriptions.

                    questionData must follow this exact structure:

                    {
                        "instruction": "Read the leaf descriptions and identify the tree.",
                        "features": [
                            "My leaves are broad and flat.",
                            "My leaves have pointed lobes.",
                            "My leaves change colour in autumn."
                        ]
                    }

                    correctAnswer must contain only the correct tree name.

                    Example:
                    "Oak"

                    Rules:
                    1. Generate exactly three leaf characteristics per question.
                    2. All three characteristics must describe the same tree.
                    3. Focus on leaf shape, size, arrangement, colour or other
                       identifiable leaf characteristics.
                    4. Do not mention the tree name directly in the descriptions.
                    5. Use familiar trees suitable for children.
                    6. Use different tree names across questions.
                    7. Ensure all descriptions are botanically accurate.
                    8. Avoid descriptions that could equally identify several trees.
                    9. Use simple language for early learning levels.
                    10. Increase description complexity according to the selected
                        learning level and difficulty.
                    11. Do not generate multiple-choice options.
                    12. Return valid JSON only.
                    """;

                case "COMPLETE_MISSING_FLOWER_AND_TREE_NAME":
                    return """
                    Generate a flower and tree name spelling activity for children.

                    Each question must contain one flower or tree name with
                    some letters replaced by underscores.

                    Children must complete the missing letters to identify
                    the correct flower or tree.

                    questionData must follow this exact structure:

                    {
                        "instruction": "Complete the missing letters to form the flower or tree name.",
                        "wordWithMissingLetters": "R_SE",
                        "hint": "I am a beautiful flower with a lovely fragrance.",
                        "plantType": "Flower",
                        "missingLetterCount": 1
                    }

                    correctAnswer must contain only the complete flower or tree name.

                    Example:
                    "ROSE"

                    Rules:
                    1. Generate exactly one flower or tree name per question.
                    2. Use either a flower name or a tree name.
                    3. Replace some letters with underscores (_).
                    4. Keep at least one original letter visible.
                    5. Do not remove all letters from the word.
                    6. The number of underscores must match missingLetterCount.
                    7. The correctAnswer must contain the complete plant name.
                    8. The hint must describe the flower or tree.
                    9. Do not reveal the complete answer in the hint.
                    10. Use different plant names across questions.
                    11. Use familiar names for early learning levels.
                    12. Increase word length and spelling complexity according
                        to the selected learning level and difficulty.
                    13. Return valid JSON only.
                    """;

                case "CLASSIFY_PLANTS_THEIR_CHAR":
                    return """
                        Generate a plant classification activity for young children.

                        Each question must contain exactly 5 different plants.

                        Children must classify each plant according to its growth habit.

                        Use only these five categories:
                        - Tree
                        - Shrub
                        - Herb
                        - Climber
                        - Creeper

                        questionData must follow this exact structure:

                        {
                            "instruction": "Classify each plant according to its growth habit.",
                            "categories": [
                                "Tree",
                                "Shrub",
                                "Herb",
                                "Climber",
                                "Creeper"
                            ],
                            "plants": [
                                "Neem",
                                "Rose",
                                "Mint",
                                "Grapevine",
                                "Pumpkin"
                            ]
                        }

                        correctAnswer must be a JSON array encoded as a string.

                        Example:
                        "[\"Tree\", \"Shrub\", \"Herb\", \"Climber\", \"Creeper\"]"

                        Rules:
                        1. Generate exactly 5 different plants per question.
                        2. Every plant must have the correct growth habit.
                        3. Do not repeat plants within one question.
                        4. Generate different plant combinations across questions.
                        5. Use familiar plants suitable for children.
                        6. Use these classification examples:
                           Neem = Tree
                           Mango = Tree
                           Rose = Shrub
                           Hibiscus = Shrub
                           Mint = Herb
                           Coriander = Herb
                           Grapevine = Climber
                           Pea Plant = Climber
                           Pumpkin = Creeper
                           Watermelon = Creeper
                        7. Avoid plants whose growth habit is ambiguous.
                        8. Keep the same category order in every question.
                        9. The plants array and correctAnswer array must
                           contain exactly 5 items.
                        10. The answer order must match the plants array exactly.
                        11. Adjust plant choices and complexity according to
                            the selected learning level and difficulty.
                        12. Return valid JSON only.
                        """;
                case "CLASSIFY_NATURAL_MAN_MADE_RESOURCES":
                    return """
                    Generate a worksheet question about classifying natural and man-made resources.

                    QUESTION DATA RULES:
                    - Provide a short, child-friendly instruction.
                    - Include exactly 6 resources in the "resources" array.
                    - Use a mixture of natural and man-made resources.
                    - Use familiar examples suitable for the selected learning level.
                    - Do not repeat resources within the same question.
                    - Keep resource names simple and easy to understand.

                    QUESTION DATA FORMAT:
                    {
                      "instruction": "Classify each resource as Natural or Man-Made.",
                      "categories": ["Natural", "Man-Made"],
                      "resources": [
                        "Sunlight",
                        "Chair",
                        "Water",
                        "Plastic Bottle",
                        "Wood",
                        "Car"
                      ]
                    }

                    CORRECT ANSWER RULES:
                    - Return a JSON array of strings.
                    - Answers must follow the exact same order as the resources.
                    - Use only "Natural" or "Man-Made".
                    - Natural resources occur in nature.
                    - Man-made resources are created by humans.

                    CORRECT ANSWER EXAMPLE:
                    ["Natural", "Man-Made", "Natural", "Man-Made", "Natural", "Man-Made"]

                    IMPORTANT:
                    - Return valid JSON only.
                    - Do not include explanations outside the JSON.
                    - Follow the overall question count, learning level and difficulty provided in the main prompt.
                    """;


                case "IDENTIFY_RENEWABLE_NON_RENEWABLE_RESOURCES":
                    return """
                        Generate a worksheet question about identifying renewable and non-renewable resources.

                        QUESTION DATA RULES:
                        - Provide a short, child-friendly instruction.
                        - Include exactly 6 resources.
                        - Include a mixture of renewable and non-renewable resources.
                        - Use familiar examples suitable for the selected learning level.
                        - Do not repeat resources.
                        - Keep names simple and understandable.

                        QUESTION DATA FORMAT:
                        {
                          "instruction": "Identify whether each resource is Renewable or Non-Renewable.",
                          "categories": ["Renewable", "Non-Renewable"],
                          "resources": [
                            "Sunlight",
                            "Coal",
                            "Wind",
                            "Petroleum",
                            "Water",
                            "Natural Gas"
                          ]
                        }

                        CORRECT ANSWER RULES:
                        - Return a JSON array of strings.
                        - Answers must follow the exact same order as resources.
                        - Use only "Renewable" or "Non-Renewable".
                        - Renewable resources can be naturally replenished.
                        - Non-renewable resources are limited and take a very long time to form.

                        CORRECT ANSWER EXAMPLE:
                        ["Renewable", "Non-Renewable", "Renewable", "Non-Renewable", "Renewable", "Non-Renewable"]

                        IMPORTANT:
                        - Return valid JSON only.
                        - Do not include explanations outside the JSON.
                        - Follow the overall question count, learning level and difficulty provided in the main prompt.
                        """;

                case "SELECT_SUITABLE_ACTION_SOLVE_ENV_PROB":
                    return """
                        Generate a worksheet question about choosing suitable actions to solve environmental problems.

                        QUESTION DATA RULES:
                        - Provide a short, child-friendly instruction.
                        - Include exactly 5 environmental situations.
                        - Each situation must describe one simple environmental problem.
                        - Provide exactly 3 action options for each situation.
                        - Only one option must be the best suitable action.
                        - Make incorrect options clearly unsuitable but child-friendly.
                        - Use familiar real-life situations suitable for the selected learning level.
                        - Do not repeat situations.

                        QUESTION DATA FORMAT:
                        {
                          "instruction": "Choose the best action to solve each environmental problem.",
                          "situations": [
                            {
                              "problem": "There is litter on the playground.",
                              "options": [
                                "Put the litter in a dustbin",
                                "Throw more litter",
                                "Leave it on the ground"
                              ]
                            }
                          ]
                        }

                        CORRECT ANSWER RULES:
                        - Return a JSON array of strings.
                        - Include exactly one correct answer for each situation.
                        - Answers must follow the exact same order as situations.
                        - Each answer must exactly match one option from its situation.
                        - Select the most suitable action, not multiple possible actions.

                        CORRECT ANSWER EXAMPLE:
                        ["Put the litter in a dustbin"]

                        IMPORTANT:
                        - Return valid JSON only.
                        - Do not include explanations outside the JSON.
                        - Follow the overall question count, learning level and difficulty provided in the main prompt.
                        """;


                case "COMPLETE_ENV_CONSERVATION_WORKSHEET":
                    return """
        Generate a child-friendly environmental conservation worksheet.

        IMPORTANT:
        You are generating multiple independent worksheet questions.
        Every question MUST contain its own complete and different activity.
        Never return only the instruction object.

        QUESTION DATA RULES:

        1. Every question must contain exactly 5 fill-in-the-blank sentences.
        2. Every question must contain its own wordBank with exactly 5 words.
        3. Each sentence must have exactly one missing word represented by ______.
        4. Every wordBank word must be used exactly once.
        5. Every sentence must have a meaningful environmental conservation context.
        6. Use topics such as:
           - Saving water
           - Saving electricity
           - Planting trees
           - Recycling waste
           - Reusing materials
           - Protecting animals
           - Reducing plastic
           - Keeping surroundings clean
           - Protecting forests
           - Preventing pollution
        7. Generate different sentences in every question.
        8. Generate different word combinations in every question.
        9. Do not reuse the same set of sentences from another question.
        10. Do not reuse the same wordBank combination from another question.
        11. Do not return questionData containing only instruction.
        12. Do not return empty sentences or wordBank arrays.
        13. Keep language suitable for the selected learning level.
        14. Adjust vocabulary and sentence complexity according to difficulty.

        REQUIRED QUESTION DATA FORMAT:

        {
          "instruction": "Complete each sentence using a word from the word bank.",
          "wordBank": [
            "rainwater",
            "recycle",
            "electricity",
            "trees",
            "dustbin"
          ],
          "sentences": [
            "We should collect ______ to water our plants.",
            "We should ______ paper instead of throwing it away.",
            "Switch off lights to save ______.",
            "Birds build nests in ______.",
            "Put waste into a ______."
          ]
        }

        UNIQUENESS REQUIREMENTS:

        For every question in the same response:

        - Use different sentence wording.
        - Use different environmental situations.
        - Use a different combination of correct words.
        - Do not simply change the wordBank order.
        - Do not copy the example above.
        - Do not repeat any sentence from another question.
        - The actual sentences and wordBank must be different,
          not just the instruction.

        CORRECT ANSWER RULES:

        1. Return a JSON array containing exactly 5 strings.
        2. Answers must follow the exact same order as sentences.
        3. Each answer must correctly complete its corresponding sentence.
        4. Every answer must appear in that question's wordBank.
        5. Every wordBank word must be used exactly once.
        6. Do not include explanations in correctAnswer.

        CORRECT ANSWER EXAMPLE:

        ["rainwater", "recycle", "electricity", "trees", "dustbin"]

        FINAL VALIDATION BEFORE RETURNING:

        - Every question has questionText.
        - Every question has questionData.
        - questionData has instruction.
        - questionData has exactly 5 sentences.
        - questionData has exactly 5 wordBank words.
        - correctAnswer has exactly 5 answers.
        - No two questions have identical sentences.
        - No two questions have identical questionData.
        - All answers match their sentences and wordBank.

        Return valid JSON only.
        """;

                case "IDENTIFY_INTERNAL_ORGANS_FROM_THEIR_FUNC":
                    return """
                        Generate a child-friendly worksheet about identifying internal human organs from their functions.

                        QUESTION DATA RULES:
                        - Provide a short instruction.
                        - Include exactly 5 organ-function clues.
                        - Each clue must describe the function of one internal organ.
                        - Use familiar organs such as heart, lungs, brain, stomach and kidneys.
                        - Do not mention the organ name directly in its clue.
                        - Keep descriptions scientifically correct and suitable for the selected learning level.
                        - Avoid repeating organs.

                        QUESTION DATA FORMAT:
                        {
                          "instruction": "Read each function and identify the internal organ.",
                          "clues": [
                            "Pumps blood throughout the body.",
                            "Help us breathe by taking in oxygen.",
                            "Controls our thoughts, memory and actions.",
                            "Helps digest the food we eat.",
                            "Filter waste from the blood and produce urine."
                          ]
                        }

                        CORRECT ANSWER RULES:
                        - Return a JSON array of exactly 5 strings.
                        - Answers must follow the same order as clues.
                        - Use only the correct organ names.
                        - Keep organ names simple and consistent.

                        CORRECT ANSWER EXAMPLE:
                        ["Heart", "Lungs", "Brain", "Stomach", "Kidneys"]

                        IMPORTANT:
                        - Return valid JSON only.
                        - Do not include explanations outside the JSON.
                        - Follow the overall question count, learning level and difficulty provided in the main prompt.
                        """;

                case "COMPLETE_MISSING_ORGAN_IN_BODY_SYSTEM":
                    return """
                        Generate a child-friendly worksheet about completing missing organs in human body systems.

                        QUESTION DATA RULES:
                        - Provide a short instruction.
                        - Include exactly 5 questions.
                        - Each question must describe a body system with one missing organ.
                        - Use familiar body systems such as digestive, respiratory, circulatory, nervous and urinary systems.
                        - Include exactly one blank in each question.
                        - Give a helpful word bank containing the 5 correct organ names.
                        - Shuffle the word bank so answers are not in question order.
                        - Use scientifically correct organ-system relationships.
                        - Keep sentences simple and suitable for the selected learning level.

                        QUESTION DATA FORMAT:
                        {
                          "instruction": "Complete each body system using the correct organ from the word bank.",
                          "wordBank": ["Heart", "Brain", "Lungs", "Stomach", "Kidneys"],
                          "questions": [
                            {
                              "system": "Respiratory System",
                              "description": "The ______ help us breathe."
                            },
                            {
                              "system": "Circulatory System",
                              "description": "The ______ pumps blood throughout the body."
                            },
                            {
                              "system": "Digestive System",
                              "description": "The ______ helps digest food."
                            },
                            {
                              "system": "Nervous System",
                              "description": "The ______ controls the body's activities."
                            },
                            {
                              "system": "Urinary System",
                              "description": "The ______ filter waste from the blood."
                            }
                          ]
                        }

                        CORRECT ANSWER RULES:
                        - Return a JSON array of exactly 5 strings.
                        - Answers must follow the same order as questions.
                        - Each answer must exactly match one word in the word bank.
                        - Do not repeat answers.
                        - Use the correct organ for each body system.

                        CORRECT ANSWER EXAMPLE:
                        ["Lungs", "Heart", "Stomach", "Brain", "Kidneys"]

                        IMPORTANT:
                        - Return valid JSON only.
                        - Do not include explanations outside the JSON.
                        - Follow the overall question count, learning level and difficulty provided in the main prompt.
                        """;

    //            case "SOLVE_ORGAN_FUNC_BASED_QUE":
    //                return """
    //Generate a child-friendly worksheet containing questions about the functions of internal human organs.
                        
    //                    QUESTION DATA RULES:
    //                    - Provide a short instruction.
    //                    - Include exactly 5 questions.
    //                    - Each question must describe a simple real-life situation or ask about an organ function.
    //                    - Each question must have exactly 3 answer options.
    //                    - Only one option must be scientifically correct.
    //                    - Use familiar internal organs such as the heart, lungs, brain, stomach and kidneys.
    //                    - Avoid repeating the same organ in multiple questions.
    //                    - Keep questions and options short and suitable for the selected learning level.
                        
    //                    QUESTION DATA FORMAT:
    //                    {
    //                      "instruction": "Read each question and select the correct answer.",
    //                      "questions": [
    //                        {
    //                          "question": "Which organ pumps blood throughout the body?",
    //                          "options": ["Heart", "Stomach", "Lungs"]
    //                        },
    //                        {
    //                          "question": "Which organs help us breathe?",
    //                          "options": ["Kidneys", "Lungs", "Brain"]
    //                        }
    //                      ]
    //                    }
                        
    //                    CORRECT ANSWER RULES:
    //                    - Return a JSON array of exactly 5 strings.
    //                    - Answers must follow the same order as questions.
    //                    - Each answer must exactly match one option from its question.
    //                    - Only one answer is correct for each question.
    //                    - Ensure all answers are scientifically accurate.
                        
    //                    CORRECT ANSWER EXAMPLE:
    //                    ["Heart", "Lungs"]
                        
    //                    IMPORTANT:
    //                    - Return valid JSON only.
    //                    - Do not include explanations outside the JSON.
    //                    - Follow the overall question count, learning level and difficulty provided in the main prompt.
    //                    """;

                case "FIND_INCORRECT_BODY_PART_FUNC_RELATIONSHIPS":
                    return """
                        Create a body-part and function relationship activity.

                        QUESTION DATA RULES:
                        1. Generate exactly 5 body-part and function pairs.
                        2. Each pair must contain:
                           - bodyPart: name of a body part or internal organ.
                           - function: a short description of its function.
                        3. Include a mixture of correct and incorrect relationships.
                        4. Use exactly 2 or 3 correct relationships and the remaining incorrect relationships.
                        5. Use simple, scientifically accurate facts suitable for children.
                        6. Do not make the incorrect relationships confusing or ambiguous.
                        7. Do not reveal whether a relationship is correct inside the question data.

                        QUESTION DATA JSON FORMAT:
                        {
                          "instruction": "Read each body part and its function. Choose Correct or Incorrect.",
                          "pairs": [
                            {
                              "bodyPart": "Heart",
                              "function": "Pumps blood around the body."
                            },
                            {
                              "bodyPart": "Lungs",
                              "function": "Help us digest food."
                            },
                            {
                              "bodyPart": "Brain",
                              "function": "Controls and coordinates the body."
                            },
                            {
                              "bodyPart": "Stomach",
                              "function": "Pumps blood around the body."
                            },
                            {
                              "bodyPart": "Kidneys",
                              "function": "Help filter waste from the blood."
                            }
                          ]
                        }

                        CORRECT ANSWER RULES:
                        1. Return exactly 5 answers.
                        2. Each answer must be either "Correct" or "Incorrect".
                        3. Answers must follow the same order as the pairs.
                        4. Return the answers as a JSON array of strings.

                        CORRECT ANSWER EXAMPLE:
                        ["Correct", "Incorrect", "Correct", "Incorrect", "Correct"]

                        IMPORTANT:
                        - Generate new body parts and functions, not always the examples above.
                        - Keep all facts scientifically accurate.
                        - Return only valid JSON in the required overall response format.
                        """;

                case "MATCH_SENSE_ORGANS_WITH_THEIR_FUN":
                    return """
                        Create a matching activity about human sense organs and their functions.

                        QUESTION DATA RULES:
                        1. Generate exactly 5 sense organs.
                        2. Each item must contain:
                           - senseOrgan: name of the sense organ.
                           - options: exactly 3 possible functions.
                        3. Include the correct function among the 3 options.
                        4. Make the other 2 options incorrect but understandable.
                        5. Use these five organs: Eyes, Ears, Nose, Tongue, Skin.
                        6. Shuffle the correct option positions. Do not always put the correct option first.
                        7. Use simple language suitable for children.

                        QUESTION DATA JSON FORMAT:
                        {
                          "instruction": "Match each sense organ with its correct function.",
                          "items": [
                            {
                              "senseOrgan": "Eyes",
                              "options": [
                                "To see things",
                                "To hear sounds",
                                "To smell things"
                              ]
                            },
                            {
                              "senseOrgan": "Ears",
                              "options": [
                                "To taste food",
                                "To hear sounds",
                                "To feel touch"
                              ]
                            },
                            {
                              "senseOrgan": "Nose",
                              "options": [
                                "To see colours",
                                "To smell things",
                                "To hear music"
                              ]
                            },
                            {
                              "senseOrgan": "Tongue",
                              "options": [
                                "To taste food",
                                "To feel heat",
                                "To see objects"
                              ]
                            },
                            {
                              "senseOrgan": "Skin",
                              "options": [
                                "To smell flowers",
                                "To hear sounds",
                                "To feel touch, heat and cold"
                              ]
                            }
                          ]
                        }

                        CORRECT ANSWER RULES:
                        1. Return exactly 5 answers.
                        2. Each answer must be the exact correct function text from that item's options.
                        3. Keep answers in the same order as the items.
                        4. Return answers as a JSON array of strings.

                        CORRECT ANSWER EXAMPLE:
                        [
                          "To see things",
                          "To hear sounds",
                          "To smell things",
                          "To taste food",
                          "To feel touch, heat and cold"
                        ]

                        IMPORTANT:
                        - Every correct answer must exactly match one option in its item.
                        - Do not change the order of the items between questionData and correctAnswer.
                        - Return only valid JSON in the required overall response format.
                        """;

                case "IDENTIFY_THE_SENSE_USED_IN_DIFF_SITUTAIONS":
                    return """
                        Create a worksheet about identifying the five senses in everyday situations.

                        QUESTION DATA RULES:
                        1. Generate exactly 5 different everyday situations.
                        2. Each situation must contain:
                           - situation: a short, clear description of an activity or experience.
                           - options: exactly 3 possible senses.
                        3. The five possible senses are:
                           Sight, Hearing, Smell, Taste, Touch.
                        4. Each situation must have one clearly correct answer.
                        5. Use different correct senses across the five questions.
                        6. Do not make situations ambiguous or confusing.
                        7. Use simple language suitable for children.

                        QUESTION DATA JSON FORMAT:
                        {
                          "instruction": "Read each situation and choose the sense you use.",
                          "situations": [
                            {
                              "situation": "Reading a colourful storybook.",
                              "options": ["Sight", "Hearing", "Taste"]
                            },
                            {
                              "situation": "Listening to your favourite song.",
                              "options": ["Touch", "Hearing", "Smell"]
                            },
                            {
                              "situation": "Smelling a beautiful rose.",
                              "options": ["Taste", "Sight", "Smell"]
                            },
                            {
                              "situation": "Eating a sweet mango.",
                              "options": ["Hearing", "Taste", "Touch"]
                            },
                            {
                              "situation": "Feeling a soft teddy bear.",
                              "options": ["Touch", "Sight", "Smell"]
                            }
                          ]
                        }

                        CORRECT ANSWER RULES:
                        1. Return exactly 5 answers.
                        2. Each answer must be one of:
                           Sight, Hearing, Smell, Taste, Touch.
                        3. Answers must follow the same order as situations.
                        4. Return answers as a JSON array of strings.

                        CORRECT ANSWER EXAMPLE:
                        ["Sight", "Hearing", "Smell", "Taste", "Touch"]

                        IMPORTANT:
                        - Each correct answer must exactly match one option in its situation.
                        - Use new everyday situations instead of always repeating the examples.
                        - Return only valid JSON in the required overall response format.
                        """;


                case "COMPLETE_MISSING_SENSE_ORGAN_IN_SITUATION":
                    return """
                        Create a fill-in-the-blank worksheet about the five human sense organs.

                        QUESTION DATA RULES:
                        1. Generate exactly 5 different everyday situations.
                        2. Each situation must contain:
                           - situation: a short sentence with one blank represented by "______".
                           - hint: a short clue that helps identify the missing sense organ.
                        3. Use these five sense organs exactly once:
                           Eyes, Ears, Nose, Tongue, Skin.
                        4. Each sentence must have only one correct missing organ.
                        5. Generate a wordBank containing all 5 sense organs in shuffled order.
                        6. Use simple language suitable for children.

                        QUESTION DATA JSON FORMAT:
                        {
                          "instruction": "Choose the correct sense organ from the word bank to complete each sentence.",
                          "wordBank": ["Nose", "Skin", "Eyes", "Tongue", "Ears"],
                          "situations": [
                            {
                              "situation": "We use our ______ to read a book.",
                              "hint": "They help us see."
                            },
                            {
                              "situation": "We use our ______ to listen to music.",
                              "hint": "They help us hear."
                            },
                            {
                              "situation": "We use our ______ to smell flowers.",
                              "hint": "It helps us smell."
                            },
                            {
                              "situation": "We use our ______ to taste sweet food.",
                              "hint": "It helps us taste."
                            },
                            {
                              "situation": "We use our ______ to feel something soft.",
                              "hint": "It helps us feel touch."
                            }
                          ]
                        }

                        CORRECT ANSWER RULES:
                        1. Return exactly 5 answers.
                        2. Answers must be the missing sense organs.
                        3. Answers must follow the same order as situations.
                        4. Return answers as a JSON array of strings.

                        CORRECT ANSWER EXAMPLE:
                        ["Eyes", "Ears", "Nose", "Tongue", "Skin"]

                        IMPORTANT:
                        - Every answer must be available in the wordBank.
                        - Each of the five sense organs must be used exactly once.
                        - Keep the answers in the same order as the situations.
                        - Return only valid JSON in the required overall response format.
                        """;

                case "FIND_INCORRECT_SENSE_AND_FUNC_RELATIONSHIPS":
                    return """
                        Create a worksheet about identifying correct and incorrect relationships
                        between the five human sense organs and their functions.

                        QUESTION DATA RULES:
                        1. Generate exactly 5 sense organ and function pairs.
                        2. Each pair must contain:
                           - senseOrgan: name of a human sense organ.
                           - function: description of what that organ helps us do.
                        3. Use these five organs exactly once:
                           Eyes, Ears, Nose, Tongue, Skin.
                        4. Include a mixture of correct and incorrect relationships.
                        5. Include exactly 3 correct relationships and 2 incorrect relationships.
                        6. Incorrect relationships must use a function belonging to another sense organ.
                        7. Keep all functions scientifically accurate when matched to their actual organ.
                        8. Use simple language suitable for children.

                        QUESTION DATA JSON FORMAT:
                        {
                          "instruction": "Read each sense organ and function. Choose Correct or Incorrect.",
                          "pairs": [
                            {
                              "senseOrgan": "Eyes",
                              "function": "Help us see objects and colours."
                            },
                            {
                              "senseOrgan": "Ears",
                              "function": "Help us smell flowers."
                            },
                            {
                              "senseOrgan": "Nose",
                              "function": "Help us smell different things."
                            },
                            {
                              "senseOrgan": "Tongue",
                              "function": "Help us hear sounds."
                            },
                            {
                              "senseOrgan": "Skin",
                              "function": "Help us feel touch, heat and cold."
                            }
                          ]
                        }

                        CORRECT ANSWER RULES:
                        1. Return exactly 5 answers.
                        2. Each answer must be either "Correct" or "Incorrect".
                        3. Return exactly 3 "Correct" and 2 "Incorrect" answers.
                        4. Answers must follow the same order as pairs.
                        5. Return answers as a JSON array of strings.

                        CORRECT ANSWER EXAMPLE:
                        ["Correct", "Incorrect", "Correct", "Incorrect", "Correct"]

                        IMPORTANT:
                        - Every answer must accurately describe its corresponding pair.
                        - Do not reveal the answer in questionData.
                        - Generate new combinations instead of always repeating the examples.
                        - Return only valid JSON in the required overall response format.
                        """;


                case "IDENTIFY_BODY_PARTS_USING_WRITTEN_CLUES":
                    return """
                        Create a worksheet about identifying human body parts using written clues.

                        QUESTION DATA RULES:
                        1. Generate exactly 5 questions.
                        2. Each question must contain:
                           - clues: exactly 3 short clues.
                        3. Each clue must describe the appearance, location, or function of a body part.
                        4. The three clues together must clearly identify one body part.
                        5. Use different body parts across the 5 questions.
                        6. Use familiar body parts such as Hand, Foot, Eye, Ear, Nose, Mouth, Knee, Elbow, Finger, or Leg.
                        7. Do not include the answer inside the clues.
                        8. Use simple language suitable for children.

                        QUESTION DATA JSON FORMAT:
                        {
                          "instruction": "Read all three clues and identify the body part.",
                          "questions": [
                            {
                              "clues": [
                                "I am on your face.",
                                "I help you see the world.",
                                "I can see colours and shapes."
                              ]
                            },
                            {
                              "clues": [
                                "I am at the end of your arm.",
                                "I have five fingers.",
                                "I help you hold things."
                              ]
                            },
                            {
                              "clues": [
                                "I am on the sides of your head.",
                                "I help you hear sounds.",
                                "I can hear music and voices."
                              ]
                            },
                            {
                              "clues": [
                                "I am at the end of your leg.",
                                "I help you stand and walk.",
                                "I usually wear a shoe."
                              ]
                            },
                            {
                              "clues": [
                                "I am on your face.",
                                "I help you smell things.",
                                "I can smell flowers and food."
                              ]
                            }
                          ]
                        }

                        CORRECT ANSWER RULES:
                        1. Return exactly 5 answers.
                        2. Each answer must be the correct body part.
                        3. Answers must follow the same order as questions.
                        4. Use simple body-part names.
                        5. Return answers as a JSON array of strings.

                        CORRECT ANSWER EXAMPLE:
                        ["Eye", "Hand", "Ear", "Foot", "Nose"]

                        IMPORTANT:
                        - Every answer must match all three clues in its question.
                        - Do not repeat the same body part in different questions.
                        - Return only valid JSON in the required overall response format.
                        """;


                case "COMPLETE_MISSING_LETTERS_BODY_PART_NAME":
                    return """
                        Create a worksheet about completing missing letters in body-part names.

                        QUESTION DATA RULES:
                        1. Generate exactly 5 questions.
                        2. Each question must contain:
                           - wordWithMissingLetters: a body-part name with missing letters shown as underscores.
                           - hint: a short clue that helps identify the body part.
                        3. Use different body parts in all 5 questions.
                        4. Use familiar body parts such as HAND, EYES, NOSE, MOUTH, EAR, FOOT, LEGS, ARM, KNEE, or FINGER.
                        5. Keep the original word easy to recognize from the hint.
                        6. Use uppercase letters in the incomplete words.
                        7. The number of underscores must equal the number of missing letters.
                        8. Do not show the missing letters in the word.

                        QUESTION DATA JSON FORMAT:
                        {
                          "instruction": "Complete each body-part name using the hint.",
                          "questions": [
                            {
                              "wordWithMissingLetters": "H _ N D",
                              "hint": "I have five fingers and help you hold things."
                            },
                            {
                              "wordWithMissingLetters": "E _ E",
                              "hint": "I help you see things."
                            },
                            {
                              "wordWithMissingLetters": "N _ S E",
                              "hint": "I help you smell things."
                            },
                            {
                              "wordWithMissingLetters": "M _ U T H",
                              "hint": "I help you speak and eat."
                            },
                            {
                              "wordWithMissingLetters": "F _ O T",
                              "hint": "I help you stand and walk."
                            }
                          ]
                        }

                        CORRECT ANSWER RULES:
                        1. Return exactly 5 answers.
                        2. Each answer must be the complete body-part name.
                        3. Answers must follow the same order as questions.
                        4. Return answers as a JSON array of strings.
                        5. Do not include spaces between letters in the answers.

                        CORRECT ANSWER EXAMPLE:
                        ["HAND", "EYE", "NOSE", "MOUTH", "FOOT"]

                        IMPORTANT:
                        - Every answer must match its incomplete word and hint.
                        - Do not repeat body parts.
                        - Return only valid JSON in the required overall response format.
                        """;

                case "IDENTIFY_CORRECT_BODY_PART_FROM_A_DESCRIPTION":
                    return """
                        Create a worksheet about identifying the correct body part from a description.

                        QUESTION DATA RULES:
                        1. Generate exactly 5 questions.
                        2. Each question must contain:
                           - description: one short description of a body part's function or location.
                           - options: exactly 3 possible body-part names.
                        3. Only one option must be correct.
                        4. Include the correct answer in the options.
                        5. Use different correct body parts in all questions.
                        6. Use familiar body parts such as Eyes, Ears, Nose, Mouth, Hands, Feet, Legs, Arms, Teeth, and Fingers.
                        7. Keep descriptions short and easy for children.
                        8. Do not directly mention the correct body part in the description.

                        QUESTION DATA JSON FORMAT:
                        {
                          "instruction": "Read each description and choose the correct body part.",
                          "questions": [
                            {
                              "description": "Which body part helps you see colours, people, and objects?",
                              "options": ["Eyes", "Ears", "Nose"]
                            },
                            {
                              "description": "Which body part helps you hear music and other sounds?",
                              "options": ["Hands", "Ears", "Feet"]
                            },
                            {
                              "description": "Which body part helps you smell flowers and food?",
                              "options": ["Mouth", "Nose", "Eyes"]
                            },
                            {
                              "description": "Which body part helps you chew food?",
                              "options": ["Teeth", "Fingers", "Knees"]
                            },
                            {
                              "description": "Which body part helps you hold a pencil and write?",
                              "options": ["Feet", "Hands", "Ears"]
                            }
                          ]
                        }

                        CORRECT ANSWER RULES:
                        1. Return exactly 5 answers.
                        2. Each answer must be the exact correct option text.
                        3. Answers must follow the same order as questions.
                        4. Return answers as a JSON array of strings.

                        CORRECT ANSWER EXAMPLE:
                        ["Eyes", "Ears", "Nose", "Teeth", "Hands"]

                        IMPORTANT:
                        - Every question must have exactly one correct option.
                        - All three options must be different body parts.
                        - Do not repeat the correct body part across questions.
                        - Return only valid JSON in the required overall response format.
                        """;

                case "SOLVE_BODY_PART_RIDDLES":
                    return """
                        Create a worksheet about solving riddles related to human body parts.

                        QUESTION DATA RULES:
                        1. Generate exactly 5 riddles.
                        2. Each question must contain:
                           - riddle: a short and interesting riddle.
                           - hint: one additional helpful clue.
                        3. Each riddle must describe one body part.
                        4. Use different body parts in all 5 questions.
                        5. Use familiar body parts such as Heart, Brain, Eyes, Ears, Nose, Mouth, Hands, Feet, and Teeth.
                        6. Use simple, child-friendly language.
                        7. Do not mention the answer directly in the riddle or hint.
                        8. Make sure every riddle has only one clear answer.

                        QUESTION DATA JSON FORMAT:
                        {
                          "instruction": "Read each riddle and guess the correct body part.",
                          "questions": [
                            {
                              "riddle": "I work all day and night. I pump blood around your body. What am I?",
                              "hint": "You can feel me beating in your chest."
                            },
                            {
                              "riddle": "I help you think, learn, and remember. What am I?",
                              "hint": "I am protected inside your head."
                            },
                            {
                              "riddle": "I help you listen to songs, voices, and sounds. What am I?",
                              "hint": "You have one on each side of your head."
                            },
                            {
                              "riddle": "I help you chew your food before you swallow it. What am I?",
                              "hint": "You can see me when you smile."
                            },
                            {
                              "riddle": "I help you walk, run, and jump. What am I?",
                              "hint": "I am at the end of your leg."
                            }
                          ]
                        }

                        CORRECT ANSWER RULES:
                        1. Return exactly 5 answers.
                        2. Each answer must be the correct body-part name.
                        3. Answers must follow the same order as questions.
                        4. Return answers as a JSON array of strings.

                        CORRECT ANSWER EXAMPLE:
                        ["Heart", "Brain", "Ears", "Teeth", "Foot"]

                        IMPORTANT:
                        - Each riddle must have one unambiguous answer.
                        - Do not repeat the correct body part.
                        - Ensure the hint supports the riddle answer.
                        - Return only valid JSON in the required overall response format.
                        """;


                case "SOLVE_FAMILY_RELATIONSHIP_QUE":
                    return """
                    Create a worksheet about solving family relationship questions.

                    QUESTION DATA RULES:
                    1. Generate exactly 5 questions.
                    2. Each question must contain:
                       - question: a short family relationship question.
                       - options: exactly 3 possible answers.
                    3. Only one option must be correct.
                    4. Include the correct answer in the options.
                    5. Use simple family relationships such as Mother, Father, Brother, Sister, Grandfather, Grandmother, Uncle, Aunt, Son, and Daughter.
                    6. Use clear family situations suitable for children.
                    7. Avoid confusing or ambiguous family relationships.
                    8. Use different correct answers across the questions.

                    QUESTION DATA JSON FORMAT:
                    {
                      "instruction": "Read each question and choose the correct family relationship.",
                      "questions": [
                        {
                          "question": "Your mother's mother is your ______.",
                          "options": ["Grandmother", "Aunt", "Sister"]
                        },
                        {
                          "question": "Your father's brother is your ______.",
                          "options": ["Cousin", "Uncle", "Grandfather"]
                        },
                        {
                          "question": "Your mother's sister is your ______.",
                          "options": ["Aunt", "Mother", "Daughter"]
                        },
                        {
                          "question": "Your brother's mother is your ______.",
                          "options": ["Aunt", "Sister", "Mother"]
                        },
                        {
                          "question": "Your father's father is your ______.",
                          "options": ["Uncle", "Grandfather", "Brother"]
                        }
                      ]
                    }

                    CORRECT ANSWER RULES:
                    1. Return exactly 5 answers.
                    2. Each answer must exactly match the correct option text.
                    3. Answers must follow the same order as questions.
                    4. Return answers as a JSON array of strings.

                    CORRECT ANSWER EXAMPLE:
                    ["Grandmother", "Uncle", "Aunt", "Mother", "Grandfather"]

                    IMPORTANT:
                    - Every question must have exactly one correct answer.
                    - All three options must be different.
                    - Ensure each relationship is logically correct.
                    - Return only valid JSON in the required overall response format.
                    """;


                case "COMPLETE_MISSING_FAMILY_RELATIONSHIPS":
                    return """
                        Create a worksheet about completing missing family relationships.

                        QUESTION DATA RULES:
                        1. Generate exactly 5 questions.
                        2. Each question must contain:
                           - sentence: a short family relationship sentence with one blank shown as ______.
                           - hint: a short clue to help identify the missing relationship.
                        3. Generate a wordBank containing exactly 5 family relationship words.
                        4. Each word must be used exactly once as a correct answer.
                        5. Use simple relationships such as Mother, Father, Brother, Sister, Grandmother, Grandfather, Uncle, Aunt, Son, and Daughter.
                        6. The sentence and hint must make the answer clear.
                        7. Do not include the correct answer in the sentence or hint.
                        8. Keep language suitable for children.

                        QUESTION DATA JSON FORMAT:
                        {
                          "instruction": "Complete each sentence using the correct family relationship from the word bank.",
                          "wordBank": ["Uncle", "Mother", "Grandfather", "Sister", "Aunt"],
                          "questions": [
                            {
                              "sentence": "My mother's mother is my ______.",
                              "hint": "She is one of my grandparents."
                            },
                            {
                              "sentence": "My father's brother is my ______.",
                              "hint": "He is my parent's male sibling."
                            },
                            {
                              "sentence": "My mother's sister is my ______.",
                              "hint": "She is my parent's female sibling."
                            },
                            {
                              "sentence": "A girl who has the same parents as me is my ______.",
                              "hint": "She is my female sibling."
                            },
                            {
                              "sentence": "A woman who gives birth to me is my ______.",
                              "hint": "She is one of my parents."
                            }
                          ]
                        }

                        CORRECT ANSWER RULES:
                        1. Return exactly 5 answers.
                        2. Each answer must be the missing family relationship.
                        3. Answers must follow the same order as questions.
                        4. Return answers as a JSON array of strings.
                        5. Every wordBank option must be used exactly once.

                        CORRECT ANSWER EXAMPLE:
                        ["Grandmother", "Uncle", "Aunt", "Sister", "Mother"]

                        IMPORTANT:
                        - Every answer must logically complete its sentence.
                        - Do not repeat correct answers.
                        - Keep the wordBank order shuffled; do not place answers in sentence order.
                        - Return only valid JSON in the required overall response format.
                        """;
                case "IDENTIFY_IMMEDIATE_EXTENDED_FAMILY_RELATIONSHIP":
                    return """
                        Create a family relationship classification worksheet.

                        QUESTION DATA RULES:
                        1. Create exactly 6 family members.
                        2. Include exactly 3 Immediate Family members and 3 Extended Family members.
                        3. Use these categories exactly:
                           - Immediate Family
                           - Extended Family
                        4. Use simple, familiar family members suitable for children.
                        5. Immediate Family examples: Mother, Father, Brother, Sister.
                        6. Extended Family examples: Grandmother, Grandfather, Uncle, Aunt, Cousin.
                        7. Do not use the same family member more than once.
                        8. Do not include the answer category inside the member names.

                        QUESTION DATA JSON FORMAT:
                        {
                          "instruction": "Choose the correct family group for each person.",
                          "categories": [
                            "Immediate Family",
                            "Extended Family"
                          ],
                          "members": [
                            "Mother",
                            "Grandfather",
                            "Brother",
                            "Aunt",
                            "Father",
                            "Cousin"
                          ]
                        }

                        CORRECT ANSWER RULES:
                        1. Return a JSON array containing exactly 6 strings.
                        2. Each answer must be either "Immediate Family" or "Extended Family".
                        3. Answers must match the order of members in questionData.
                        4. Make sure every answer is factually correct.

                        CORRECT ANSWER EXAMPLE:
                        [
                          "Immediate Family",
                          "Extended Family",
                          "Immediate Family",
                          "Extended Family",
                          "Immediate Family",
                          "Extended Family"
                        ]

                        Return valid JSON only. Do not include Markdown or explanations.
                        """;
                case "COMPLETE_FAMILY_RELATIONSHIP_PUZZLE":
                    return """
                        Create a family relationship puzzle worksheet for children.

                        QUESTION DATA RULES:
                        1. Create exactly 5 family relationship clues.
                        2. Use simple family relationships suitable for children.
                        3. Each clue must describe one family member using a clear relationship.
                        4. Include a wordBank containing exactly 5 family member names.
                        5. Shuffle the wordBank. Do not keep answers in clue order.
                        6. Every wordBank answer must be used exactly once.
                        7. Do not include ambiguous or confusing clues.
                        8. Use common family members such as Mother, Father, Sister,
                           Brother, Grandmother, Grandfather, Uncle, Aunt and Cousin.

                        QUESTION DATA JSON FORMAT:
                        {
                          "instruction": "Read each clue and choose the correct family member from the word bank.",
                          "wordBank": [
                            "Grandfather",
                            "Sister",
                            "Uncle",
                            "Mother",
                            "Cousin"
                          ],
                          "clues": [
                            "My mother's mother is my ______.",
                            "My parents' daughter who is not me is my ______.",
                            "My father's brother is my ______.",
                            "The woman who gave birth to me is my ______.",
                            "My aunt's child is my ______."
                          ]
                        }

                        CORRECT ANSWER RULES:
                        1. Return a JSON array containing exactly 5 strings.
                        2. Answers must match the order of clues.
                        3. Every answer must be selected from wordBank.
                        4. Each wordBank entry must be used exactly once.
                        5. Ensure all family relationships are correct.

                        CORRECT ANSWER EXAMPLE:
                        [
                          "Grandmother",
                          "Sister",
                          "Uncle",
                          "Mother",
                          "Cousin"
                        ]

                        Return valid JSON only. Do not include Markdown or explanations.
                        """;
                case "IDENTIFY_OBJECTS_USING_THEIR_FUNC":
                    return """
                          Create a household objects identification worksheet.

                          QUESTION DATA RULES:
                          1. Create exactly 5 questions.
                          2. Each question must contain exactly 3 clues describing one household object.
                          3. Clues must explain the object's function or use without naming it.
                          4. Use familiar household objects suitable for children.
                          5. Use different objects in all 5 questions.
                          6. Keep clues simple, clear and age-appropriate.
                          7. Do not include the object name in its clues.

                          QUESTION DATA JSON FORMAT:
                          {
                            "instruction": "Read the clues and identify the household object.",
                            "questions": [
                              {
                                "clues": [
                                  "I help you see in a dark room.",
                                  "I use electricity.",
                                  "I can stand on a table or hang from a ceiling."
                                ]
                              },
                              {
                                "clues": [
                                  "I help you keep food and drinks cold.",
                                  "I use electricity.",
                                  "I am usually found in a kitchen."
                                ]
                              },
                              {
                                "clues": [
                                  "I help you clean the floor.",
                                  "I have a long handle.",
                                  "I collect dust and dirt."
                                ]
                              },
                              {
                                "clues": [
                                  "I help you sit comfortably.",
                                  "I usually have four legs.",
                                  "I can be found in a living room."
                                ]
                              },
                              {
                                "clues": [
                                  "I help you cook food.",
                                  "I can heat water or milk.",
                                  "I am commonly used in a kitchen."
                                ]
                              }
                            ]
                          }

                          CORRECT ANSWER RULES:
                          1. Return a JSON array containing exactly 5 strings.
                          2. Each answer must identify the object described by the corresponding clues.
                          3. Answers must follow the same order as the questions.
                          4. Use simple object names.
                          5. Ensure every answer is unambiguous.

                          CORRECT ANSWER EXAMPLE:
                          [
                            "Lamp",
                            "Refrigerator",
                            "Broom",
                            "Chair",
                            "Stove"
                          ]

                          Return valid JSON only. Do not include Markdown or explanations.
                          """;
                case "COMPLETE_MISSING_HOUSEHOLD_OBJECT_NAME":
                    return """
                       Create a household objects missing-letter worksheet.

                       QUESTION DATA RULES:
                       1. Create exactly 5 questions.
                       2. Each question must contain:
                          - wordWithMissingLetters
                          - hint
                       3. Use familiar household objects suitable for children.
                       4. Replace some letters with underscores (_).
                       5. Keep at least one original letter visible.
                       6. Each word must have 2 to 4 missing letters.
                       7. Use a different household object in every question.
                       8. Write the complete word in uppercase in the correct answer.

                       QUESTION DATA JSON FORMAT:
                       {
                         "instruction": "Complete each household object name using the hint.",
                         "questions": [
                           {
                             "wordWithMissingLetters": "T_B_E",
                             "hint": "You use me to sit and eat."
                           },
                           {
                             "wordWithMissingLetters": "CH__R",
                             "hint": "You sit on me."
                           },
                           {
                             "wordWithMissingLetters": "L_M_",
                             "hint": "I help you see in the dark."
                           },
                           {
                             "wordWithMissingLetters": "P_LL_W",
                             "hint": "You rest your head on me while sleeping."
                           },
                           {
                             "wordWithMissingLetters": "M_RR_R",
                             "hint": "You look at your reflection in me."
                           }
                         ]
                       }

                       CORRECT ANSWER RULES:
                       1. Return a JSON array containing exactly 5 strings.
                       2. Answers must match the question order.
                       3. Each answer must be the complete household object name.
                       4. Answers must be uppercase.
                       5. Make sure every answer matches its word pattern and hint.

                       CORRECT ANSWER EXAMPLE:
                       [
                         "TABLE",
                         "CHAIR",
                         "LAMP",
                         "PILLOW",
                         "MIRROR"
                       ]

                       Return valid JSON only. Do not include Markdown or explanations.
                       """;
                case "CLASSIFY_HOUSEHOLD_OBJECTS_BY_THEIR_USES":
                    return """
                        Create a household objects classification worksheet.

                        QUESTION DATA RULES:
                        1. Create exactly 6 household objects.
                        2. Use these categories exactly:
                           - Cooking
                           - Cleaning
                           - Furniture
                           - Electrical Appliances
                           - Personal Care
                           - Storage
                        3. Include objects from different categories.
                        4. Use each category exactly once.
                        5. Every object must clearly belong to one category based on its primary use.
                        6. Use familiar household objects suitable for children.
                        7. Do not use ambiguous objects.

                        QUESTION DATA JSON FORMAT:
                        {
                          "instruction": "Choose the correct use category for each household object.",
                          "categories": [
                            "Cooking",
                            "Cleaning",
                            "Furniture",
                            "Electrical Appliances",
                            "Personal Care",
                            "Storage"
                          ],
                          "objects": [
                            "Cooking Pot",
                            "Broom",
                            "Chair",
                            "Refrigerator",
                            "Toothbrush",
                            "Cupboard"
                          ]
                        }

                        CORRECT ANSWER RULES:
                        1. Return a JSON array containing exactly 6 strings.
                        2. Each answer must be one of the categories listed above.
                        3. Answers must match the order of objects in questionData.
                        4. Use each category exactly once.
                        5. Ensure every classification is correct.

                        CORRECT ANSWER EXAMPLE:
                        [
                          "Cooking",
                          "Cleaning",
                          "Furniture",
                          "Electrical Appliances",
                          "Personal Care",
                          "Storage"
                        ]

                        Return valid JSON only. Do not include Markdown or explanations.
                        """;
                case "SOLVE_HOUSEHOLD_OBJECTS_RIDDLES":
                    return """
                        Create a household objects riddle worksheet.

                        QUESTION DATA RULES:
                        1. Create exactly 5 riddles.
                        2. Each riddle must describe one household object.
                        3. Use exactly these fields for each riddle:
                           - riddle
                           - hint
                        4. Use familiar household objects suitable for children.
                        5. Use a different object for every riddle.
                        6. Each riddle must have 2 to 3 simple sentences.
                        7. Do not directly mention the object name in the riddle.
                        8. Hints should help children identify the object without giving away its name.

                        QUESTION DATA JSON FORMAT:
                        {
                          "instruction": "Read each riddle and write the correct household object.",
                          "questions": [
                            {
                              "riddle": "I have four legs but I cannot walk. You can sit on me when you are tired. What am I?",
                              "hint": "You usually find me in a living room or dining room."
                            },
                            {
                              "riddle": "I keep your food fresh and cold. I work using electricity. What am I?",
                              "hint": "You usually find me in the kitchen."
                            },
                            {
                              "riddle": "I help you see when a room is dark. I can stand on a table or hang from the ceiling. What am I?",
                              "hint": "I produce light."
                            },
                            {
                              "riddle": "I have pages but I am not a tree. You open me to learn or enjoy a story. What am I?",
                              "hint": "You can read me."
                            },
                            {
                              "riddle": "I have bristles and a handle. I help you clean your teeth every day. What am I?",
                              "hint": "You use me in the bathroom."
                            }
                          ]
                        }

                        CORRECT ANSWER RULES:
                        1. Return a JSON array containing exactly 5 strings.
                        2. Answers must match the order of the riddles.
                        3. Each answer must be the exact household object described.
                        4. Use simple object names.
                        5. Ensure every answer matches its riddle and hint.

                        CORRECT ANSWER EXAMPLE:
                        [
                          "Chair",
                          "Refrigerator",
                          "Lamp",
                          "Book",
                          "Toothbrush"
                        ]

                        Return valid JSON only. Do not include Markdown or explanations.
                        """;
                case "INTERPRET_ROAD_SIGNS_USING_WRITTEN_SITUATIONS":
                    return """
                        Create a road signs interpretation worksheet for children.

                        QUESTION DATA RULES:
                        1. Create exactly 5 questions.
                        2. Each question must contain:
                           - situation
                           - options
                        3. Each situation must describe a simple real-life road situation.
                        4. Each question must have exactly 3 answer options.
                        5. Only one option must be correct.
                        6. Use familiar road signs suitable for children.
                        7. Include situations about:
                           - School ahead
                           - No parking
                           - Pedestrian crossing
                           - No entry
                           - Speed limit
                        8. Do not make situations confusing.
                        9. Do not use the correct answer as part of the situation.

                        QUESTION DATA JSON FORMAT:
                        {
                          "instruction": "Read each road situation and choose the correct road sign.",
                          "questions": [
                            {
                              "situation": "You are walking near a road where many children cross to reach their school. Which sign should drivers look for?",
                              "options": [
                                "School Ahead",
                                "No Parking",
                                "No Entry"
                              ]
                            },
                            {
                              "situation": "A driver wants to stop and leave a car beside a road where parking is not allowed. Which sign tells the driver not to park?",
                              "options": [
                                "No Parking",
                                "Pedestrian Crossing",
                                "Speed Limit"
                              ]
                            },
                            {
                              "situation": "People need a safe place to cross a busy road. Which sign warns drivers about this crossing?",
                              "options": [
                                "No Entry",
                                "Pedestrian Crossing",
                                "School Ahead"
                              ]
                            },
                            {
                              "situation": "A road is closed to vehicles coming from one direction. Which sign should drivers follow?",
                              "options": [
                                "Speed Limit",
                                "No Parking",
                                "No Entry"
                              ]
                            },
                            {
                              "situation": "A road sign tells drivers that they must not drive faster than 40 kilometres per hour. Which sign is this?",
                              "options": [
                                "School Ahead",
                                "Speed Limit 40",
                                "Pedestrian Crossing"
                              ]
                            }
                          ]
                        }

                        CORRECT ANSWER RULES:
                        1. Return a JSON array containing exactly 5 strings.
                        2. Each answer must match one option from its corresponding question.
                        3. Answers must follow the question order.
                        4. Ensure all road sign meanings are correct.

                        CORRECT ANSWER EXAMPLE:
                        [
                          "School Ahead",
                          "No Parking",
                          "Pedestrian Crossing",
                          "No Entry",
                          "Speed Limit 40"
                        ]

                        Return valid JSON only. Do not include Markdown or explanations.
                        """;
                case "IDENTIFY_CORRECT_TRAFFIC_SIGNAL_FOR_GIVEN_SITUATION":
                    return """
                        Generate a traffic signal identification worksheet.

                        QUESTION DATA FORMAT:
                        {
                          "instruction": "Read each situation and choose the correct traffic signal.",
                          "questions": [
                            {
                              "situation": "You see a red traffic light while approaching a road crossing.",
                              "options": ["Green Light", "Red Light", "Yellow Light"]
                            }
                          ]
                        }

                        RULES:
                        1. Generate exactly 5 different situations.
                        2. Every situation must have exactly 3 options.
                        3. Use only these option labels:
                           - Red Light
                           - Yellow Light
                           - Green Light
                        4. Red Light means STOP.
                        5. Yellow Light means SLOW DOWN and prepare to stop safely.
                        6. Green Light means GO when the road is clear and safe.
                        7. Use simple, child-friendly language.
                        8. Do not create confusing or unsafe situations.
                        9. Do not repeat situations.
                        10. Return the correct answer for each situation in the same order.

                        CORRECT ANSWER FORMAT:
                        ["Red Light", "Green Light", "Yellow Light", "Red Light", "Green Light"]

                        Return valid JSON only.
                        """;
                case "SOLVE_TRAFFIC_SIGN_MEANING_QUESTIONS":
                    return """
                         Generate a traffic sign meaning worksheet.

                         QUESTION DATA FORMAT:
                         {
                           "instruction": "Read each question and choose the correct meaning of the traffic sign.",
                           "questions": [
                             {
                               "signName": "Stop Sign",
                               "question": "What does this sign tell drivers to do?",
                               "options": [
                                 "Stop the vehicle completely",
                                 "Drive faster",
                                 "Turn left"
                               ]
                             }
                           ]
                         }

                         RULES:
                         1. Generate exactly 5 different traffic sign questions.
                         2. Every question must have exactly 3 options.
                         3. Use familiar road signs suitable for children.
                         4. Include signs such as Stop, No Parking, No Entry,
                            Pedestrian Crossing, School Ahead, and Speed Limit.
                         5. Each question must have only one correct answer.
                         6. Keep the question and options simple and child-friendly.
                         7. Do not repeat traffic signs.
                         8. Return correct answers in the same order as the questions.
                         9. Correct answers must exactly match one of the options.

                         CORRECT ANSWER FORMAT:
                         [
                           "Stop the vehicle completely",
                           "Parking is not allowed",
                           "Vehicles are not allowed to enter",
                           "People may cross the road here",
                           "Drive within the displayed speed limit"
                         ]

                         Return valid JSON only.
                         """;
                case "CHOOSE_THE_MOST_SUITABLE_VEHICLE_FOR_JOURNEY":
                    return """
                        Generate a vehicle selection worksheet.

                        QUESTION DATA FORMAT:
                        {
                          "instruction": "Read each journey and choose the most suitable vehicle.",
                          "questions": [
                            {
                              "journey": "You want to travel across the sea to another island.",
                              "options": ["Bus", "Boat", "Bicycle"]
                            }
                          ]
                        }

                        RULES:
                        1. Generate exactly 5 different journey situations.
                        2. Every question must have exactly 3 vehicle options.
                        3. Each situation must clearly describe a journey or transportation need.
                        4. Use familiar vehicles such as car, bus, bicycle, train,
                           airplane, boat, ship, auto-rickshaw and scooter.
                        5. Choose the most suitable vehicle for each journey.
                        6. Only one option must be correct for each question.
                        7. Use simple language suitable for children.
                        8. Do not repeat situations.
                        9. Correct answers must exactly match one of the options.
                        10. Return answers in the same order as the questions.

                        CORRECT ANSWER FORMAT:
                        ["Boat", "Airplane", "Train", "Bicycle", "Bus"]

                        Return valid JSON only.
                        """;
                case "IDENTIFY_EMERGENCY_VEHICLES_FROM_THEIR_FUNC":
                    return """
                        Generate an emergency vehicle identification worksheet.

                        QUESTION DATA FORMAT:
                        {
                          "instruction": "Read each function and identify the correct emergency vehicle.",
                          "questions": [
                            {
                              "function": "This vehicle carries sick or injured people to a hospital.",
                              "options": ["Fire Engine", "Ambulance", "Police Car"]
                            }
                          ]
                        }

                        RULES:
                        1. Generate exactly 5 different questions.
                        2. Every question must have exactly 3 options.
                        3. Include familiar emergency vehicles such as:
                           Ambulance, Fire Engine, Police Car, Rescue Helicopter,
                           and Coast Guard Boat.
                        4. Describe what each vehicle does without directly naming it.
                        5. Each question must have only one correct answer.
                        6. Use simple, child-friendly language.
                        7. Do not repeat vehicle functions.
                        8. Correct answers must exactly match one of the options.
                        9. Return answers in the same order as the questions.

                        CORRECT ANSWER FORMAT:
                        [
                          "Ambulance",
                          "Fire Engine",
                          "Police Car",
                          "Rescue Helicopter",
                          "Coast Guard Boat"
                        ]

                        Return valid JSON only.
                        """;
                case "SOLVE_VEHICLE_SELECTION_PROBLEMS":
                    return """
                        Generate a vehicle selection problem-solving worksheet.

                        QUESTION DATA FORMAT:
                        {
                          "instruction": "Read each problem and choose the most suitable vehicle.",
                          "questions": [
                            {
                              "problem": "A family wants to travel from one city to another by railway. Which vehicle should they use?",
                              "options": ["Train", "Bicycle", "Boat"]
                            }
                          ]
                        }

                        RULES:
                        1. Generate exactly 5 different real-life transportation problems.
                        2. Every question must have exactly 3 options.
                        3. Each problem must describe a clear transportation need.
                        4. Use familiar vehicles such as car, bus, bicycle, train,
                           airplane, boat, ship, auto-rickshaw and ambulance.
                        5. Include different situations involving land, water and air travel.
                        6. Each problem must have only one most suitable answer.
                        7. Use simple, child-friendly language.
                        8. Do not repeat situations.
                        9. Correct answers must exactly match one of the options.
                        10. Return answers in the same order as the questions.

                        CORRECT ANSWER FORMAT:
                        ["Train", "Airplane", "Boat", "Ambulance", "Bicycle"]

                        Return valid JSON only.
                        """;
                case "CLASSIFY_VEHICLES_MULTIPLE_TRANSPORT_FEATURES":
                    return """
        Generate a vehicle classification worksheet.

        Requirements:
        - Generate exactly 5 vehicles.
        - Each vehicle must be a common vehicle familiar to children.
        - Classify each vehicle using these three features:
          1. Transport Mode: Land, Water, or Air
          2. Purpose: Personal, Public, or Emergency
          3. Power Source: Human-powered, Fuel-powered, or Electric
        - Make sure each classification is factually correct.
        - Use simple language suitable for young learners.

        Return questionData in this exact JSON structure:
        {
          "instruction": "Classify each vehicle using its transport features.",
          "features": [
            "Transport Mode",
            "Purpose",
            "Power Source"
          ],
          "vehicles": [
            "Bicycle",
            "Bus",
            "Boat",
            "Airplane",
            "Ambulance"
          ]
        }

        Return correctAnswer as a JSON array.
        Each item must be an object containing:
        - transportMode
        - purpose
        - powerSource

        Example:
        [
          {
            "transportMode": "Land",
            "purpose": "Personal",
            "powerSource": "Human-powered"
          },
          {
            "transportMode": "Land",
            "purpose": "Public",
            "powerSource": "Fuel-powered"
          },
          {
            "transportMode": "Water",
            "purpose": "Personal",
            "powerSource": "Fuel-powered"
          },
          {
            "transportMode": "Air",
            "purpose": "Public",
            "powerSource": "Fuel-powered"
          },
          {
            "transportMode": "Land",
            "purpose": "Emergency",
            "powerSource": "Fuel-powered"
          }
        ]

        Important:
        - The correctAnswer array must follow the exact same order as vehicles.
        - Return exactly 5 vehicles and 5 corresponding answers.
        - Return valid JSON only.
        """;
                case "IDENTIFY_TRANSPORT_TYPES_FROM_JOURNEY_DES":
                    return """
                        Generate a transport identification worksheet for children.

                        Requirements:
                        - Generate exactly 5 journey descriptions.
                        - Each description must explain a journey in simple language.
                        - The child must identify the correct transport type.
                        - Use these transport types: Land, Water, and Air.
                        - Include a variety of familiar journeys.
                        - Make sure every correct answer matches its journey description.
                        - Use simple language suitable for young learners.

                        Return questionData in this exact JSON structure:
                        {
                          "instruction": "Read each journey description and identify the transport type.",
                          "questions": [
                            {
                              "journeyDescription": "I travel on roads and carry many passengers around a city.",
                              "options": ["Land", "Water", "Air"]
                            },
                            {
                              "journeyDescription": "I carry people across a river.",
                              "options": ["Land", "Water", "Air"]
                            },
                            {
                              "journeyDescription": "I fly high in the sky and carry passengers to distant countries.",
                              "options": ["Land", "Water", "Air"]
                            },
                            {
                              "journeyDescription": "I travel on railway tracks between cities.",
                              "options": ["Land", "Water", "Air"]
                            },
                            {
                              "journeyDescription": "I sail across the sea and carry people.",
                              "options": ["Land", "Water", "Air"]
                            }
                          ]
                        }

                        Return correctAnswer as a JSON array of strings.
                        The answers must follow the same order as the questions.

                        Example:
                        ["Land", "Water", "Air", "Land", "Water"]

                        Important:
                        - Generate exactly 5 questions.
                        - Every question must have exactly 3 options.
                        - Options must be Land, Water, and Air.
                        - Do not include the answer inside the journey description.
                        - Return valid JSON only.
                        """;
                case "CHOOSE_SUITABLE_CLOTHES_FOR_DIFF_SEASON_SITUATION":
                    return """
                        Generate a seasonal clothing worksheet for children.

                        Requirements:
                        - Generate exactly 5 questions.
                        - Each question must describe a seasonal situation.
                        - Children must choose the most suitable clothing item.
                        - Include situations from summer, winter, and rainy seasons.
                        - Give exactly 3 options for each question.
                        - Use familiar clothing items suitable for children.
                        - Make sure each correct answer is appropriate for the situation.
                        - Use simple language suitable for young learners.

                        Return questionData in this exact JSON structure:
                        {
                          "instruction": "Read each situation and choose the most suitable clothes.",
                          "questions": [
                            {
                              "season": "Summer",
                              "situation": "You are going outside on a hot sunny day. What should you wear?",
                              "options": ["Cotton T-shirt", "Woollen sweater", "Raincoat"]
                            },
                            {
                              "season": "Winter",
                              "situation": "It is very cold outside. What should you wear?",
                              "options": ["Shorts", "Woollen sweater", "Cotton dress"]
                            },
                            {
                              "season": "Rainy",
                              "situation": "It is raining heavily. What should you wear?",
                              "options": ["Raincoat", "Woollen cap", "Sunglasses"]
                            },
                            {
                              "season": "Summer",
                              "situation": "You are going to play outside in the hot sun. What should you wear on your head?",
                              "options": ["Woollen cap", "Sun hat", "Scarf"]
                            },
                            {
                              "season": "Winter",
                              "situation": "You are going outside on a cold morning. What should you wear around your neck?",
                              "options": ["Cotton scarf", "Woollen muffler", "Raincoat"]
                            }
                          ]
                        }

                        Return correctAnswer as a JSON array of strings.
                        Each answer must be the exact correct option text.
                        Answers must follow the same order as the questions.

                        Example:
                        [
                          "Cotton T-shirt",
                          "Woollen sweater",
                          "Raincoat",
                          "Sun hat",
                          "Woollen muffler"
                        ]

                        Important:
                        - Generate exactly 5 questions.
                        - Each question must have exactly 3 options.
                        - Do not include the correct answer separately inside questionData.
                        - Return valid JSON only.
                        """;
                case "CLASSIFY_FOODS_BASED_ON_SEASONAL_AVAILABILITY":
                    return """
                        Generate a seasonal food classification worksheet for children.

                        Requirements:
                        - Generate exactly 6 food items.
                        - Children must classify each food by its commonly associated season.
                        - Use these categories: Summer, Winter, and Rainy.
                        - Use familiar fruits and foods.
                        - Each category must have exactly 2 food items.
                        - Avoid foods whose seasonal availability varies too much by region.
                        - Use simple language suitable for young learners.

                        Return questionData in this exact JSON structure:
                        {
                          "instruction": "Choose the season in which each food is commonly available.",
                          "categories": ["Summer", "Winter", "Rainy"],
                          "foods": [
                            "Watermelon",
                            "Mango",
                            "Orange",
                            "Carrot",
                            "Corn",
                            "Jamun"
                          ]
                        }

                        Return correctAnswer as a JSON array of strings.
                        Each answer must match the corresponding food in the same order.

                        Example:
                        [
                          "Summer",
                          "Summer",
                          "Winter",
                          "Winter",
                          "Rainy",
                          "Rainy"
                        ]

                        Important:
                        - Generate exactly 6 foods.
                        - Use all three categories exactly twice.
                        - Keep the answer order the same as the foods array.
                        - Return valid JSON only.
                        """;
                case "SOLVE_SEASONAL_PLANNING_QUE":
                    return """
                        Generate a seasonal planning worksheet for children.

                        Requirements:
                        - Generate exactly 5 questions.
                        - Each question must describe a simple real-life seasonal situation.
                        - Children must choose the most suitable action or item.
                        - Include summer, winter, and rainy season situations.
                        - Each question must have exactly 3 options.
                        - Only one option must be correct.
                        - Use simple language suitable for young learners.

                        Return questionData in this exact JSON structure:
                        {
                          "instruction": "Read each seasonal situation and choose the best answer.",
                          "questions": [
                            {
                              "season": "Summer",
                              "situation": "You are planning a picnic on a very hot day. What should you carry?",
                              "options": ["Water bottle and sun hat", "Woollen blanket", "Umbrella for snow"]
                            },
                            {
                              "season": "Winter",
                              "situation": "You are going on a trip to a cold place. What should you pack?",
                              "options": ["Woollen clothes", "Cotton shorts", "Rain sandals"]
                            },
                            {
                              "season": "Rainy",
                              "situation": "You need to walk to school on a rainy day. What should you carry?",
                              "options": ["Raincoat and umbrella", "Sun hat and sunglasses", "Woollen gloves"]
                            },
                            {
                              "season": "Summer",
                              "situation": "You are planning outdoor activities on a sunny afternoon. When is it better to play?",
                              "options": ["During the cooler morning or evening", "At the hottest time of the day", "During a heatwave without water"]
                            },
                            {
                              "season": "Winter",
                              "situation": "You are preparing for a cold morning. What should you do before going outside?",
                              "options": ["Wear warm clothes", "Wear only a thin vest", "Avoid wearing shoes"]
                            }
                          ]
                        }

                        Return correctAnswer as a JSON array of strings.
                        Each answer must be the exact correct option text.
                        Answers must follow the same order as the questions.

                        Example:
                        [
                          "Water bottle and sun hat",
                          "Woollen clothes",
                          "Raincoat and umbrella",
                          "During the cooler morning or evening",
                          "Wear warm clothes"
                        ]

                        Important:
                        - Generate exactly 5 questions.
                        - Each question must have exactly 3 options.
                        - Keep the correctAnswer order the same as the questions.
                        - Do not put the answer inside the situation text.
                        - Return valid JSON only.
                        """;
                case "PREDICT_EFFECT_OF_DIFF_WEATHER_CONDITION":
                    return """
                        Generate a weather prediction worksheet.

                        Create exactly 5 questions.

                        Each question must contain:
                        - weatherCondition: A clear weather condition.
                        - situation: A real-life situation involving that weather.
                        - options: Exactly 3 possible effects.

                        Question requirements:
                        1. Ask children to predict a realistic effect of the given weather.
                        2. Use scientifically correct, everyday examples.
                        3. Include a mixture of sunny, rainy, windy, cloudy, and cold weather.
                        4. Each question must have only ONE clearly correct answer.
                        5. Distractors must be simple and clearly incorrect.
                        6. Do not use confusing, imaginary, or scientifically inaccurate situations.
                        7. Avoid claiming that weather always causes an effect when it only might.
                        8. Use simple language suitable for the selected learning level.

                        Return questionData in this format:
                        {
                          "instruction": "Read each weather condition and predict its likely effect.",
                          "questions": [
                            {
                              "weatherCondition": "Heavy rain",
                              "situation": "It rains heavily while people are travelling.",
                              "options": [
                                "Some roads may become waterlogged",
                                "Roads will become completely dry",
                                "The Sun will become brighter"
                              ]
                            }
                          ]
                        }

                        correctAnswer must be a JSON array containing the exact correct option text
                        for each question, in the same order.

                        Ensure every correctAnswer exactly matches one option in its question.
                        Return valid JSON only.
                        """;
                case "RELATIONSHIP_BETWEEN_WEATHER_AND_DAILY_ACT":
                    return """
                        Generate a worksheet about the relationship between weather and daily activities.

                        Create exactly 5 questions.

                        Each question must contain:
                        - weatherCondition: A weather condition.
                        - dailyActivity: An everyday activity.
                        - situation: A short real-life situation explaining the context.
                        - options: Exactly 3 possible effects or suitable actions.

                        Requirements:
                        1. Test how weather can affect people's everyday activities.
                        2. Use realistic activities such as travelling, playing outdoors,
                           gardening, drying clothes, farming, and choosing clothes.
                        3. Include a variety of weather conditions such as sunny, rainy,
                           windy, cloudy, and cold.
                        4. Each question must have exactly ONE clearly correct answer.
                        5. Avoid absolute claims. Use "may" or "can" where appropriate.
                        6. Ensure the correct option is scientifically and practically accurate.
                        7. Use simple, age-appropriate language.
                        8. Do not repeat the same activity or test the same idea in multiple questions.

                        Return questionData in this format:
                        {
                          "instruction": "Read each situation and choose how the weather affects the activity.",
                          "questions": [
                            {
                              "weatherCondition": "Rainy weather",
                              "dailyActivity": "Playing outdoors",
                              "situation": "It is raining heavily when children are ready to play outside.",
                              "options": [
                                "They should play in a safe indoor area instead",
                                "They should play in the middle of a flooded road",
                                "They should stand under a tall tree during a thunderstorm"
                              ]
                            }
                          ]
                        }

                        correctAnswer must be a JSON array containing the exact correct option text
                        for each question, in the same order.

                        Ensure every correctAnswer exactly matches one option in its question.
                        Return valid JSON only.
                        """;

                case "SOLVE_WEATHER_BASED_SITUATIONAL_QUE":
                    return """
                        Generate a weather-based situational problem-solving worksheet.

                        Create exactly 5 questions.

                        Each question must contain:
                        - situation: A realistic everyday situation involving weather.
                        - weatherCondition: The weather condition involved.
                        - question: A question asking the child to choose the best action or solution.
                        - options: Exactly 3 possible answers.

                        Requirements:
                        1. Test practical decision-making in different weather conditions.
                        2. Include a variety of conditions such as heavy rain, extreme heat,
                           strong wind, cold weather, and thunderstorms.
                        3. Use everyday situations involving children, families, school,
                           travelling, outdoor activities, or gardening.
                        4. Each question must have exactly ONE clearly correct answer.
                        5. All correct answers must be safe, practical, and scientifically accurate.
                        6. During thunderstorms, advise staying indoors and away from windows.
                           Never suggest sheltering under trees or standing in open areas.
                        7. During extreme heat, recommend shade, drinking water, and avoiding
                           strenuous outdoor activity during the hottest time.
                        8. During heavy rain or flooding, never advise walking or driving
                           through floodwater.
                        9. Use simple language suitable for the selected learning level.
                        10. Do not repeat the same situation or solution.

                        Return questionData in this format:
                        {
                          "instruction": "Read each weather situation and choose the safest and best solution.",
                          "questions": [
                            {
                              "weatherCondition": "Heavy rain",
                              "situation": "Riya is walking to school when heavy rain starts.",
                              "question": "What should Riya do?",
                              "options": [
                                "Take shelter in a safe covered place and contact her family",
                                "Walk through a flooded road",
                                "Stand under a tree during a thunderstorm"
                              ]
                            }
                          ]
                        }

                        correctAnswer must be a JSON array containing the exact correct option text
                        for each question, in the same order.

                        Ensure every correctAnswer exactly matches one option in its question.
                        Return valid JSON only.
                        """;
                case "IDENTIFY_WEATHER_USING_WRITTEN_CLUES":
                    return """
                        Generate a weather identification worksheet using written clues.

                        Create exactly 5 questions.

                        Each question must contain:
                        - clues: Exactly 3 short written clues describing one weather condition.

                        Requirements:
                        1. Use common weather conditions such as sunny, rainy, cloudy,
                           windy, stormy, snowy, and foggy.
                        2. Each set of clues must clearly describe only ONE weather condition.
                        3. Use observable characteristics and everyday experiences.
                        4. Do not directly mention the weather condition in its clues.
                        5. Avoid ambiguous clues that could describe multiple weather conditions.
                        6. Use simple vocabulary suitable for the selected learning level.
                        7. Include different weather conditions across the five questions.
                        8. Do not use scientifically incorrect descriptions.
                        9. Each correct answer must be a single weather-condition name.

                        Return questionData in this format:
                        {
                          "instruction": "Read all three clues and identify the weather condition.",
                          "questions": [
                            {
                              "clues": [
                                "The Sun shines brightly in the sky.",
                                "People may wear sunglasses.",
                                "Shadows can be seen outside."
                              ]
                            },
                            {
                              "clues": [
                                "Water falls from dark clouds.",
                                "People use umbrellas outside.",
                                "Puddles may form on the ground."
                              ]
                            }
                          ]
                        }

                        correctAnswer must be a JSON array containing one weather-condition
                        name for each question, in the same order.

                        Use consistent answer names such as Sunny, Rainy, Cloudy, Windy,
                        Stormy, Snowy, and Foggy.

                        Every correctAnswer must match the clues clearly.
                        Return valid JSON only.
                        """;
                case "COMPLETE_MISSING_WEATHER_DESCRIPTIONS":
                    return """
                        Generate a worksheet about completing missing words in weather descriptions.

                        Create exactly 5 questions.

                        Each question must contain:
                        - sentence: A short weather-related sentence containing exactly one blank.
                        - hint: A simple clue that helps the child identify the missing word.
                        - missingWord: The complete word that belongs in the blank.

                        Requirements:
                        1. Use common weather vocabulary such as sunny, rainy, cloudy,
                           windy, stormy, foggy, snowy, hot, and cold.
                        2. Each sentence must have exactly one missing word.
                        3. Represent the blank using ______.
                        4. The missing word must fit grammatically and meaningfully.
                        5. The hint must help identify the answer without directly revealing it.
                        6. Use simple, age-appropriate language.
                        7. Include different weather conditions and avoid repeating the same word.
                        8. Avoid ambiguous sentences with multiple possible answers.
                        9. Do not use scientifically incorrect weather descriptions.

                        Return questionData in this format:
                        {
                          "instruction": "Read each sentence and complete it with the correct weather word.",
                          "questions": [
                            {
                              "sentence": "The Sun shines brightly on a ______ day.",
                              "hint": "The opposite of rainy",
                              "missingWord": "sunny"
                            },
                            {
                              "sentence": "We use umbrellas when it is ______.",
                              "hint": "Water falls from clouds",
                              "missingWord": "rainy"
                            }
                          ]
                        }

                        correctAnswer must be a JSON array containing the missingWord
                        for each question, in the same order.

                        Every correctAnswer must exactly match its question's missingWord.
                        Return valid JSON only.
                        """;
                case "SOLVE_WEATHER_BASED_RIDDLES":
                    return """
                        Generate a weather-based riddles worksheet.

                        Create exactly 5 questions.

                        Each question must contain:
                        - riddle: A short riddle describing one weather condition.
                        - hint: A simple additional clue to help identify the answer.

                        Requirements:
                        1. Use common weather conditions such as Sunny, Rainy, Cloudy,
                           Windy, Stormy, Foggy, Snowy, Hot, and Cold.
                        2. Each riddle must have exactly ONE clear and correct answer.
                        3. Do not directly reveal the weather condition in the riddle.
                        4. Use simple words, short sentences, and child-friendly language.
                        5. Use real weather characteristics.
                        6. Avoid confusing clues that could describe multiple conditions.
                        7. Do not use imaginary or scientifically incorrect descriptions.
                        8. Use different weather conditions across all five questions.
                        9. The hint must support the answer without directly giving it away.

                        Return questionData in this format:
                        {
                          "instruction": "Read each riddle and guess the correct weather condition.",
                          "questions": [
                            {
                              "riddle": "I shine brightly in the sky. I make the day warm. People may wear sunglasses when I appear. What am I?",
                              "hint": "You can see me clearly during a bright day."
                            },
                            {
                              "riddle": "I fall from dark clouds. I make roads and gardens wet. People often carry umbrellas when I come. What am I?",
                              "hint": "You may see puddles after I arrive."
                            }
                          ]
                        }

                        correctAnswer must be a JSON array containing one weather-condition
                        name for each riddle, in the same order.

                        Use consistent answer names such as Sunny, Rainy, Cloudy, Windy,
                        Stormy, Foggy, Snowy, Hot, and Cold.

                        Every correctAnswer must match its riddle and hint.
                        Return valid JSON only.
                        """;
                case "IDENTIFY_FESTIVALS_USING_CULTURAL_CLUE":
                    return """
                        Generate an Indian festivals identification worksheet using cultural clues.

                        Create exactly 5 questions.

                        Each question must contain:
                        - clues: An array of exactly 3 short cultural clues.

                        Requirements:
                        1. Use well-known Indian festivals such as Diwali, Holi, Eid,
                           Christmas, Pongal, Onam, Baisakhi, Navratri, Ganesh Chaturthi,
                           and Makar Sankranti.
                        2. Each question must have exactly ONE identifiable festival as its answer.
                        3. Use cultural practices, decorations, traditional foods, celebrations,
                           or common customs as clues.
                        4. Do not directly mention the festival name in its clues.
                        5. Use simple, child-friendly language.
                        6. Make all three clues relevant to the same festival.
                        7. Avoid clues that could reasonably identify multiple festivals.
                        8. Do not make unsupported claims about religious or cultural practices.
                        9. Use different festivals across all five questions.
                        10. Respect India's cultural and religious diversity.

                        Return questionData in this format:
                        {
                          "instruction": "Read all three cultural clues and identify the festival.",
                          "questions": [
                            {
                              "clues": [
                                "People decorate their homes with lamps.",
                                "Families make colourful rangoli designs.",
                                "People celebrate the victory of light over darkness."
                              ]
                            }
                          ]
                        }

                        correctAnswer must be a JSON array containing exactly 5 festival names
                        in the same order as the questions.

                        Use clear festival names such as Diwali, Holi, Pongal, Onam,
                        Baisakhi, Eid, Christmas, Navratri, or Ganesh Chaturthi.

                        Ensure every answer matches all three clues of its question.
                        Return valid JSON only.
                        """;
                case "MATCH_FEST_WITH_THEIR_STATE_OF_ORIGIN":
                    return """
                          Generate an Indian festivals and states matching worksheet.

                          Create exactly 5 questions.

                          Each question must contain:
                          - festival: Name of an Indian festival.
                          - options: An array of exactly 3 Indian state names.

                          Requirements:
                          1. Use festivals with a well-known and clear regional association.
                          2. Use examples such as:
                             - Onam – Kerala
                             - Bihu – Assam
                             - Pongal – Tamil Nadu
                             - Baisakhi – Punjab
                             - Nuakhai – Odisha
                             - Losar – Ladakh
                          3. Each question must have exactly ONE correct state among its options.
                          4. Include the correct state and two plausible but incorrect state options.
                          5. Do not repeat festivals in the same worksheet.
                          6. Shuffle the position of the correct option.
                          7. Use only real Indian state names, not cities or countries.
                          8. Use simple, child-friendly language.
                          9. Avoid claiming that a festival belongs exclusively to one state.
                             Ask which state is especially associated with the festival.
                          10. Ensure the answer is culturally accurate.

                          Return questionData in this format:
                          {
                            "instruction": "Read each festival name and select the state especially associated with it.",
                            "questions": [
                              {
                                "festival": "Onam",
                                "options": ["Kerala", "Punjab", "Assam"]
                              }
                            ]
                          }

                          correctAnswer must be a JSON array containing the correct state name
                          for each festival, in the same order as the questions.

                          The correct answer must appear exactly once in that question's options.
                          Return valid JSON only.
                        """;
                case "IDENTIFY_CULTURAL_TREDITIONS_FROM_DES":
                    return """
                        Generate an Indian cultural traditions identification worksheet.

                        Create exactly 5 questions.

                        Each question must contain:
                        - description: A short description of one Indian cultural tradition.
                        - hint: An additional simple clue that helps identify the tradition.

                        Requirements:
                        1. Use well-known Indian cultural traditions such as:
                           - Garba
                           - Dandiya Raas
                           - Rangoli
                           - Mehndi
                           - Yoga
                           - Kathak
                           - Bharatanatyam
                           - Bhangra
                           - Ghoomar
                           - Onam Pookalam
                        2. Each question must have exactly ONE clear answer.
                        3. Describe the tradition using its activities, movements, materials,
                           purpose, or cultural practices.
                        4. Do not directly reveal the tradition name in the description or hint.
                        5. Use simple, child-friendly language.
                        6. Use different traditions across all five questions.
                        7. Avoid confusing descriptions that could identify multiple traditions.
                        8. Do not make unsupported claims about cultural or religious practices.
                        9. Respect India's cultural diversity.
                        10. Keep descriptions factually accurate.

                        Return questionData in this format:
                        {
                          "instruction": "Read each description and identify the Indian cultural tradition.",
                          "questions": [
                            {
                              "description": "People form a circle and perform energetic dance steps during Navratri, often using colourful sticks.",
                              "hint": "Dancers tap decorated sticks together while dancing.",
                              "traditionName": "Dandiya Raas"
                            }
                          ]
                        }

                        correctAnswer must be a JSON array containing exactly 5 tradition names
                        in the same order as the questions.

                        Use clear, commonly accepted tradition names.
                        The traditionName field must match the corresponding correctAnswer.
                        Ensure each description and hint point to the same answer.
                        Return valid JSON only.
                        """;
                case "SOLVE_FEST_BASED_CULTURAL_QUE":
                    return """
                        Generate an Indian festival-based cultural questions worksheet.

                        Create exactly 5 questions.

                        Each question must contain:
                        - situation: A short festival-related situation.
                        - question: A clear question based on that situation.
                        - options: An array of exactly 3 possible answers.

                        Requirements:
                        1. Cover different Indian festivals and cultural celebrations.
                        2. Use festivals such as Diwali, Holi, Eid, Christmas, Pongal,
                           Onam, Baisakhi, Navratri, and Ganesh Chaturthi.
                        3. Include situations about traditional foods, decorations,
                           celebrations, clothing, customs, and cultural activities.
                        4. Each question must have exactly ONE correct answer.
                        5. The two incorrect options must be plausible but clearly incorrect.
                        6. Shuffle the correct option position.
                        7. Use simple, child-friendly language.
                        8. Respect religious and cultural diversity.
                        9. Do not assume that every family celebrates the same festivals
                           or follows identical traditions.
                        10. Keep all cultural information accurate.
                        11. Do not repeat the same festival in all questions.

                        Return questionData in this format:
                        {
                          "instruction": "Read each situation carefully and choose the most suitable answer.",
                          "questions": [
                            {
                              "situation": "A family is decorating their home with colourful rangoli and lighting small lamps for a festival.",
                              "question": "Which festival is commonly associated with these celebrations?",
                              "options": ["Diwali", "Baisakhi", "Onam"]
                            }
                          ]
                        }

                        correctAnswer must be a JSON array containing exactly 5 correct
                        option texts in the same order as the questions.

                        Every correct answer must appear exactly once in its question's options.
                        Ensure the answer is supported by the situation and question.
                        Return valid JSON only.
                        """;
                case "COMPLETE_MISSING_STATE_AND_CAPITAL_INFO":
                    return """
                        Generate an Indian states and capitals completion worksheet.

                        Create exactly 5 questions.

                        Each question must contain:
                        - state: The name of an Indian state.
                        - sentence: A sentence with one blank for the missing capital.
                        - hint: A simple clue about the capital city.

                        Requirements:
                        1. Use only Indian states, not Union Territories.
                        2. Use well-established state-capital pairs, such as:
                           - Gujarat – Gandhinagar
                           - Rajasthan – Jaipur
                           - Maharashtra – Mumbai
                           - Kerala – Thiruvananthapuram
                           - Assam – Dispur
                           - Goa – Panaji
                           - Bihar – Patna
                           - Sikkim – Gangtok
                        3. Use five different states.
                        4. Each sentence must contain exactly one blank represented by ______.
                        5. The missing word must be the capital city of the given state.
                        6. The hint should help identify the capital without directly giving
                           its name.
                        7. Use simple, child-friendly language.
                        8. Avoid states with seasonal or disputed capital arrangements.
                        9. Do not use Chandigarh because it is the shared capital of two states.
                        10. Ensure every state-capital pair is factually correct.

                        Return questionData in this format:
                        {
                          "instruction": "Complete each sentence by writing the correct capital city.",
                          "questions": [
                            {
                              "state": "Gujarat",
                              "sentence": "The capital of Gujarat is ______.",
                              "hint": "This city is known for the Akshardham Temple."
                            }
                          ]
                        }

                        correctAnswer must be a JSON array containing exactly 5 capital
                        city names in the same order as the questions.

                        The answer must be only the capital name, without extra explanation.
                        Ensure every answer matches the state in its question.
                        Return valid JSON only.
                        """;
                case "FIND_INCORRECT_STATE_AND_CAPITAL_RELATIONSHIP":
                    return """
                    Generate an Indian states and capitals relationship worksheet.

                    Create exactly 5 questions.

                    Each question must contain:
                    - state: Name of an Indian state.
                    - capital: A city presented as its capital.
                    - hint: A short clue to help children think about the relationship.

                    Requirements:
                    1. Use only Indian states, not Union Territories.
                    2. Use factually correct state-capital information.
                    3. Create exactly 3 correct state-capital pairs and 2 incorrect pairs.
                    4. For an incorrect pair, use a real Indian city that is NOT the
                       capital of the displayed state.
                    5. Do not use Chandigarh or Union Territory capitals.
                    6. Use five different states.
                    7. Make incorrect pairs clearly distinguishable.
                    8. Use simple, child-friendly language.
                    9. Do not use seasonal or disputed capital arrangements.
                    10. The hint should encourage checking the relationship without
                        directly revealing whether it is correct.
                    11. Do not include the answer status in questionData.

                    Return questionData in this format:
                    {
                      "instruction": "Read each state and capital pair. Decide whether the pair is correct or incorrect.",
                      "questions": [
                        {
                          "state": "Gujarat",
                          "capital": "Gandhinagar",
                          "hint": "Think about the capital city of Gujarat."
                        },
                        {
                          "state": "Rajasthan",
                          "capital": "Udaipur",
                          "hint": "Remember the capital city of Rajasthan."
                        }
                      ]
                    }

                    correctAnswer must be a JSON array of exactly 5 strings.
                    Each answer must be either "Correct" or "Incorrect", in question order.
                    There must be exactly 3 "Correct" answers and exactly 2 "Incorrect" answers.

                    Ensure each status matches the actual state-capital relationship.
                    Return valid JSON only.
                    """;
                case "IDENTIFY_NATIONAL_SYMBOLS_USING_WRITTEN_CLUE":
                    return """
                        Generate exactly 5 questions for identifying official national symbols of India using written clues.

                        For every question:
                        - Provide exactly 3 short, clear clues.
                        - Each clue must describe the national symbol without directly naming it.
                        - Use simple language suitable for children.
                        - Make the clues specific enough to identify only one national symbol.
                        - Use different national symbols in all 5 questions.
                        - Use only accurate and officially recognized national symbols of India.

                        Suitable symbols include:
                        - National Animal: Bengal Tiger
                        - National Bird: Indian Peacock
                        - National Flower: Lotus
                        - National Tree: Banyan Tree
                        - National Fruit: Mango
                        - National Aquatic Animal: Ganges River Dolphin
                        - National Anthem: Jana Gana Mana
                        - National Song: Vande Mataram
                        - National Flag: Indian Tricolour
                        - National Emblem: Lion Capital of Ashoka

                        Do not describe hockey as India's national sport because India has no officially declared national sport.

                        Return questionData in this exact structure:
                        {
                          "instruction": "Read the clues and write the name of the correct national symbol of India.",
                          "questions": [
                            {
                              "clues": [
                                "Clue one",
                                "Clue two",
                                "Clue three"
                              ]
                            }
                          ]
                        }

                        Return correctAnswer as a JSON array containing exactly 5 national symbol names in the same order as the questions.

                        Each answer must be a simple string, not an object.
                        Do not include explanations or additional text outside the required JSON.
                        """;
                case "COMPLETE_MISSING_NATIONAL_SYMBOL_NAME":
                    return """
                        Generate exactly 5 questions about Indian national symbols.

                        For every question:
                        - Show the name of a national symbol with some letters replaced by underscores.
                        - Include a short hint to help identify the symbol.
                        - Include the number of missing letters.
                        - Use a different national symbol in each question.
                        - Use only accurate and officially recognized national symbols of India.
                        - Keep words and hints suitable for children.

                        Suitable answers include:
                        - TIGER
                        - PEACOCK
                        - LOTUS
                        - BANYAN TREE
                        - MANGO
                        - GANGES RIVER DOLPHIN
                        - JANA GANA MANA
                        - VANDE MATARAM
                        - INDIAN FLAG
                        - LION CAPITAL OF ASHOKA

                        Do not describe hockey as India's national sport because India has no officially declared national sport.

                        Return questionData in this exact structure:
                        {
                          "instruction": "Complete the missing letters to identify each national symbol of India.",
                          "questions": [
                            {
                              "wordWithMissingLetters": "T_G_R",
                              "hint": "It is India's national animal.",
                              "missingLetterCount": 2
                            }
                          ]
                        }

                        Return correctAnswer as a JSON array containing exactly 5 complete answers in the same order as the questions.

                        Each answer must be a simple string, not an object.
                        Do not include explanations or additional text outside the required JSON.
                        """;
                case "SOLVE_NATIONAL_SYMBOL_RIDDLES":
                    return """
                        Generate exactly 5 riddles about India's national symbols.

                        For every question:
                        - Write one short and interesting riddle.
                        - Include one helpful hint.
                        - The riddle must describe one clearly identifiable national symbol.
                        - Use a different national symbol for every question.
                        - Use simple language suitable for children.
                        - Use only accurate and officially recognized national symbols of India.

                        Suitable answers include:
                        - Bengal Tiger (National Animal)
                        - Indian Peacock (National Bird)
                        - Lotus (National Flower)
                        - Banyan Tree (National Tree)
                        - Mango (National Fruit)
                        - Ganges River Dolphin (National Aquatic Animal)
                        - Jana Gana Mana (National Anthem)
                        - Vande Mataram (National Song)
                        - Indian National Flag
                        - Lion Capital of Ashoka (National Emblem)

                        Do not describe hockey as India's national sport because India has no officially declared national sport.

                        Return questionData in this exact structure:
                        {
                          "instruction": "Read each riddle and write the correct national symbol.",
                          "questions": [
                            {
                              "riddle": "I am India's national bird. I have colourful feathers and spread my beautiful tail. Who am I?",
                              "hint": "I am known for my colourful feathers."
                            }
                          ]
                        }

                        Return correctAnswer as a JSON array containing exactly 5 answers in the same order as the questions.

                        Each answer must be a simple string, not an object.
                        Do not include explanations or additional text outside the required JSON.
                        """;
                case "MATCH_NATIONAL_WITH_THEIR_DES":
                    return """
                        Generate exactly 5 matching questions about India's national symbols.

                        For every question:
                        - Show the name of one national symbol.
                        - Provide exactly 3 description options.
                        - Only one option must correctly describe that symbol.
                        - The other two descriptions must be incorrect but believable.
                        - Use a different national symbol in every question.
                        - Keep descriptions short and easy for children to understand.
                        - Use only accurate and officially recognized national symbols of India.

                        Suitable symbols include:
                        - Bengal Tiger (National Animal)
                        - Indian Peacock (National Bird)
                        - Lotus (National Flower)
                        - Banyan Tree (National Tree)
                        - Mango (National Fruit)
                        - Ganges River Dolphin (National Aquatic Animal)
                        - Jana Gana Mana (National Anthem)
                        - Vande Mataram (National Song)
                        - Indian National Flag
                        - Lion Capital of Ashoka (National Emblem)

                        Do not describe hockey as India's national sport because India has no officially declared national sport.

                        Make sure the correct description appears at different option positions across the questions.

                        Return questionData in this exact structure:
                        {
                          "instruction": "Match each national symbol with its correct description.",
                          "questions": [
                            {
                              "symbol": "Indian Peacock",
                              "options": [
                                "India's national bird, known for its colourful feathers.",
                                "India's national flower that grows in water.",
                                "India's national animal that has stripes."
                              ]
                            }
                          ]
                        }

                        Return correctAnswer as a JSON array containing exactly 5 correct description strings in the same order as the questions.

                        Each answer must exactly match one of the options for its question.
                        Do not include explanations or additional text outside the required JSON.
                        """;
                case "MATCH_INDIAN_STATES_WITH_THEIR_CAPITALS":
                    return """
                        Generate exactly 5 matching questions about Indian states and their capitals.

                        For every question:
                        - Show the name of one Indian state.
                        - Provide exactly 3 capital city options.
                        - Only one option must be the correct capital of that state.
                        - The other two options must be real Indian cities but not the correct capital.
                        - Use 5 different Indian states.
                        - Do not include Union Territories as states.
                        - Use simple and accurate information suitable for children.
                        - Use the current, officially recognized state capitals.
                        - Avoid disputed or seasonal capital arrangements.

                        Examples of valid state-capital pairs:
                        - Gujarat - Gandhinagar
                        - Rajasthan - Jaipur
                        - Maharashtra - Mumbai
                        - Kerala - Thiruvananthapuram
                        - Assam - Dispur
                        - Karnataka - Bengaluru
                        - Tamil Nadu - Chennai
                        - Odisha - Bhubaneswar
                        - Bihar - Patna
                        - Goa - Panaji

                        Make sure the correct capital appears at different option positions across the questions.

                        Return questionData in this exact structure:
                        {
                          "instruction": "Choose the correct capital city for each Indian state.",
                          "questions": [
                            {
                              "state": "Gujarat",
                              "options": [
                                "Jaipur",
                                "Gandhinagar",
                                "Mumbai"
                              ]
                            }
                          ]
                        }

                        Return correctAnswer as a JSON array containing exactly 5 correct capital city names in the same order as the questions.

                        Each answer must exactly match one of the options for its question.
                        Do not include explanations or additional text outside the required JSON.
                        """;
                default:

                    return """
                        Create questions according to the selected
                        question type name and description.

                        Use a suitable questionData JSON object containing
                        all information required to display and answer
                        the question.

                        Rules:
                        1. Follow the selected question type.
                        2. Respect the selected learning level and difficulty.
                        3. Generate original and meaningful questions.
                        4. Ensure every correct answer is accurate.
                        5. Return valid JSON only.
                        """;
            }
        }
    }
}
