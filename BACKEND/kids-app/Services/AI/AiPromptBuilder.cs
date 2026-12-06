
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

                        QUESTION DATA RULES:
                        - Provide a short instruction.
                        - Include exactly 5 fill-in-the-blank sentences.
                        - Each sentence must have exactly one missing word.
                        - Use simple sentences about protecting the environment.
                        - Cover topics such as saving water, saving electricity, planting trees,
                          reducing waste and keeping surroundings clean.
                        - Include a helpful word bank containing the correct answers.
                        - The word bank must contain exactly 5 words.
                        - Shuffle the word bank so answers are not in sentence order.
                        - Do not use the same answer more than once.

                        QUESTION DATA FORMAT:
                        {
                          "instruction": "Complete each sentence using a word from the word bank.",
                          "wordBank": [
                            "trees",
                            "water",
                            "electricity",
                            "dustbin",
                            "reuse"
                          ],
                          "sentences": [
                            "We should save ______ every day.",
                            "We should plant more ______.",
                            "We should switch off lights to save ______.",
                            "We should put waste in a ______.",
                            "We should ______ old materials instead of throwing them away."
                          ]
                        }

                        CORRECT ANSWER RULES:
                        - Return a JSON array of exactly 5 strings.
                        - Answers must follow the same order as sentences.
                        - Each answer must exactly fill its corresponding blank.
                        - Every answer must appear in the word bank.
                        - Use lowercase words unless the sentence requires otherwise.

                        CORRECT ANSWER EXAMPLE:
                        ["water", "trees", "electricity", "dustbin", "reuse"]

                        IMPORTANT:
                        - Return valid JSON only.
                        - Do not include explanations outside the JSON.
                        - Follow the overall question count, learning level and difficulty provided in the main prompt.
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
