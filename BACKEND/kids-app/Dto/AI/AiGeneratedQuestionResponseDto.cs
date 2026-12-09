
using System.Text.Json;
using kids_app.Models;

namespace kids_app.Dto.AI
{
    public class AiGeneratedQuestionResponseDto
    {
        public List<AiQuestionDto> Questions { get; set; } = new();
    }

    public class AiQuestionDto
    {
        public string QuestionText { get; set; } = string.Empty;

        public JsonElement? QuestionData { get; set; }

        public JsonElement? CorrectAnswer { get; set; }

        public int Marks { get; set; } = 1;
    }
}
