using kids_app.Migrations;
using kids_app.Models;
using kids_app.Services.Configurations;
using kids_app.Services.Configurations.Writing;

namespace kids_app.Services
{
    public partial class EarlyLevelWorksheetGenerationService
    {
        //one question type is reamin for like uppercase
        private GeneratedQuestion GenerateWritingLetterQuestion(int questionNumber,int questionTypeId,string questionTypeCode,int levelId,int difficultyId,HashSet<string> usedGameCombinations)
        {
            if (usedGameCombinations == null)
                throw new ArgumentNullException(nameof(usedGameCombinations));

            questionTypeCode = (questionTypeCode ?? string.Empty)
                .Trim()
                .ToUpperInvariant();

            int actualDifficulty = ResolveDifficulty(difficultyId);

            if (!WritingFundamentalsDifficultyConfig.DifficultySettings
                .TryGetValue(levelId, out var levelSettings) ||
                !levelSettings.TryGetValue(actualDifficulty, out var settings))
            {
                throw new InvalidOperationException(
                    $"Writing settings not found for Level {levelId}, Difficulty {actualDifficulty}.");
            }

            string questionText;
            object data;
            string correctAnswer;

            switch (questionTypeCode)
            {
                case "TRACE_LOWERCASE_LETTERS":
                    {
                        var letters = GetUnusedWritingLetters(settings.TraceLetterCount,$"TRACE:L{levelId}:D{actualDifficulty}",usedGameCombinations);

                        questionText = letters.Count == 1
                            ? "Trace the lowercase letter."
                            : "Trace the lowercase letters.";

                        data = new
                        {
                            renderKey = "TraceLowercaseLetters",
                            questionType = "traceLowercaseLetters",
                            letters,
                            showTracingGuide = settings.ShowTracingGuide,
                            showLetterHint = settings.ShowLetterHint,
                            instruction = questionText
                        };

                        correctAnswer = string.Join(",", letters);
                        break;
                    }

                case "WRITE_THE_MISSING_LETTERS":
                    {
                        int sequenceLength = settings.AlphabetSequenceLength;
                        var candidates = Enumerable.Range(0, 26).ToList();

                        int startIndex = GetUnusedWritingIndex(
                            candidates,
                            $"MISSING:L{levelId}:D{actualDifficulty}",
                            usedGameCombinations);

                        var sequence = Enumerable.Range(0, sequenceLength)
                                                .Select(i => ((char)('a' + startIndex + i)).ToString())
                                                .ToList();

                        int missingCount = Math.Min(
                            settings.MissingLetterCount,
                            sequence.Count - 1);

                        var positions = Enumerable.Range(0, sequence.Count)
                            .OrderBy(_ => Random.Shared.Next())
                            .Take(missingCount)
                            .OrderBy(x => x)
                            .ToList();

                        var answers = new List<string>();

                        foreach (int position in positions)
                        {
                            answers.Add(sequence[position]);
                            sequence[position] = "";
                        }

                        questionText = "Write the missing lowercase letters.";

                        data = new
                        {
                            renderKey = "WriteTheMissingLetter",
                            questionType = "writeTheMissingLetters",
                            sequence,
                            missingPositions = positions,
                            showLetterHint = settings.ShowLetterHint,
                            instruction = questionText
                        };

                        correctAnswer = string.Join(",", answers);
                        break;
                    }

                case "COPY_THE_GIVEN_LETTERS":
                    {
                        var letters = GetUnusedWritingLetters(
                            settings.CopyLetterCount,
                            $"COPY:L{levelId}:D{actualDifficulty}",
                            usedGameCombinations);

                        questionText = letters.Count == 1
                            ? "Look at the letter and copy it."
                            : "Look at the letters and copy them.";

                        data = new
                        {
                            renderKey = "CopyTheGivenLetter",
                            questionType = "copyTheGivenLetters",
                            letters,
                            showLetterHint = settings.ShowLetterHint,
                            instruction = questionText
                        };

                        correctAnswer = string.Join(",", letters);
                        break;
                    }

                default:
                    throw new InvalidOperationException(
                        $"Unsupported Writing question type: {questionTypeCode}");
            }

            return CreateQuestion(
                questionNumber,
                questionTypeId,
                questionText,
                data,
                correctAnswer);
        }

        private GeneratedQuestion GenerateAlphabetWritingQuestion(int questionNumber,int questionTypeId,string questionTypeCode,int levelId,int difficultyId,HashSet<string> usedGameCombinations)
        {
            if (usedGameCombinations == null)
                throw new ArgumentNullException(nameof(usedGameCombinations));

            questionTypeCode = (questionTypeCode ?? string.Empty)
                .Trim()
                .ToUpperInvariant();

            int actualDifficulty = ResolveDifficulty(difficultyId);

            if (!WritingFundamentalsDifficultyConfig.AlphabetWritingSettings
                .TryGetValue(levelId, out var levelSettings) ||
                !levelSettings.TryGetValue(actualDifficulty, out var settings))
            {
                throw new InvalidOperationException(
                    $"Alphabet writing settings not found for Level {levelId}, Difficulty {actualDifficulty}.");
            }

            string questionText;
            object data;
            string correctAnswer;

            switch (questionTypeCode)
            {
                case "WRITE_LETTER_IN_ORDER":
                    {
                        var letters = GetUniqueAlphabetLetters(
                            settings.AlphabetOrderCount,
                            $"ALPHABET_ORDER:L{levelId}:D{actualDifficulty}",
                            usedGameCombinations);

                        var answers = letters
                            .OrderBy(x => x, StringComparer.Ordinal)
                            .ToList();

                        var shuffledLetters = answers
                            .OrderBy(_ => Random.Shared.Next())
                            .ToList();

                        // Avoid accidentally showing the letters already in order.
                        if (shuffledLetters.SequenceEqual(answers))
                            shuffledLetters.Reverse();

                        questionText = "Write the letters in alphabetical order.";

                        data = new
                        {
                            renderKey = "WriteLettersInAlphabeticalOrder",
                            questionType = "writeLettersInAlphabeticalOrder",
                            letters = shuffledLetters,
                            showAlphabetHint = settings.ShowAlphabetHint,
                            instruction = questionText
                        };

                        correctAnswer = string.Join(",", answers);
                        break;
                    }

                case "COMPLETE_THE_MISSING_LETTERS":
                    {
                        int sequenceLength = Math.Min(
                            settings.AlphabetSequenceLength, 26);

                        int startIndex = GetUnusedWritingIndex(
                            Enumerable.Range(0, 27 - sequenceLength).ToList(),
                            $"COMPLETE_ALPHABET:L{levelId}:D{actualDifficulty}",
                            usedGameCombinations);

                        var sequence = Enumerable.Range(0, sequenceLength)
                            .Select(i => ((char)('a' + startIndex + i)).ToString())
                            .ToList();

                        int missingCount = Math.Min(
                            settings.MissingLetterCount,
                            sequenceLength - 1);

                        var missingPositions = Enumerable.Range(0, sequenceLength)
                            .OrderBy(_ => Random.Shared.Next())
                            .Take(missingCount)
                            .OrderBy(x => x)
                            .ToList();

                        var answers = new List<string>();

                        foreach (int position in missingPositions)
                        {
                            answers.Add(sequence[position]);
                            sequence[position] = "";
                        }

                        questionText = "Complete the missing letters in the alphabet sequence.";

                        data = new
                        {
                            renderKey = "CompleteTheMissingLetters",
                            questionType = "completeTheMissingLetters",
                            sequence,
                            missingPositions,
                            showAlphabetHint = settings.ShowAlphabetHint,
                            instruction = questionText
                        };

                        correctAnswer = string.Join(",", answers);
                        break;
                    }

                case "WRITE_UPPER_LOWER_PAIRS":
                    {
                        var letters = GetUniqueAlphabetLetters(
                            settings.UpperLowerPairCount,
                            $"UPPER_LOWER_PAIRS:L{levelId}:D{actualDifficulty}",
                            usedGameCombinations);

                        var uppercaseLetters = letters
                            .Select(x => x.ToUpperInvariant())
                            .ToList();

                        questionText = "Write the lowercase letter for each uppercase letter.";

                        data = new
                        {
                            renderKey = "WriteUppercaseLowercasePairs",
                            questionType = "writeUpperLowerPairs",
                            letters = uppercaseLetters,
                            showCaseHint = settings.ShowCaseHint,
                            instruction = questionText
                        };

                        correctAnswer = string.Join(",", letters);
                        break;
                    }

                case "IDENTIFY_WRITE_THE_LETTER":
                    {
                        var letters = GetUniqueAlphabetLetters(
                            settings.IdentifyLetterCount,
                            $"IDENTIFY_WRITE_LETTER:L{levelId}:D{actualDifficulty}",
                            usedGameCombinations);

                        var uppercaseLetters = letters
                            .Select(x => x.ToUpperInvariant())
                            .ToList();

                        questionText = "Look at each uppercase letter and write its lowercase form.";

                        data = new
                        {
                            renderKey = "IdentifyWriteTheGivenLetter",
                            questionType = "identifyWriteTheGivenLetter",
                            letters = uppercaseLetters,
                            showCaseHint = settings.ShowCaseHint,
                            instruction = questionText
                        };

                        correctAnswer = string.Join(",", letters);
                        break;
                    }

                default:
                    throw new InvalidOperationException(
                        $"Unsupported alphabet writing question type: {questionTypeCode}");
            }

            return CreateQuestion(
                questionNumber,
                questionTypeId,
                questionText,
                data,
                correctAnswer);
        }

        private GeneratedQuestion GenerateWritingWordsQuestion(int questionNumber,QuestionType questionType,int levelId,int difficultyId,List<VisualStyleItem> visualStyleItems,HashSet<string> usedGameCombinations)
        {
            string code = (questionType.Code ?? string.Empty)
                .Trim()
                .ToUpperInvariant();

            if (levelId < 1 || levelId > 4)
                throw new ArgumentException("Invalid writing level.");

            if (difficultyId < 1 || difficultyId > 4)
                throw new ArgumentException("Invalid writing difficulty.");

            bool isTrace = code == "TRACE_THE_GIVEN_WORDS";
            bool isCopy = code == "COPY_THE_GIVEN_WORDS";
            bool isFirstLetter = code == "WRITE_THE_FIRST_LETTER_OF_PIC";
            bool isLastLetter = code == "WRITE_THE_LAST_LETTER_OF_PIC";

            if (!isTrace && !isCopy && !isFirstLetter && !isLastLetter)
                throw new ArgumentException($"Unsupported question type: {code}");

            var settings = WritingWordsDifficultyConfig.GetSettings(
                levelId,
                difficultyId);

            // Select unique database VisualStyleItems.
            var selectedItems = WritingWordsDifficultyConfig.SelectUniqueItems(
                visualStyleItems,
                levelId,
                difficultyId,
                usedGameCombinations);

            // Keep the ItemName and Icon from the same database record.
            var visualItems = selectedItems.Select(item => new
            {
                visualType = "database",
                word = item.ItemName!.Trim(),
                icon = item.Icon,
                answerLength = 1
            }).ToList();

            var availableWords = selectedItems
                .Select(item => item.ItemName!.Trim())
                .ToList();

            string instruction;
            string renderKey;
            string questionTypeName;
            string correctAnswer;

            if (isTrace)
            {
                instruction = "Trace the given words.";
                renderKey = "TraceTheGivenWords";
                questionTypeName = "traceTheGivenWords";

                correctAnswer = string.Join(", ", availableWords);
            }
            else if (isCopy)
            {
                instruction = "Look at the given words and copy them.";
                renderKey = "CopyTheGivenWords";
                questionTypeName = "copyTheGivenWords";

                correctAnswer = string.Join(", ", availableWords);
            }
            else if (isFirstLetter)
            {
                instruction = "Look at the pictures and write their first letter.";
                renderKey = "WriteTheFirstLetterOfPic";
                questionTypeName = "writeTheFirstLetterOfPic";

                correctAnswer = string.Join(", ",
                    availableWords.Select(word =>
                        word[0].ToString().ToUpperInvariant()));
            }
            else
            {
                instruction = "Look at the pictures and write their last letter.";
                renderKey = "WriteTheLastLetterOfPic";
                questionTypeName = "writeTheLastLetterOfPic";

                correctAnswer = string.Join(", ",
                    availableWords.Select(word =>
                        word[^1].ToString().ToUpperInvariant()));
            }

            var data = new
            {
                renderKey,
                questionType = questionTypeName,
                instruction,
                visualType = "database",
                showWordGuide = settings.ShowWordGuide,
                words = visualItems
            };

            return CreateQuestion(
                questionNumber,
                questionType.QuestionTypeId,
                instruction,
                data,
                correctAnswer);
        }
    }
}
