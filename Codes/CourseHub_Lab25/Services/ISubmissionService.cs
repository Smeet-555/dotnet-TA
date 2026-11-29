using System.Collections.Generic;
using System.Threading.Tasks;
using CourseHub.Lab25.DTOs.Submissions;

namespace CourseHub.Lab25.Services
{
    public interface ISubmissionService
    {
        Task<(List<SubmissionResponseDto> Items, int TotalRecords, int TotalPages)> GetSubmissionsPagedAsync(
            int pageNumber,
            int pageSize,
            string? sortBy,
            string? sortOrder,
            int? assignmentId,
            int? studentId,
            string? status);

        Task<SubmissionResponseDto?> GetSubmissionByIdAsync(int submissionId);
        Task<SubmissionResponseDto> CreateSubmissionAsync(SubmissionCreateDto createDto);
        Task<SubmissionResponseDto?> UpdateSubmissionAsync(int submissionId, SubmissionUpdateDto updateDto);
        Task<bool> DeleteSubmissionAsync(int submissionId);
    }
}
