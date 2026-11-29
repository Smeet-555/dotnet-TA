using AutoMapper;
using CourseHub.Lab26.DTOs.Assignments;
using CourseHub.Lab26.DTOs.Submissions;
using CourseHub.Lab26.Models;
using CourseHub.Lab26.Repositories;

namespace CourseHub.Lab26.Services
{
    public class AssignmentService : IAssignmentService
    {
        private readonly IAssignmentRepository _assignmentRepository;
        private readonly ISubmissionRepository _submissionRepository;
        private readonly IMapper _mapper;

        public AssignmentService(
            IAssignmentRepository assignmentRepository,
            ISubmissionRepository submissionRepository,
            IMapper mapper)
        {
            _assignmentRepository = assignmentRepository;
            _submissionRepository = submissionRepository;
            _mapper = mapper;
        }

        public async Task<(List<AssignmentResponseDto> Items, int TotalRecords, int TotalPages)> GetAssignmentsPagedAsync(
            int pageNumber,
            int pageSize,
            string? sortBy,
            string? sortOrder,
            int? courseId,
            string? title)
        {
            var (assignments, totalRecords) = await _assignmentRepository.GetPagedAsync(
                pageNumber, pageSize, sortBy, sortOrder, courseId, title);

            var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            var dtos = _mapper.Map<List<AssignmentResponseDto>>(assignments);

            return (dtos, totalRecords, totalPages);
        }

        public async Task<AssignmentResponseDto?> GetAssignmentByIdAsync(int assignmentId)
        {
            var assignment = await _assignmentRepository.GetByIdWithCourseAsync(assignmentId);
            return assignment == null ? null : _mapper.Map<AssignmentResponseDto>(assignment);
        }

        public async Task<AssignmentResponseDto> CreateAssignmentAsync(AssignmentCreateDto createDto)
        {
            var assignment = _mapper.Map<Assignment>(createDto);
            await _assignmentRepository.AddAsync(assignment);

            var assignmentWithCourse = await _assignmentRepository.GetByIdWithCourseAsync(assignment.AssignmentId);
            return _mapper.Map<AssignmentResponseDto>(assignmentWithCourse);
        }

        public async Task<AssignmentResponseDto?> UpdateAssignmentAsync(int assignmentId, AssignmentUpdateDto updateDto)
        {
            var existingAssignment = await _assignmentRepository.GetByIdAsync(assignmentId);
            if (existingAssignment == null || existingAssignment.IsDeleted) return null;

            _mapper.Map(updateDto, existingAssignment);
            await _assignmentRepository.SaveChangesAsync();

            var assignmentWithCourse = await _assignmentRepository.GetByIdWithCourseAsync(assignmentId);
            return _mapper.Map<AssignmentResponseDto>(assignmentWithCourse);
        }

        public async Task<bool> DeleteAssignmentAsync(int assignmentId)
        {
            return await _assignmentRepository.DeleteAsync(assignmentId);
        }

        public async Task<List<AssignmentResponseDto>> BulkCreateAssignmentsAsync(BulkAssignmentRequestDto bulkDto)
        {
            var assignments = bulkDto.Assignments.Select(item => new Assignment
            {
                CourseId = item.CourseId,
                Title = item.Title,
                Description = item.Description,
                DueDate = item.DueDate,
                MaxMarks = item.MaxMarks,
                CreatedBy = item.CreatedBy,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            }).ToList();

            await _assignmentRepository.AddRangeAsync(assignments);

            var createdIds = assignments.Select(a => a.AssignmentId).ToList();
            var savedAssignments = await _assignmentRepository.GetByIdsWithCourseAsync(createdIds);

            return _mapper.Map<List<AssignmentResponseDto>>(savedAssignments);
        }

        public async Task<List<SubmissionResponseDto>?> GetAssignmentSubmissionsAsync(int assignmentId)
        {
            var exists = await _assignmentRepository.ExistsAsync(assignmentId);
            if (!exists) return null;

            var submissions = await _submissionRepository.GetByAssignmentIdAsync(assignmentId);
            return _mapper.Map<List<SubmissionResponseDto>>(submissions);
        }
    }
}
