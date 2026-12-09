
using System.ComponentModel.DataAnnotations;

namespace kids_app.Dto.UserFeedback
{
    public class UserFeedbackDto
    {
        public int FeedbackId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = null!;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = null!;

        [Required]
        [StringLength(30)]
        public string UserRole { get; set; } = null!;

        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        [StringLength(50)]
        public string FeedbackCategory { get; set; } = null!;

        [Required]
        [StringLength(2000, MinimumLength = 5)]
        public string Message { get; set; } = null!;

        public string? Status { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}
