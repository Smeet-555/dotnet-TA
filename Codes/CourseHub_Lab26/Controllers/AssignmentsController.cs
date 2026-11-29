using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CourseHub.Lab26.DTOs.Assignments;
using CourseHub.Lab26.DTOs.Submissions;
using CourseHub.Lab26.Responses;
using CourseHub.Lab26.Services;

namespace CourseHub.Lab26.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AssignmentsController : ControllerBase
    {
        private readonly IAssignmentService _assignmentService;
        private readonly IValidator<AssignmentCreateDto> _validator;
        private readonly IValidator<AssignmentUpdateDto> _updateValidator;
        private readonly IValidator<BulkAssignmentRequestDto> _bulkValidator;

        public AssignmentsController(
            IAssignmentService assignmentService,
            IValidator<AssignmentCreateDto> validator,
            IValidator<AssignmentUpdateDto> updateValidator,
            IValidator<BulkAssignmentRequestDto> bulkValidator)
        {
            _assignmentService = assignmentService;
            _validator = validator;
            _updateValidator = updateValidator;
            _bulkValidator = bulkValidator;
        }

        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet]
        public async Task<ActionResult<ApiResponse<object>>> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? sortBy = null,
            [FromQuery] string? sortOrder = null,
            [FromQuery] int? courseId = null,
            [FromQuery] string? title = null)
        {
            const int maxPageSize = 100;

            if (pageNumber <= 0)
            {
                var badRequestResponse = ApiResponse<object>.CreateFailure(
                    "Page number must be greater than zero.",
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            if (pageSize <= 0)
            {
                var badRequestResponse = ApiResponse<object>.CreateFailure(
                    "Page size must be greater than zero.",
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            if (pageSize > maxPageSize)
                pageSize = maxPageSize;

            var (items, totalRecords, totalPages) = await _assignmentService.GetAssignmentsPagedAsync(
                pageNumber, pageSize, sortBy, sortOrder, courseId, title);

            var paginationData = new
            {
                pageNumber,
                pageSize,
                totalRecords,
                totalPages,
                data = items
            };

            var response = ApiResponse<object>.CreateSuccess(
                paginationData,
                "Assignments retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("{assignmentId:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<AssignmentResponseDto>>> GetById([FromRoute] int assignmentId)
        {
            var assignmentDto = await _assignmentService.GetAssignmentByIdAsync(assignmentId);

            if (assignmentDto == null)
            {
                var notFoundResponse = ApiResponse<AssignmentResponseDto>.CreateFailure(
                    "Assignment not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            var response = ApiResponse<AssignmentResponseDto>.CreateSuccess(
                assignmentDto,
                "Assignment retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [Authorize(Roles = "Admin,Faculty")]
        [HttpPost]
        public async Task<ActionResult<ApiResponse<AssignmentResponseDto>>> Post([FromBody] AssignmentCreateDto assignmentCreateDto)
        {
            var validationResult = await _validator.ValidateAsync(assignmentCreateDto);

            if (!validationResult.IsValid)
            {
                var badRequestResponse = ApiResponse<AssignmentResponseDto>.CreateFailure(
                    string.Join("; ", validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            var createdAssignment = await _assignmentService.CreateAssignmentAsync(assignmentCreateDto);

            var response = ApiResponse<AssignmentResponseDto>.CreateSuccess(
                createdAssignment,
                "Assignment created successfully.",
                StatusCodes.Status201Created
            );

            return CreatedAtAction(
                nameof(GetById),
                new { assignmentId = createdAssignment.AssignmentId },
                response
            );
        }

        [Authorize(Roles = "Admin,Faculty")]
        [HttpPut("{assignmentId:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<AssignmentResponseDto>>> UpdateById([FromRoute] int assignmentId, [FromBody] AssignmentUpdateDto assignmentUpdateDto)
        {
            var existingAssignment = await _assignmentService.GetAssignmentByIdAsync(assignmentId);

            if (existingAssignment == null)
            {
                var notFoundResponse = ApiResponse<AssignmentResponseDto>.CreateFailure(
                    "Assignment not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            var validationResult = await _updateValidator.ValidateAsync(assignmentUpdateDto);

            if (!validationResult.IsValid)
            {
                var badRequestResponse = ApiResponse<AssignmentResponseDto>.CreateFailure(
                    string.Join("; ", validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            var updatedAssignment = await _assignmentService.UpdateAssignmentAsync(assignmentId, assignmentUpdateDto);

            var response = ApiResponse<AssignmentResponseDto>.CreateSuccess(
                updatedAssignment,
                "Assignment updated successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [Authorize(Roles = "Admin,Faculty")]
        [HttpDelete("{assignmentId:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteById([FromRoute] int assignmentId)
        {
            var deleted = await _assignmentService.DeleteAssignmentAsync(assignmentId);

            if (!deleted)
            {
                var notFoundResponse = ApiResponse<object>.CreateFailure(
                    "Assignment not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            var response = ApiResponse<object>.CreateSuccess(
                null,
                "Assignment deleted successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [Authorize(Roles = "Admin,Faculty")]
        [HttpPost("validate-bulk")]
        public async Task<ActionResult<ApiResponse<List<AssignmentResponseDto>>>> BulkCreate([FromBody] BulkAssignmentRequestDto bulkDto)
        {
            var validationResult = await _bulkValidator.ValidateAsync(bulkDto);

            if (!validationResult.IsValid)
            {
                var badRequestResponse = ApiResponse<List<AssignmentResponseDto>>.CreateFailure(
                    string.Join("; ", validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            var createdAssignments = await _assignmentService.BulkCreateAssignmentsAsync(bulkDto);

            var response = ApiResponse<List<AssignmentResponseDto>>.CreateSuccess(
                createdAssignments,
                $"{createdAssignments.Count} assignments created successfully.",
                StatusCodes.Status201Created
            );

            return StatusCode(StatusCodes.Status201Created, response);
        }

        [Authorize(Roles = "Admin,Faculty")]
        [HttpGet("{assignmentId:int:min(1)}/submissions")]
        public async Task<ActionResult<ApiResponse<List<SubmissionResponseDto>>>> GetSubmissions([FromRoute] int assignmentId)
        {
            var submissions = await _assignmentService.GetAssignmentSubmissionsAsync(assignmentId);

            if (submissions == null)
            {
                var notFoundResponse = ApiResponse<List<SubmissionResponseDto>>.CreateFailure(
                    "Assignment not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            var response = ApiResponse<List<SubmissionResponseDto>>.CreateSuccess(
                submissions,
                "Submissions retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }
    }
}
