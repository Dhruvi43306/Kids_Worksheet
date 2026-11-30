using kids_app.Data;
using kids_app.Dto.CommonApiDto;
using kids_app.Dto.QuestionType;
using kids_app.Models;
using kids_app.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace kids_app.Services.Service
{
    public class QuestionTypeService:IQuestionTypeService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public QuestionTypeService(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<ResponceDto<QuestionTypeDto>> AddQuestionType(QuestionTypeDto questionTypeDto)
        {
            // Check duplicate Code
            var existingCode = await _context.QuestionTypes
                .AnyAsync(x => x.Code == questionTypeDto.Code);

            if (existingCode)
            {
                return new ResponceDto<QuestionTypeDto>
                {
                    Success = false,
                    Message = "Question Type Code already exists.",
                    Data = null,
                    Errors = new List<string>
            {
                "Please use a different Question Type Code."
            }
                };
            }

            // Check Worksheet Category
            if (questionTypeDto.WorksheetCategoryId.HasValue)
            {
                var categoryExists = await _context.worksheetCategories
                    .AnyAsync(x => x.WorksheetCategoryId ==
                                   questionTypeDto.WorksheetCategoryId.Value);

                if (!categoryExists)
                {
                    return new ResponceDto<QuestionTypeDto>
                    {
                        Success = false,
                        Message = "Worksheet Category not found.",
                        Data = null,
                        Errors = new List<string>
                {
                    "Invalid WorksheetCategoryId."
                }
                    };
                }
            }

            var question = new QuestionType
            {
                TypeName = questionTypeDto.TypeName,
                Code = questionTypeDto.Code,
                WorksheetCategoryId = questionTypeDto.WorksheetCategoryId,
                Description = questionTypeDto.Description,
                IsActive = questionTypeDto.IsActive,
                RendererKey = questionTypeDto.RendererKey
            };

            await _context.QuestionTypes.AddAsync(question);
            await _context.SaveChangesAsync();

            return new ResponceDto<QuestionTypeDto>
            {
                Success = true,
                Message = "Question Added Successfully",
                Data = new QuestionTypeDto
                {
                    QuestionTypeId = question.QuestionTypeId,
                    WorksheetCategoryId = question.WorksheetCategoryId,
                    TypeName = question.TypeName,
                    Code = question.Code,
                    Description = question.Description,
                    IsActive = question.IsActive,
                    RendererKey = question.RendererKey
                },
                Errors = new List<string>()
            };
        }


        public async Task<ResponceDto<List<QuestionTypeDto>>> GetQuestionType()
        {
            var questions = await _context.QuestionTypes
                           .Select(x => new QuestionTypeDto
                           {
                               WorksheetCategoryId = x.WorksheetCategoryId,
                               QuestionTypeId = x.QuestionTypeId,
                               TypeName = x.TypeName,
                               Code = x.Code,
                               Description = x.Description,
                               RendererKey = x.RendererKey,
                           })
                           .ToListAsync();
            return new ResponceDto<List<QuestionTypeDto>>
            {
                Success = true,
                Message = "Question Get all SucceFully",
                Data = questions,
                Errors = new List<string>()
            };

        }
    }
}
