using Microsoft.AspNetCore.Mvc;
using CourseHub.Lab26.DTOs.Submissions;
using CourseHub.Lab26.Responses;
using CourseHub.Lab26.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;

namespace CourseHub.Lab26.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class SubmissionsController : ControllerBase
    {
        private readonly ISubmissionService _submissionService;
        private readonly IValidator<SubmissionCreateDto> _validator;
        private readonly IValidator<SubmissionUpdateDto> _updateValidator;

        public SubmissionsController(
            ISubmissionService submissionService,
            IValidator<SubmissionCreateDto> validator,
            IValidator<SubmissionUpdateDto> updateValidator)
        {
            _submissionService = submissionService;
            _validator = validator;
            _updateValidator = updateValidator;
        }

        [Authorize(Roles = "Admin,Faculty")]
        [HttpGet]
        public async Task<ActionResult<ApiResponse<object>>> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? sortBy = null,
            [FromQuery] string? sortOrder = null,
            [FromQuery] int? assignmentId = null,
            [FromQuery] int? studentId = null,
            [FromQuery] string? status = null)
        {
            const int maxPageSize = 100;

            if (pageNumber <= 0)
            {
                return BadRequest(ApiResponse<object>.CreateFailure(
                    "Page number must be greater than zero.",
                    StatusCodes.Status400BadRequest));
            }

            if (pageSize <= 0)
            {
                return BadRequest(ApiResponse<object>.CreateFailure(
                    "Page size must be greater than zero.",
                    StatusCodes.Status400BadRequest));
            }

            if (pageSize > maxPageSize)
                pageSize = maxPageSize;

            var (items, totalRecords, totalPages) = await _submissionService.GetSubmissionsPagedAsync(
                pageNumber, pageSize, sortBy, sortOrder, assignmentId, studentId, status);

            var paginationData = new
            {
                pageNumber,
                pageSize,
                totalRecords,
                totalPages,
                data = items
            };

            return Ok(ApiResponse<object>.CreateSuccess(
                paginationData,
                "Submissions retrieved successfully.",
                StatusCodes.Status200OK));
        }

        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("{submissionId:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<SubmissionResponseDto>>> GetById([FromRoute] int submissionId)
        {
            var submissionDto = await _submissionService.GetSubmissionByIdAsync(submissionId);

            if (submissionDto == null)
            {
                return NotFound(ApiResponse<SubmissionResponseDto>.CreateFailure(
                    "Submission not found.",
                    StatusCodes.Status404NotFound));
            }

            return Ok(ApiResponse<SubmissionResponseDto>.CreateSuccess(
                submissionDto,
                "Submission retrieved successfully.",
                StatusCodes.Status200OK));
        }

        [Authorize(Roles = "Student")]
        [HttpPost]
        public async Task<ActionResult<ApiResponse<SubmissionResponseDto>>> Post([FromBody] SubmissionCreateDto submissionCreateDto)
        {
            var validationResult = await _validator.ValidateAsync(submissionCreateDto);

            if (!validationResult.IsValid)
            {
                return BadRequest(ApiResponse<SubmissionResponseDto>.CreateFailure(
                    string.Join("; ", validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
                    StatusCodes.Status400BadRequest));
            }

            var submissionDto = await _submissionService.CreateSubmissionAsync(submissionCreateDto);

            var response = ApiResponse<SubmissionResponseDto>.CreateSuccess(
                submissionDto,
                "Submission created successfully.",
                StatusCodes.Status201Created);

            return CreatedAtAction(nameof(GetById), new { submissionId = submissionDto.SubmissionId }, response);
        }

        [Authorize(Roles = "Admin,Faculty")]
        [HttpPut("{submissionId:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<SubmissionResponseDto>>> UpdateById(
            [FromRoute] int submissionId,
            [FromBody] SubmissionUpdateDto submissionUpdateDto)
        {
            var validationResult = await _updateValidator.ValidateAsync(submissionUpdateDto);

            if (!validationResult.IsValid)
            {
                return BadRequest(ApiResponse<SubmissionResponseDto>.CreateFailure(
                    string.Join("; ", validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
                    StatusCodes.Status400BadRequest));
            }

            var submissionDto = await _submissionService.UpdateSubmissionAsync(submissionId, submissionUpdateDto);

            if (submissionDto == null)
            {
                return NotFound(ApiResponse<SubmissionResponseDto>.CreateFailure(
                    "Submission not found.",
                    StatusCodes.Status404NotFound));
            }

            return Ok(ApiResponse<SubmissionResponseDto>.CreateSuccess(
                submissionDto,
                "Submission updated successfully.",
                StatusCodes.Status200OK));
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{submissionId:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteById([FromRoute] int submissionId)
        {
            var deleted = await _submissionService.DeleteSubmissionAsync(submissionId);

            if (!deleted)
            {
                return NotFound(ApiResponse<object>.CreateFailure(
                    "Submission not found.",
                    StatusCodes.Status404NotFound));
            }

            return Ok(ApiResponse<object>.CreateSuccess(
                null,
                "Submission deleted successfully.",
                StatusCodes.Status200OK));
        }
    }
}
