
using System.ComponentModel.DataAnnotations;

namespace kids_app.Dto.UserFeedback
{
    public class UpdateFeedbackStatusDto
    {
        [Required]
        public string Status { get; set; } = null!;
    }
}
