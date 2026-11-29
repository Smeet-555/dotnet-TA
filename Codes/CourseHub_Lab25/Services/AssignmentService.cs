using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using CourseHub.Lab25.Data;
using CourseHub.Lab25.DTOs.Assignments;
using CourseHub.Lab25.DTOs.Submissions;
using CourseHub.Lab25.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseHub.Lab25.Services
{
    public class AssignmentService : IAssignmentService
    {
        private readonly CourseHubDbContext _context;
        private readonly IMapper _mapper;

        public AssignmentService(CourseHubDbContext context, IMapper mapper)
        {
            _context = context;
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
            var query = _context.Assignments
                .Include(a => a.Course)
                .Where(a => !a.IsDeleted)
                .AsQueryable();

            if (courseId.HasValue)
            {
                query = query.Where(a => a.CourseId == courseId.Value);
            }

            if (!string.IsNullOrWhiteSpace(title))
            {
                query = query.Where(a => a.Title.Contains(title.Trim()));
            }

            var totalRecords = await query.CountAsync();

            query = sortBy?.ToLower() switch
            {
                "assignmentid" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(a => a.AssignmentId)
                    : query.OrderBy(a => a.AssignmentId),
                "title" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(a => a.Title).ThenBy(a => a.AssignmentId)
                    : query.OrderBy(a => a.Title).ThenBy(a => a.AssignmentId),
                "maxmarks" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(a => a.MaxMarks).ThenBy(a => a.AssignmentId)
                    : query.OrderBy(a => a.MaxMarks).ThenBy(a => a.AssignmentId),
                "duedate" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(a => a.DueDate).ThenBy(a => a.AssignmentId)
                    : query.OrderBy(a => a.DueDate).ThenBy(a => a.AssignmentId),
                "createdat" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(a => a.CreatedAt).ThenBy(a => a.AssignmentId)
                    : query.OrderBy(a => a.CreatedAt).ThenBy(a => a.AssignmentId),
                _ => query.OrderBy(a => a.AssignmentId)
            };

            var skipRecords = (pageNumber - 1) * pageSize;
            var data = await query
                .Skip(skipRecords)
                .Take(pageSize)
                .ToListAsync();

            var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            var dtos = _mapper.Map<List<AssignmentResponseDto>>(data);

            return (dtos, totalRecords, totalPages);
        }

        public async Task<AssignmentResponseDto?> GetAssignmentByIdAsync(int assignmentId)
        {
            var assignment = await _context.Assignments
                .Include(a => a.Course)
                .FirstOrDefaultAsync(a => a.AssignmentId == assignmentId && !a.IsDeleted);

            return assignment == null ? null : _mapper.Map<AssignmentResponseDto>(assignment);
        }

        public async Task<AssignmentResponseDto> CreateAssignmentAsync(AssignmentCreateDto createDto)
        {
            var assignment = _mapper.Map<Assignment>(createDto);
            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync();

            var assignmentWithCourse = await _context.Assignments
                .Include(a => a.Course)
                .FirstOrDefaultAsync(a => a.AssignmentId == assignment.AssignmentId);

            return _mapper.Map<AssignmentResponseDto>(assignmentWithCourse);
        }

        public async Task<AssignmentResponseDto?> UpdateAssignmentAsync(int assignmentId, AssignmentUpdateDto updateDto)
        {
            var existingAssignment = await _context.Assignments.FindAsync(assignmentId);
            if (existingAssignment == null || existingAssignment.IsDeleted)
            {
                return null;
            }

            _mapper.Map(updateDto, existingAssignment);
            await _context.SaveChangesAsync();

            var assignmentWithCourse = await _context.Assignments
                .Include(a => a.Course)
                .FirstOrDefaultAsync(a => a.AssignmentId == assignmentId);

            return _mapper.Map<AssignmentResponseDto>(assignmentWithCourse);
        }

        public async Task<bool> DeleteAssignmentAsync(int assignmentId)
        {
            var assignment = await _context.Assignments.FindAsync(assignmentId);
            if (assignment == null || assignment.IsDeleted)
            {
                return false;
            }

            assignment.IsDeleted = true;
            assignment.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<AssignmentResponseDto>> BulkCreateAssignmentsAsync(BulkAssignmentRequestDto bulkDto)
        {
            var assignments = new List<Assignment>();

            foreach (var item in bulkDto.Assignments)
            {
                var assignment = new Assignment
                {
                    CourseId = item.CourseId,
                    Title = item.Title,
                    Description = item.Description,
                    DueDate = item.DueDate,
                    MaxMarks = item.MaxMarks,
                    CreatedBy = item.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false
                };
                assignments.Add(assignment);
            }

            _context.Assignments.AddRange(assignments);
            await _context.SaveChangesAsync();

            var createdIds = assignments.Select(a => a.AssignmentId).ToList();
            var savedAssignments = await _context.Assignments
                .Include(a => a.Course)
                .Where(a => createdIds.Contains(a.AssignmentId))
                .ToListAsync();

            return _mapper.Map<List<AssignmentResponseDto>>(savedAssignments);
        }

        public async Task<List<SubmissionResponseDto>?> GetAssignmentSubmissionsAsync(int assignmentId)
        {
            var assignment = await _context.Assignments
                .FirstOrDefaultAsync(a => a.AssignmentId == assignmentId && !a.IsDeleted);

            if (assignment == null)
            {
                return null;
            }

            var submissions = await _context.Submissions
                .Include(s => s.Assignment)
                .Include(s => s.Student)
                .Where(s => s.AssignmentId == assignmentId && !s.IsDeleted)
                .ToListAsync();

            return _mapper.Map<List<SubmissionResponseDto>>(submissions);
        }
    }
}
