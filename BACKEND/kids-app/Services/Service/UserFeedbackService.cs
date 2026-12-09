
using kids_app.Data;
using kids_app.Dto.CommonApiDto;
using kids_app.Dto.UserFeedback;
using kids_app.Models;
using kids_app.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace kids_app.Services.Service
{
    public class UserFeedbackService : IUserFeedbackService
    {
        private readonly AppDbContext _context;

        public UserFeedbackService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResponceDto<UserFeedbackDto>> AddFeedback(
            UserFeedbackDto feedbackDto)
        {
            var feedback = new UserFeedback
            {
                Name = feedbackDto.Name.Trim(),
                Email = feedbackDto.Email.Trim(),
                UserRole = feedbackDto.UserRole.Trim(),
                Rating = feedbackDto.Rating,
                FeedbackCategory = feedbackDto.FeedbackCategory.Trim(),
                Message = feedbackDto.Message.Trim(),
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            await _context.UserFeedbacks.AddAsync(feedback);
            await _context.SaveChangesAsync();

            return new ResponceDto<UserFeedbackDto>
            {
                Success = true,
                Message = "Thank you! Your feedback has been submitted successfully.",
                Data = MapToDto(feedback),
                Errors = new List<string>()
            };
        }

        public async Task<ResponceDto<List<UserFeedbackDto>>> GetAllFeedback()
        {
            var feedbackList = await _context.UserFeedbacks
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new UserFeedbackDto
                {
                    FeedbackId = x.FeedbackId,
                    Name = x.Name,
                    Email = x.Email,
                    UserRole = x.UserRole,
                    Rating = x.Rating,
                    FeedbackCategory = x.FeedbackCategory,
                    Message = x.Message,
                    Status = x.Status,
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync();

            return new ResponceDto<List<UserFeedbackDto>>
            {
                Success = true,
                Message = "Feedback retrieved successfully.",
                Data = feedbackList,
                Errors = new List<string>()
            };
        }

        public async Task<ResponceDto<UserFeedbackDto>> GetFeedbackById(int id)
        {
            var feedback = await _context.UserFeedbacks
                .FirstOrDefaultAsync(x => x.FeedbackId == id);

            if (feedback == null)
            {
                return new ResponceDto<UserFeedbackDto>
                {
                    Success = false,
                    Message = "Feedback not found.",
                    Data = null,
                    Errors = new List<string> { "Invalid FeedbackId." }
                };
            }

            return new ResponceDto<UserFeedbackDto>
            {
                Success = true,
                Message = "Feedback retrieved successfully.",
                Data = MapToDto(feedback),
                Errors = new List<string>()
            };
        }

        public async Task<ResponceDto<UserFeedbackDto>> UpdateFeedbackStatus(
            int id,
            UpdateFeedbackStatusDto statusDto)
        {
            var feedback = await _context.UserFeedbacks
                .FirstOrDefaultAsync(x => x.FeedbackId == id);

            if (feedback == null)
            {
                return new ResponceDto<UserFeedbackDto>
                {
                    Success = false,
                    Message = "Feedback not found.",
                    Data = null,
                    Errors = new List<string> { "Invalid FeedbackId." }
                };
            }

            var status = statusDto.Status.Trim();

            if (status != "Pending" && status != "Reviewed")
            {
                return new ResponceDto<UserFeedbackDto>
                {
                    Success = false,
                    Message = "Invalid feedback status.",
                    Data = null,
                    Errors = new List<string>
                    {
                        "Status must be Pending or Reviewed."
                    }
                };
            }

            feedback.Status = status;

            await _context.SaveChangesAsync();

            return new ResponceDto<UserFeedbackDto>
            {
                Success = true,
                Message = "Feedback status updated successfully.",
                Data = MapToDto(feedback),
                Errors = new List<string>()
            };
        }

        public async Task<ResponceDto<bool>> DeleteFeedback(int id)
        {
            var feedback = await _context.UserFeedbacks
                .FirstOrDefaultAsync(x => x.FeedbackId == id);

            if (feedback == null)
            {
                return new ResponceDto<bool>
                {
                    Success = false,
                    Message = "Feedback not found.",
                    Data = false,
                    Errors = new List<string> { "Invalid FeedbackId." }
                };
            }

            _context.UserFeedbacks.Remove(feedback);
            await _context.SaveChangesAsync();

            return new ResponceDto<bool>
            {
                Success = true,
                Message = "Feedback deleted successfully.",
                Data = true,
                Errors = new List<string>()
            };
        }

        private static UserFeedbackDto MapToDto(UserFeedback feedback)
        {
            return new UserFeedbackDto
            {
                FeedbackId = feedback.FeedbackId,
                Name = feedback.Name,
                Email = feedback.Email,
                UserRole = feedback.UserRole,
                Rating = feedback.Rating,
                FeedbackCategory = feedback.FeedbackCategory,
                Message = feedback.Message,
                Status = feedback.Status,
                CreatedAt = feedback.CreatedAt
            };
        }
    }
}
