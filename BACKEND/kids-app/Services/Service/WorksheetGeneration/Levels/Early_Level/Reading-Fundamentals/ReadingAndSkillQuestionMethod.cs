using kids_app.Models;
using kids_app.Services.Configurations.Reading;

namespace kids_app.Services
{
    public partial class EarlyLevelWorksheetGenerationService
    {


        private GeneratedQuestion GeneratePhonemeQuestion(int questionNumber,int questionTypeId,string code,int levelId,int difficultyId,HashSet<string>? usedGameCombinations = null)
        {
            var optionCount = PhonemeDifficultyConfig.GetOptionCount(levelId, difficultyId);
            var phonemeCount = PhonemeDifficultyConfig.GetPhonemeCount(levelId, difficultyId);

            var templates = code switch
            {
                "IDENTIFY_SOUND_DIFF" => new[]
                {
            new { Question = "Which word starts with a different sound?", Words = new[] { "sun", "sock", "moon", "sand" }, Answer = "moon", Hint = "Listen to the first sound.", Explanation = "Moon starts with /m/. The other words start with /s/." },
            new { Question = "Which word starts with a different sound?", Words = new[] { "cat", "cup", "dog", "cake" }, Answer = "dog", Hint = "Say each word aloud.", Explanation = "Dog starts with /d/. The other words start with /k/." },
            new { Question = "Which word ends with a different sound?", Words = new[] { "hat", "bat", "sun", "cat" }, Answer = "sun", Hint = "Listen to the last sound.", Explanation = "Sun ends with /n/. The other words end with /t/." },
            new { Question = "Which word has a different middle vowel sound?", Words = new[] { "bed", "red", "pig", "fed" }, Answer = "pig", Hint = "Listen to the vowel sound.", Explanation = "Pig has the short /i/ sound. The other words have the short /e/ sound." },
            new { Question = "Which word starts with a different sound?", Words = new[] { "fish", "fan", "van", "frog" }, Answer = "van", Hint = "Listen to the first sound.", Explanation = "Van starts with /v/. The other words start with /f/." },
            new { Question = "Which word ends with a different sound?", Words = new[] { "map", "cap", "dog", "tap" }, Answer = "dog", Hint = "Listen to the ending sound.", Explanation = "Dog ends with /g/. The other words end with /p/." },
            new { Question = "Which word starts with a different sound?", Words = new[] { "ball", "bell", "kite", "book" }, Answer = "kite", Hint = "Listen to the first sound.", Explanation = "Kite starts with /k/. The other words start with /b/." },
            new { Question = "Which word has a different middle vowel sound?", Words = new[] { "hot", "pot", "sit", "dot" }, Answer = "sit", Hint = "Listen to the middle sound.", Explanation = "Sit has the short /i/ sound. The others have the short /o/ sound." }
        },

                "BLEND_PHONEMES" => new[]
                {
            new { Question = "Blend these sounds to make a word.", Words = new[] { "/c/", "/a/", "/t/" }, Answer = "cat", Hint = "Say the sounds slowly, then join them.", Explanation = "/c/ + /a/ + /t/ makes cat." },
            new { Question = "Blend these sounds to make a word.", Words = new[] { "/d/", "/o/", "/g/" }, Answer = "dog", Hint = "Join the three sounds.", Explanation = "/d/ + /o/ + /g/ makes dog." },
            new { Question = "Blend these sounds to make a word.", Words = new[] { "/s/", "/u/", "/n/" }, Answer = "sun", Hint = "Say each sound and blend them.", Explanation = "/s/ + /u/ + /n/ makes sun." },
            new { Question = "Blend these sounds to make a word.", Words = new[] { "/p/", "/i/", "/g/" }, Answer = "pig", Hint = "Join the sounds together.", Explanation = "/p/ + /i/ + /g/ makes pig." },
            new { Question = "Blend these sounds to make a word.", Words = new[] { "/m/", "/a/", "/p/" }, Answer = "map", Hint = "Say the sounds without long pauses.", Explanation = "/m/ + /a/ + /p/ makes map." },
            new { Question = "Blend these sounds to make a word.", Words = new[] { "/b/", "/e/", "/d/" }, Answer = "bed", Hint = "Blend the beginning, middle and ending sounds.", Explanation = "/b/ + /e/ + /d/ makes bed." },
            new { Question = "Blend these sounds to make a word.", Words = new[] { "/f/", "/i/", "/sh/" }, Answer = "fish", Hint = "The last sound is /sh/.", Explanation = "/f/ + /i/ + /sh/ makes fish." },
            new { Question = "Blend these sounds to make a word.", Words = new[] { "/sh/", "/i/", "/p/" }, Answer = "ship", Hint = "The first sound is /sh/.", Explanation = "/sh/ + /i/ + /p/ makes ship." }
        },

                "SEGMENT_PHONEMES" => new[]
                {
            new { Question = "Break the word into its individual sounds.", Words = new[] { "cat" }, Answer = "/c/ /a/ /t/", Hint = "Say the word slowly.", Explanation = "Cat has three sounds: /c/, /a/, /t/." },
            new { Question = "Break the word into its individual sounds.", Words = new[] { "dog" }, Answer = "/d/ /o/ /g/", Hint = "Listen for each sound.", Explanation = "Dog has three sounds: /d/, /o/, /g/." },
            new { Question = "Break the word into its individual sounds.", Words = new[] { "sun" }, Answer = "/s/ /u/ /n/", Hint = "Say each sound separately.", Explanation = "Sun has three sounds: /s/, /u/, /n/." },
            new { Question = "Break the word into its individual sounds.", Words = new[] { "fish" }, Answer = "/f/ /i/ /sh/", Hint = "Remember that sh is one sound.", Explanation = "Fish has three sounds: /f/, /i/, /sh/." },
            new { Question = "Break the word into its individual sounds.", Words = new[] { "ship" }, Answer = "/sh/ /i/ /p/", Hint = "Listen carefully to the first sound.", Explanation = "Ship has three sounds: /sh/, /i/, /p/." },
            new { Question = "Break the word into its individual sounds.", Words = new[] { "map" }, Answer = "/m/ /a/ /p/", Hint = "Say the word slowly.", Explanation = "Map has three sounds: /m/, /a/, /p/." },
            new { Question = "Break the word into its individual sounds.", Words = new[] { "bed" }, Answer = "/b/ /e/ /d/", Hint = "Listen to the beginning, middle and end.", Explanation = "Bed has three sounds: /b/, /e/, /d/." },
            new { Question = "Break the word into its individual sounds.", Words = new[] { "frog" }, Answer = "/f/ /r/ /o/ /g/", Hint = "The beginning has two consonant sounds.", Explanation = "Frog has four sounds: /f/, /r/, /o/, /g/." }
        },

                _ => throw new InvalidOperationException(
                    $"Unsupported phoneme question code: {code}")
            };

            var available = templates
                .Where(t =>
                    usedGameCombinations == null ||
                    !usedGameCombinations.Contains(
                        $"{code}:{string.Join("-", t.Words)}"))
                .ToList();

            if (available.Count == 0)
                available = templates.ToList();

            var selected = available[Random.Shared.Next(available.Count)];

            usedGameCombinations?.Add(
                $"{code}:{string.Join("-", selected.Words)}");

            // Existing phonics audio files in public/sounds/phonics.
            var audioFiles = new Dictionary<string, string>(
                StringComparer.OrdinalIgnoreCase)
            {
                ["/m/"] = "m.wav",
                ["/a/"] = "a.wav",
                ["/p/"] = "p.wav",
                ["/sh/"] = "sh.wav",
                ["/i/"] = "i.wav",
                ["/f/"] = "f.wav",
                ["/r/"] = "r.wav",
                ["/o/"] = "o.wav",
                ["/g/"] = "g.wav",
                ["/k/"] = "k.wav",
                ["/c/"] = "k.wav",
                ["/b/"] = "b.wav",
                ["/t/"] = "t.wav",
                ["/ai/"] = "ai.wav",
                ["/n/"] = "n.wav",
                ["/u/"] = "u.wav",
                ["/l/"] = "l.wav",
                ["/s/"] = "s.wav",
                ["/z/"] = "z.wav",
                ["/v/"] = "v.wav",
                ["/e/"] = "e.wav",
                ["/d/"] = "d.wav",
                ["/or/"] = "or.wav"
            };

            // For IDENTIFY_SOUND_DIFF, each word is paired with
            // the phoneme that the child needs to compare.
            var wordPhonemes = new Dictionary<string, string>(
                StringComparer.OrdinalIgnoreCase)
            {
                ["sun"] = "/s/",
                ["sock"] = "/s/",
                ["moon"] = "/m/",
                ["sand"] = "/s/",

                ["cat"] = "/k/",
                ["cup"] = "/k/",
                ["dog"] = "/d/",
                ["cake"] = "/k/",

                ["hat"] = "/t/",
                ["bat"] = "/t/",

                ["bed"] = "/e/",
                ["red"] = "/e/",
                ["pig"] = "/i/",
                ["fed"] = "/e/",

                ["fish"] = "/f/",
                ["fan"] = "/f/",
                ["van"] = "/v/",
                ["frog"] = "/f/",

                ["map"] = "/p/",
                ["cap"] = "/p/",
                ["tap"] = "/p/",

                ["ball"] = "/b/",
                ["bell"] = "/b/",
                ["kite"] = "/k/",
                ["book"] = "/b/",

                ["hot"] = "/o/",
                ["pot"] = "/o/",
                ["sit"] = "/i/",
                ["dot"] = "/o/"
            };

            // Build clickable sound items for every question type.
            var soundItems = selected.Words
                .Select(word =>
                {
                    string soundText;

                    if (code == "IDENTIFY_SOUND_DIFF")
                    {
                        soundText = wordPhonemes.TryGetValue(
                            word, out var mappedSound)
                            ? mappedSound
                            : string.Empty;
                    }
                    else
                    {
                        soundText = word;
                    }

                    var audioUrl = !string.IsNullOrWhiteSpace(soundText) &&
                                   audioFiles.TryGetValue(
                                       soundText, out var audioFile)
                        ? $"/sounds/phonics/{audioFile}"
                        : null;

                    return new
                    {
                        Label = word,
                        Text = soundText,
                        AudioUrl = audioUrl
                    };
                })
                .ToArray();

            // Ensure the correct word is always present in the options.
            var options = Array.Empty<string>();

            if (code == "IDENTIFY_SOUND_DIFF")
            {
                var count = Math.Clamp(
                    optionCount,
                    2,
                    selected.Words.Length);

                var optionList = selected.Words
                    .OrderBy(_ => Random.Shared.Next())
                    .Take(count)
                    .ToList();

                if (!optionList.Contains(
                        selected.Answer,
                        StringComparer.OrdinalIgnoreCase))
                {
                    optionList[^1] = selected.Answer;
                }

                options = optionList
                    .OrderBy(_ => Random.Shared.Next())
                    .ToArray();
            }

            var data = new
            {
                QuestionKind = code,
                Question = selected.Question,
                Words = selected.Words,
                SoundItems = soundItems,
                Options = options,
                Hint = selected.Hint,
                Explanation = selected.Explanation,
                PhonemeCount = phonemeCount
            };

            return CreateQuestion(
                questionNumber,
                questionTypeId,
                selected.Question,
                System.Text.Json.JsonSerializer.Serialize(data),
                selected.Answer);
        }

        private sealed class SyllableTemplate
        {
            public string Word { get; set; } = string.Empty;
            public string[] Parts { get; set; } = Array.Empty<string>();
            public int Count { get; set; }
            public string Stress { get; set; } = string.Empty;
            public string Hint { get; set; } = string.Empty;
            public string Explanation { get; set; } = string.Empty;
        }

        private GeneratedQuestion GenerateSyllableQuestion(int questionNumber,int questionTypeId,string code,int levelId,int difficultyId,HashSet<string>? usedGameCombinations = null)
        {
            var optionCount = SyllableDifficultyConfig.GetOptionCount(
                levelId,
                difficultyId);

            optionCount = Math.Clamp(optionCount, 2, 5);

            SyllableTemplate[] templates = code switch
            {
                "COUNT_SYLLABLES" => new SyllableTemplate[]
                {
            new() { Word = "cat", Parts = new[] { "cat" }, Count = 1, Stress = "CAT", Hint = "Say the word slowly.", Explanation = "Cat has one syllable." },
            new() { Word = "apple", Parts = new[] { "ap", "ple" }, Count = 2, Stress = "AP-ple", Hint = "Clap once for each beat.", Explanation = "Apple has two syllables: ap-ple." },
            new() { Word = "banana", Parts = new[] { "ba", "na", "na" }, Count = 3, Stress = "ba-NA-na", Hint = "Listen for three vowel beats.", Explanation = "Banana has three syllables." },
            new() { Word = "elephant", Parts = new[] { "el", "e", "phant" }, Count = 3, Stress = "EL-e-phant", Hint = "Clap as you say each part.", Explanation = "Elephant has three syllables." },
            new() { Word = "butterfly", Parts = new[] { "but", "ter", "fly" }, Count = 3, Stress = "BUT-ter-fly", Hint = "Say the word slowly.", Explanation = "Butterfly has three syllables." },
            new() { Word = "computer", Parts = new[] { "com", "pu", "ter" }, Count = 3, Stress = "com-PU-ter", Hint = "Listen for the strongest beat.", Explanation = "Computer has three syllables." },
            new() { Word = "umbrella", Parts = new[] { "um", "brel", "la" }, Count = 3, Stress = "um-BREL-la", Hint = "Clap each spoken part.", Explanation = "Umbrella has three syllables." },
            new() { Word = "education", Parts = new[] { "ed", "u", "ca", "tion" }, Count = 4, Stress = "ed-u-CA-tion", Hint = "Listen carefully to all four beats.", Explanation = "Education has four syllables." }
                },

                "DIVIDE_WORDS_INTO_SYLLABLES" => new SyllableTemplate[]
                {
            new() { Word = "rabbit", Parts = new[] { "rab", "bit" }, Count = 2, Stress = "RAB-bit", Hint = "Find the two spoken beats.", Explanation = "Rabbit divides into rab-bit." },
            new() { Word = "tiger", Parts = new[] { "ti", "ger" }, Count = 2, Stress = "TI-ger", Hint = "Say each part separately.", Explanation = "Tiger divides into ti-ger." },
            new() { Word = "pencil", Parts = new[] { "pen", "cil" }, Count = 2, Stress = "PEN-cil", Hint = "Clap for each syllable.", Explanation = "Pencil divides into pen-cil." },
            new() { Word = "banana", Parts = new[] { "ba", "na", "na" }, Count = 3, Stress = "ba-NA-na", Hint = "Listen for three parts.", Explanation = "Banana divides into ba-na-na." },
            new() { Word = "tomato", Parts = new[] { "to", "ma", "to" }, Count = 3, Stress = "to-MA-to", Hint = "Say the word slowly.", Explanation = "Tomato divides into to-ma-to." },
            new() { Word = "dinosaur", Parts = new[] { "di", "no", "saur" }, Count = 3, Stress = "DI-no-saur", Hint = "Find each spoken beat.", Explanation = "Dinosaur divides into di-no-saur." },
            new() { Word = "alligator", Parts = new[] { "al", "li", "ga", "tor" }, Count = 4, Stress = "AL-li-ga-tor", Hint = "Listen for four parts.", Explanation = "Alligator divides into al-li-ga-tor." },
            new() { Word = "helicopter", Parts = new[] { "hel", "i", "cop", "ter" }, Count = 4, Stress = "HEL-i-cop-ter", Hint = "Clap four times as you say it.", Explanation = "Helicopter divides into hel-i-cop-ter." }
                },

                "IDENTIFY_STRESS_PATTERNS" => new SyllableTemplate[]
                {
            new() { Word = "apple", Parts = new[] { "AP", "ple" }, Count = 2, Stress = "AP-ple", Hint = "Which syllable sounds strongest?", Explanation = "Apple has stress on the first syllable." },
            new() { Word = "tiger", Parts = new[] { "TI", "ger" }, Count = 2, Stress = "TI-ger", Hint = "Listen to the first beat.", Explanation = "Tiger has stress on the first syllable." },
            new() { Word = "banana", Parts = new[] { "ba", "NA", "na" }, Count = 3, Stress = "ba-NA-na", Hint = "Listen for the strongest middle beat.", Explanation = "Banana has stress on the second syllable." },
            new() { Word = "computer", Parts = new[] { "com", "PU", "ter" }, Count = 3, Stress = "com-PU-ter", Hint = "Which part sounds strongest?", Explanation = "Computer has stress on the second syllable." },
            new() { Word = "elephant", Parts = new[] { "EL", "e", "phant" }, Count = 3, Stress = "EL-e-phant", Hint = "Listen to the first beat.", Explanation = "Elephant has stress on the first syllable." },
            new() { Word = "tomato", Parts = new[] { "to", "MA", "to" }, Count = 3, Stress = "to-MA-to", Hint = "Listen to the middle beat.", Explanation = "Tomato has stress on the second syllable." },
            new() { Word = "butterfly", Parts = new[] { "BUT", "ter", "fly" }, Count = 3, Stress = "BUT-ter-fly", Hint = "Which syllable is strongest?", Explanation = "Butterfly has stress on the first syllable." },
            new() { Word = "education", Parts = new[] { "ed", "u", "CA", "tion" }, Count = 4, Stress = "ed-u-CA-tion", Hint = "Listen for the strongest beat.", Explanation = "Education has stress on the third syllable." }
                },

                _ => throw new InvalidOperationException(
                    $"Unsupported syllable question code: {code}")
            };

            // Select a word that has not already been used for this question type.
            var available = templates
                .Where(t =>
                    usedGameCombinations == null ||
                    !usedGameCombinations.Contains($"{code}:{t.Word}"))
                .ToList();

            // Allow reuse only when all templates for this type have been used.
            if (available.Count == 0)
            {
                available = templates.ToList();
            }

            var selected = available[Random.Shared.Next(available.Count)];

            usedGameCombinations?.Add($"{code}:{selected.Word}");

            // Find the correct stress position.
            var stressIndex = Array.FindIndex(
                selected.Stress.Split('-'),
                part => part.Any(char.IsUpper));

            if (stressIndex < 0)
            {
                stressIndex = 0;
            }

            var correctStressAnswer = stressIndex switch
            {
                0 => "First syllable",
                1 => "Second syllable",
                2 => "Third syllable",
                3 => "Fourth syllable",
                _ => "First syllable"
            };

            // Generate answer options.
            var options = new List<string>();


            if (code == "COUNT_SYLLABLES")
            {
                var countCorrectAnswer = selected.Count.ToString();

                options = new[] { "1", "2", "3", "4", "5" }
                    .OrderBy(_ => Random.Shared.Next())
                    .Take(optionCount)
                    .ToList();

                if (!options.Contains(countCorrectAnswer))
                {
                    options[0] = countCorrectAnswer;
                }

                options = options
                    .OrderBy(_ => Random.Shared.Next())
                    .ToList();
            }
            else if (code == "IDENTIFY_STRESS_PATTERNS")
            {
                var allStressOptions = new[]
                {
        "First syllable",
        "Second syllable",
        "Third syllable",
        "Fourth syllable"
    };

                options = allStressOptions
                    .OrderBy(_ => Random.Shared.Next())
                    .Take(Math.Min(optionCount, allStressOptions.Length))
                    .ToList();

                if (!options.Contains(correctStressAnswer))
                {
                    options[0] = correctStressAnswer;
                }

                options = options
                    .OrderBy(_ => Random.Shared.Next())
                    .ToList();
            }

            // Prepare question text.
            var questionText = code switch
            {
                "COUNT_SYLLABLES" =>
                    $"How many syllables are in the word '{selected.Word}'?",

                "DIVIDE_WORDS_INTO_SYLLABLES" =>
                    $"Divide the word '{selected.Word}' into syllables.",

                "IDENTIFY_STRESS_PATTERNS" =>
                    $"Which syllable is stressed in the word '{selected.Word}'?",

                _ => throw new InvalidOperationException(
                    $"Unsupported syllable question code: {code}")
            };

            // Prepare frontend JSON payload.
            var data = new
            {
                QuestionKind = code,
                Question = questionText,
                Word = selected.Word,
                Syllables = selected.Parts,
                SyllableCount = selected.Count,
                StressPattern = selected.Stress,
                Options = options,
                Hint = selected.Hint,
                Explanation = selected.Explanation
            };

            // Determine correct answer.
            string correctAnswer = code switch
            {
                "COUNT_SYLLABLES" =>
                    selected.Count.ToString(),

                "DIVIDE_WORDS_INTO_SYLLABLES" =>
                    string.Join("-", selected.Parts),

                "IDENTIFY_STRESS_PATTERNS" =>
                    correctStressAnswer,

                _ => throw new InvalidOperationException(
                    $"Unsupported syllable question code: {code}")
            };

            return CreateQuestion(
                questionNumber,
                questionTypeId,
                questionText,
                System.Text.Json.JsonSerializer.Serialize(data),
                correctAnswer);
        }

        private sealed class WordDecodingTemplate
        {
            public string Word { get; set; } = string.Empty;
            public string[] Sounds { get; set; } = Array.Empty<string>();
            public string Answer { get; set; } = string.Empty;
            public string Hint { get; set; } = string.Empty;
            public string Explanation { get; set; } = string.Empty;
        }


        private GeneratedQuestion GenerateWordDecodingQuestion(int questionNumber,int questionTypeId,string code,int levelId,int difficultyId,HashSet<string>? usedGameCombinations = null)
        {
            var wordLength = WordDecodingDifficultyConfig.GetWordLength(
                levelId, difficultyId);

            var optionCount = Math.Clamp(
                WordDecodingDifficultyConfig.GetOptionCount(levelId, difficultyId),
                2,
                5);

            WordDecodingTemplate[] templates = code switch
            {
                "DECODE_NEW_WORDS" => new WordDecodingTemplate[]
                {
            new() { Word = "map", Sounds = new[] { "/m/", "/a/", "/p/" }, Answer = "map", Hint = "Say each sound and blend them.", Explanation = "Blend /m/, /a/ and /p/ to read map." },
            new() { Word = "ship", Sounds = new[] { "/sh/", "/i/", "/p/" }, Answer = "ship", Hint = "The first sound is /sh/.", Explanation = "Blend /sh/, /i/ and /p/ to read ship." },
            new() { Word = "frog", Sounds = new[] { "/f/", "/r/", "/o/", "/g/" }, Answer = "frog", Hint = "Blend the sounds from left to right.", Explanation = "Blend /f/, /r/, /o/ and /g/ to read frog." },
            new() { Word = "crab", Sounds = new[] { "/k/", "/r/", "/a/", "/b/" }, Answer = "crab", Hint = "Listen to the two beginning sounds.", Explanation = "Blend /k/, /r/, /a/ and /b/ to read crab." },
            new() { Word = "train", Sounds = new[] { "/t/", "/r/", "/ai/", "/n/" }, Answer = "train", Hint = "The vowel team makes one sound.", Explanation = "Blend /t/, /r/, /ai/ and /n/ to read train." },
            new() { Word = "brush", Sounds = new[] { "/b/", "/r/", "/u/", "/sh/" }, Answer = "brush", Hint = "Blend the beginning consonants first.", Explanation = "Blend /b/, /r/, /u/ and /sh/ to read brush." },
            new() { Word = "plant", Sounds = new[] { "/p/", "/l/", "/a/", "/n/", "/t/" }, Answer = "plant", Hint = "Listen to each sound carefully.", Explanation = "Blend /p/, /l/, /a/, /n/ and /t/ to read plant." },
            new() { Word = "clap", Sounds = new[] { "/k/", "/l/", "/a/", "/p/" }, Answer = "clap", Hint = "Blend the two starting sounds.", Explanation = "Blend /k/, /l/, /a/ and /p/ to read clap." }
                },

                "DECODE_PSEUDO_WORDS" => new WordDecodingTemplate[]
                {
            new() { Word = "mip", Sounds = new[] { "/m/", "/i/", "/p/" }, Answer = "mip", Hint = "This is a made-up word. Sound it out.", Explanation = "Blend /m/, /i/ and /p/ to read the made-up word mip." },
            new() { Word = "zog", Sounds = new[] { "/z/", "/o/", "/g/" }, Answer = "zog", Hint = "Say each sound without guessing a real word.", Explanation = "Blend /z/, /o/ and /g/ to read the made-up word zog." },
            new() { Word = "vab", Sounds = new[] { "/v/", "/a/", "/b/" }, Answer = "vab", Hint = "Blend the three sounds.", Explanation = "Blend /v/, /a/ and /b/ to read the made-up word vab." },
            new() { Word = "nust", Sounds = new[] { "/n/", "/u/", "/s/", "/t/" }, Answer = "nust", Hint = "Read every sound in order.", Explanation = "Blend /n/, /u/, /s/ and /t/ to read nust." },
            new() { Word = "drep", Sounds = new[] { "/d/", "/r/", "/e/", "/p/" }, Answer = "drep", Hint = "Blend the beginning consonant sounds.", Explanation = "Blend /d/, /r/, /e/ and /p/ to read nust." },
            new() { Word = "femp", Sounds = new[] { "/f/", "/e/", "/m/", "/p/" }, Answer = "femp", Hint = "Sound it out from left to right.", Explanation = "Blend /f/, /e/, /m/ and /p/ to read femp." },
            new() { Word = "plim", Sounds = new[] { "/p/", "/l/", "/i/", "/m/" }, Answer = "plim", Hint = "Blend the consonant cluster first.", Explanation = "Blend /p/, /l/, /i/ and /m/ to read plim." },
            new() { Word = "snorp", Sounds = new[] { "/s/", "/n/", "/or/", "/p/" }, Answer = "snorp", Hint = "Blend all four sounds carefully.", Explanation = "Blend /s/, /n/, /or/ and /p/ to read snorp." }
                },

                _ => throw new InvalidOperationException(
                    $"Unsupported word decoding question code: {code}")
            };

            // Select a word matching the requested approximate word length.
            var available = templates
                .Where(t =>
                    t.Word.Length >= Math.Max(1, wordLength - 1) &&
                    (usedGameCombinations == null ||
                     !usedGameCombinations.Contains($"{code}:{t.Word}")))
                .ToList();

            // If no unused word matches the length, use any unused word.
            if (available.Count == 0)
            {
                available = templates
                    .Where(t =>
                        usedGameCombinations == null ||
                        !usedGameCombinations.Contains($"{code}:{t.Word}"))
                    .ToList();
            }

            // Reuse only after every template for this code has been used.
            if (available.Count == 0)
            {
                available = templates.ToList();
            }

            var selected = available[Random.Shared.Next(available.Count)];

            usedGameCombinations?.Add($"{code}:{selected.Word}");

            // Map each phonics sound to its corresponding public audio file.
            var audioFiles = new Dictionary<string, string>(
                StringComparer.OrdinalIgnoreCase)
            {
                ["/m/"] = "m.wav",
                ["/a/"] = "a.wav",
                ["/p/"] = "p.wav",
                ["/sh/"] = "sh.wav",
                ["/i/"] = "i.wav",
                ["/f/"] = "f.wav",
                ["/r/"] = "r.wav",
                ["/o/"] = "o.wav",
                ["/g/"] = "g.wav",
                ["/k/"] = "k.wav",
                ["/b/"] = "b.wav",
                ["/t/"] = "t.wav",
                ["/ai/"] = "ai.wav",
                ["/n/"] = "n.wav",
                ["/u/"] = "u.wav",
                ["/l/"] = "l.wav",
                ["/s/"] = "s.wav",
                ["/z/"] = "z.wav",
                ["/v/"] = "v.wav",
                ["/e/"] = "e.wav",
                ["/d/"] = "d.wav",
                ["/or/"] = "or.wav"
            };

            var soundItems = selected.Sounds
                .Select(sound => new
                {
                    Text = sound,
                    AudioUrl = audioFiles.TryGetValue(sound, out var audioFile)
                        ? $"/sounds/phonics/{audioFile}"
                        : null
                })
                .ToArray();

            // Build answer choices from the same question-type template bank.
            var options = templates
                .Where(t => t.Word != selected.Word)
                .OrderBy(_ => Random.Shared.Next())
                .Take(optionCount - 1)
                .Select(t => t.Word)
                .Append(selected.Answer)
                .OrderBy(_ => Random.Shared.Next())
                .ToArray();

            var questionText = code == "DECODE_NEW_WORDS"
                ? "Listen to the sounds, blend them, and choose the correct word."
                : "This is a made-up word. Listen to the sounds, blend them, and choose the word.";

            var data = new
            {
                QuestionKind = code,
                Question = questionText,
                Word = selected.Word,
                Sounds = selected.Sounds,
                SoundItems = soundItems,
                Options = options,
                Hint = selected.Hint,
                Explanation = selected.Explanation
            };

            return CreateQuestion(
                questionNumber,
                questionTypeId,
                questionText,
                System.Text.Json.JsonSerializer.Serialize(data),
                selected.Answer);
        }


    }
}
