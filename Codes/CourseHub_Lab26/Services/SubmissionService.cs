using AutoMapper;
using CourseHub.Lab26.DTOs.Submissions;
using CourseHub.Lab26.Models;
using CourseHub.Lab26.Repositories;

namespace CourseHub.Lab26.Services
{
    public class SubmissionService : ISubmissionService
    {
        private readonly ISubmissionRepository _submissionRepository;
        private readonly IMapper _mapper;

        public SubmissionService(ISubmissionRepository submissionRepository, IMapper mapper)
        {
            _submissionRepository = submissionRepository;
            _mapper = mapper;
        }

        public async Task<(List<SubmissionResponseDto> Items, int TotalRecords, int TotalPages)> GetSubmissionsPagedAsync(
            int pageNumber,
            int pageSize,
            string? sortBy,
            string? sortOrder,
            int? assignmentId,
            int? studentId,
            string? status)
        {
            var (submissions, totalRecords) = await _submissionRepository.GetPagedAsync(
                pageNumber, pageSize, sortBy, sortOrder, assignmentId, studentId, status);

            var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            var dtos = _mapper.Map<List<SubmissionResponseDto>>(submissions);

            return (dtos, totalRecords, totalPages);
        }

        public async Task<SubmissionResponseDto?> GetSubmissionByIdAsync(int submissionId)
        {
            var submission = await _submissionRepository.GetByIdAsync(submissionId);
            return submission == null ? null : _mapper.Map<SubmissionResponseDto>(submission);
        }

        public async Task<SubmissionResponseDto> CreateSubmissionAsync(SubmissionCreateDto createDto)
        {
            var submission = _mapper.Map<Submission>(createDto);
            await _submissionRepository.AddAsync(submission);

            var submissionWithDetails = await _submissionRepository.GetByIdWithDetailsAsync(submission.SubmissionId);
            return _mapper.Map<SubmissionResponseDto>(submissionWithDetails);
        }

        public async Task<SubmissionResponseDto?> UpdateSubmissionAsync(int submissionId, SubmissionUpdateDto updateDto)
        {
            var existingSubmission = await _submissionRepository.GetEntityByIdAsync(submissionId);
            if (existingSubmission == null || existingSubmission.IsDeleted) return null;

            _mapper.Map(updateDto, existingSubmission);
            await _submissionRepository.SaveChangesAsync();

            var submissionWithDetails = await _submissionRepository.GetByIdWithDetailsAsync(submissionId);
            return _mapper.Map<SubmissionResponseDto>(submissionWithDetails);
        }

        public async Task<bool> DeleteSubmissionAsync(int submissionId)
        {
            return await _submissionRepository.DeleteAsync(submissionId);
        }
    }
}
