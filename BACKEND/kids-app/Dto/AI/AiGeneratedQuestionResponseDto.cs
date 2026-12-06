namespace kids_app.Dto.AI
{
    public class AiGeneratedQuestionResponseDto
    {
        public List<AiQuestionDto> Questions { get; set; } = new();
    }

    public class AiQuestionDto
    {
        public string QuestionText { get; set; } = string.Empty;

        public object? QuestionData { get; set; }

        public string CorrectAnswer { get; set; } = string.Empty;

        public int Marks { get; set; } = 1;
    }
}