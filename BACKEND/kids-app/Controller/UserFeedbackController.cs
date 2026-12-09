
using kids_app.Dto.CommonApiDto;
using kids_app.Dto.UserFeedback;
using kids_app.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace kids_app.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserFeedbackController : ControllerBase
    {
        private readonly IUserFeedbackService _feedbackService;

        public UserFeedbackController(IUserFeedbackService feedbackService)
        {
            _feedbackService = feedbackService;
        }

        // Public: Submit feedback
        [HttpPost]
        public async Task<IActionResult> AddFeedback(
            [FromBody] UserFeedbackDto feedbackDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new ResponceDto<object>
                    {
                        Success = false,
                        Message = "Validation Failed.",
                        Data = null,
                        Errors = ModelState.Values
                            .SelectMany(x => x.Errors)
                            .Select(x => x.ErrorMessage)
                            .ToList()
                    });
                }

                var result = await _feedbackService.AddFeedback(feedbackDto);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponceDto<object>
                {
                    Success = false,
                    Message = "An error occurred while submitting feedback.",
                    Data = null,
                    Errors = new List<string> { ex.Message }
                });
            }
        }

        // Authenticated admin: Get all feedback
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAllFeedback()
        {
            try
            {
                var result = await _feedbackService.GetAllFeedback();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponceDto<object>
                {
                    Success = false,
                    Message = "An error occurred while getting feedback.",
                    Data = null,
                    Errors = new List<string> { ex.Message }
                });
            }
        }

        // Authenticated admin: Get feedback by ID
        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFeedbackById(int id)
        {
            try
            {
                var result = await _feedbackService.GetFeedbackById(id);

                if (!result.Success)
                    return NotFound(result);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponceDto<object>
                {
                    Success = false,
                    Message = "An error occurred while getting feedback.",
                    Data = null,
                    Errors = new List<string> { ex.Message }
                });
            }
        }

        // Authenticated admin: Update feedback status
        [Authorize]
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateFeedbackStatus(
            int id,
            [FromBody] UpdateFeedbackStatusDto statusDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var result = await _feedbackService.UpdateFeedbackStatus(
                    id, statusDto);

                if (!result.Success)
                    return BadRequest(result);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponceDto<object>
                {
                    Success = false,
                    Message = "An error occurred while updating feedback.",
                    Data = null,
                    Errors = new List<string> { ex.Message }
                });
            }
        }

        // Authenticated admin: Delete feedback
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFeedback(int id)
        {
            try
            {
                var result = await _feedbackService.DeleteFeedback(id);

                if (!result.Success)
                    return NotFound(result);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponceDto<object>
                {
                    Success = false,
                    Message = "An error occurred while deleting feedback.",
                    Data = null,
                    Errors = new List<string> { ex.Message }
                });
            }
        }
    }
}
