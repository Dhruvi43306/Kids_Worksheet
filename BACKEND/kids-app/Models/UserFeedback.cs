
namespace kids_app.Models
{
    public class UserFeedback
    {
        public int FeedbackId { get; set; }

        public string Name { get; set; } = null!;

        public string Email { get; set; } = null!;

        // Parent, Teacher, Student, Other
        public string UserRole { get; set; } = null!;

        // Rating from 1 to 5
        public int Rating { get; set; }

        // Overall Website, Worksheets, Learning Games, etc.
        public string FeedbackCategory { get; set; } = null!;

        public string Message { get; set; } = null!;

        // Pending, Reviewed
        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
