using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using CourseHub.Lab25.Data;
using CourseHub.Lab25.DTOs.Submissions;
using CourseHub.Lab25.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseHub.Lab25.Services
{
    public class SubmissionService : ISubmissionService
    {
        private readonly CourseHubDbContext _context;
        private readonly IMapper _mapper;

        public SubmissionService(CourseHubDbContext context, IMapper mapper)
        {
            _context = context;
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
            var query = _context.Submissions
                .Include(s => s.Assignment)
                .Include(s => s.Student)
                .Where(s => !s.IsDeleted)
                .AsQueryable();

            if (assignmentId.HasValue)
            {
                query = query.Where(s => s.AssignmentId == assignmentId.Value);
            }

            if (studentId.HasValue)
            {
                query = query.Where(s => s.StudentId == studentId.Value);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(s => s.Status == status.Trim());
            }

            var totalRecords = await query.CountAsync();

            query = sortBy?.ToLower() switch
            {
                "submissionid" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(s => s.SubmissionId)
                    : query.OrderBy(s => s.SubmissionId),
                "status" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(s => s.Status).ThenBy(s => s.SubmissionId)
                    : query.OrderBy(s => s.Status).ThenBy(s => s.SubmissionId),
                "marksobtained" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(s => s.MarksObtained).ThenBy(s => s.SubmissionId)
                    : query.OrderBy(s => s.MarksObtained).ThenBy(s => s.SubmissionId),
                "submittedat" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(s => s.SubmittedAt).ThenBy(s => s.SubmissionId)
                    : query.OrderBy(s => s.SubmittedAt).ThenBy(s => s.SubmissionId),
                "createdat" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(s => s.CreatedAt).ThenBy(s => s.SubmissionId)
                    : query.OrderBy(s => s.CreatedAt).ThenBy(s => s.SubmissionId),
                _ => query.OrderBy(s => s.SubmissionId)
            };

            var skipRecords = (pageNumber - 1) * pageSize;
            var data = await query
                .Skip(skipRecords)
                .Take(pageSize)
                .ToListAsync();

            var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            var dtos = _mapper.Map<List<SubmissionResponseDto>>(data);

            return (dtos, totalRecords, totalPages);
        }

        public async Task<SubmissionResponseDto?> GetSubmissionByIdAsync(int submissionId)
        {
            var submission = await _context.Submissions
                .Include(s => s.Assignment)
                .Include(s => s.Student)
                .FirstOrDefaultAsync(s => s.SubmissionId == submissionId && !s.IsDeleted);

            return submission == null ? null : _mapper.Map<SubmissionResponseDto>(submission);
        }

        public async Task<SubmissionResponseDto> CreateSubmissionAsync(SubmissionCreateDto createDto)
        {
            var submission = _mapper.Map<Submission>(createDto);
            _context.Submissions.Add(submission);
            await _context.SaveChangesAsync();

            var submissionWithDetails = await _context.Submissions
                .Include(s => s.Assignment)
                .Include(s => s.Student)
                .FirstOrDefaultAsync(s => s.SubmissionId == submission.SubmissionId);

            return _mapper.Map<SubmissionResponseDto>(submissionWithDetails);
        }

        public async Task<SubmissionResponseDto?> UpdateSubmissionAsync(int submissionId, SubmissionUpdateDto updateDto)
        {
            var existingSubmission = await _context.Submissions.FindAsync(submissionId);
            if (existingSubmission == null || existingSubmission.IsDeleted)
            {
                return null;
            }

            _mapper.Map(updateDto, existingSubmission);
            await _context.SaveChangesAsync();

            var submissionWithDetails = await _context.Submissions
                .Include(s => s.Assignment)
                .Include(s => s.Student)
                .FirstOrDefaultAsync(s => s.SubmissionId == submissionId);

            return _mapper.Map<SubmissionResponseDto>(submissionWithDetails);
        }

        public async Task<bool> DeleteSubmissionAsync(int submissionId)
        {
            var submission = await _context.Submissions.FindAsync(submissionId);
            if (submission == null || submission.IsDeleted)
            {
                return false;
            }

            submission.IsDeleted = true;
            submission.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
