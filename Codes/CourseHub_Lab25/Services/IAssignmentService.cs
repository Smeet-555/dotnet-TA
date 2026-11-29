using System.Collections.Generic;
using System.Threading.Tasks;
using CourseHub.Lab25.DTOs.Assignments;
using CourseHub.Lab25.DTOs.Submissions;

namespace CourseHub.Lab25.Services
{
    public interface IAssignmentService
    {
        Task<(List<AssignmentResponseDto> Items, int TotalRecords, int TotalPages)> GetAssignmentsPagedAsync(
            int pageNumber,
            int pageSize,
            string? sortBy,
            string? sortOrder,
            int? courseId,
            string? title);

        Task<AssignmentResponseDto?> GetAssignmentByIdAsync(int assignmentId);
        Task<AssignmentResponseDto> CreateAssignmentAsync(AssignmentCreateDto createDto);
        Task<AssignmentResponseDto?> UpdateAssignmentAsync(int assignmentId, AssignmentUpdateDto updateDto);
        Task<bool> DeleteAssignmentAsync(int assignmentId);
        Task<List<AssignmentResponseDto>> BulkCreateAssignmentsAsync(BulkAssignmentRequestDto bulkDto);
        Task<List<SubmissionResponseDto>?> GetAssignmentSubmissionsAsync(int assignmentId);
    }
}
