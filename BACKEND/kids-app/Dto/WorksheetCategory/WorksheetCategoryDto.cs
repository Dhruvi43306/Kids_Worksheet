using kids_app.Dto.QuestionType;

namespace kids_app.Dto.WorksheetGenerator
{
    public class WorksheetCategoryDto
    {
        public int WorksheetCategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int DisplayOrder { get; set; }

        public List<QuestionTypeDto> QuestionTypes { get; set; } = new();
    }
}