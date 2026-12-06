using kids_app.Models;

namespace kids_app.Services.AI
{
    public interface IAiWorksheetQuestionGenerator
    {
        Task<List<GeneratedQuestion>> GenerateQuestionsAsync(
            WorksheetTopics topic,
            WorksheetCategory category,
            QuestionType questionType,
            LearningLevel level,
            Difficulty difficulty,
            int questionCount);
    }
}