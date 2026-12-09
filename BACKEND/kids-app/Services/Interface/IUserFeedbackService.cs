
using kids_app.Dto.CommonApiDto;
using kids_app.Dto.UserFeedback;

namespace kids_app.Services.Interface
{
    public interface IUserFeedbackService
    {
        Task<ResponceDto<UserFeedbackDto>> AddFeedback(
            UserFeedbackDto feedbackDto);

        Task<ResponceDto<List<UserFeedbackDto>>> GetAllFeedback();

        Task<ResponceDto<UserFeedbackDto>> GetFeedbackById(int id);

        Task<ResponceDto<UserFeedbackDto>> UpdateFeedbackStatus(
            int id,
            UpdateFeedbackStatusDto statusDto);

        Task<ResponceDto<bool>> DeleteFeedback(int id);
    }
}
