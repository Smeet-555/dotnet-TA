using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CourseHub.Lab26.Data;
using CourseHub.Lab26.Models;
using CourseHub.Lab26.Repositories;
using CourseHub.Lab28.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CourseHub.Lab28.Tests.Repositories
{
    public class SubmissionRepositoryTests : IDisposable
    {
        private readonly CourseHubDbContext _context;
        private readonly SubmissionRepository _repository;

        public SubmissionRepositoryTests()
        {
            _context = TestDbContextFactory.Create();
            _repository = new SubmissionRepository(_context);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        private async Task<Assignment> SeedAssignmentAsync(string title = "Test Assignment")
        {
            var assignment = new Assignment
            {
                CourseId = 1,
                Title = title,
                Description = $"{title} Description",
                DueDate = DateTime.UtcNow.AddDays(7),
                MaxMarks = 100,
                CreatedBy = 2,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };
            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync();
            return assignment;
        }

        private Submission CreateSampleSubmission(
            int assignmentId,
            int studentId = 3,
            string filePath = "/uploads/sub.pdf",
            string status = "Submitted",
            int? marksObtained = null,
            string? remarks = null,
            bool isDeleted = false)
        {
            return new Submission
            {
                AssignmentId = assignmentId,
                StudentId = studentId,
                FilePath = filePath,
                Status = status,
                MarksObtained = marksObtained,
                Remarks = remarks,
                SubmittedAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = isDeleted
            };
        }

        [Fact]
        public async Task AddAsync_ShouldAddSubmission_AndReturnEntityWithId()
        {
            var assignment = await SeedAssignmentAsync("Lab Submission Assignment");
            var submission = CreateSampleSubmission(assignment.AssignmentId, studentId: 3);

            var result = await _repository.AddAsync(submission);

            Assert.NotNull(result);
            Assert.True(result.SubmissionId > 0);

            var dbSubmission = await _context.Submissions.AsNoTracking().FirstOrDefaultAsync(s => s.SubmissionId == result.SubmissionId);
            Assert.NotNull(dbSubmission);
            Assert.Equal(assignment.AssignmentId, dbSubmission.AssignmentId);
            Assert.Equal(3, dbSubmission.StudentId);
            Assert.Equal("Submitted", dbSubmission.Status);
            Assert.False(dbSubmission.IsDeleted);
        }

        [Fact]
        public async Task GetByIdAsync_WhenSubmissionExists_ShouldReturnSubmissionWithStudentAndAssignment()
        {
            var assignment = await SeedAssignmentAsync();
            var submission = CreateSampleSubmission(assignment.AssignmentId, studentId: 3);
            _context.Submissions.Add(submission);
            await _context.SaveChangesAsync();

            var result = await _repository.GetByIdAsync(submission.SubmissionId);

            Assert.NotNull(result);
            Assert.Equal(submission.SubmissionId, result.SubmissionId);
            Assert.NotNull(result.Student);
            Assert.Equal(3, result.Student.UserId);
            Assert.NotNull(result.Assignment);
            Assert.Equal(assignment.AssignmentId, result.Assignment.AssignmentId);
        }

        [Fact]
        public async Task GetByIdAsync_WhenSubmissionDoesNotExist_ShouldReturnNull()
        {
            var result = await _repository.GetByIdAsync(9999);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByIdAsync_WhenSubmissionIsDeleted_ShouldReturnNull()
        {
            var assignment = await SeedAssignmentAsync();
            var submission = CreateSampleSubmission(assignment.AssignmentId, studentId: 3, isDeleted: true);
            _context.Submissions.Add(submission);
            await _context.SaveChangesAsync();

            var result = await _repository.GetByIdAsync(submission.SubmissionId);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetEntityByIdAsync_WhenSubmissionExists_ShouldReturnSubmission()
        {
            var assignment = await SeedAssignmentAsync();
            var submission = CreateSampleSubmission(assignment.AssignmentId, studentId: 3);
            _context.Submissions.Add(submission);
            await _context.SaveChangesAsync();

            var result = await _repository.GetEntityByIdAsync(submission.SubmissionId);

            Assert.NotNull(result);
            Assert.Equal(submission.SubmissionId, result.SubmissionId);
        }

        [Fact]
        public async Task GetByIdWithDetailsAsync_ShouldLoadNavigationsEvenIfDeleted()
        {
            var assignment = await SeedAssignmentAsync();
            var submission = CreateSampleSubmission(assignment.AssignmentId, studentId: 3, isDeleted: true);
            _context.Submissions.Add(submission);
            await _context.SaveChangesAsync();

            var result = await _repository.GetByIdWithDetailsAsync(submission.SubmissionId);

            Assert.NotNull(result);
            Assert.Equal(submission.SubmissionId, result.SubmissionId);
            Assert.NotNull(result.Student);
            Assert.NotNull(result.Assignment);
        }

        [Fact]
        public async Task GetByAssignmentIdAsync_ShouldReturnOnlyNonDeletedSubmissionsForAssignment()
        {
            var assignment = await SeedAssignmentAsync();
            var sub1 = CreateSampleSubmission(assignment.AssignmentId, studentId: 3);
            var sub2 = CreateSampleSubmission(assignment.AssignmentId, studentId: 4, isDeleted: true);
            _context.Submissions.AddRange(sub1, sub2);
            await _context.SaveChangesAsync();

            var result = await _repository.GetByAssignmentIdAsync(assignment.AssignmentId);

            Assert.Single(result);
            Assert.Equal(sub1.SubmissionId, result[0].SubmissionId);
            Assert.False(result[0].IsDeleted);
            Assert.NotNull(result[0].Student);
        }

        [Fact]
        public async Task GetPagedAsync_ShouldFilterByAssignmentAndStudent()
        {
            var a1 = await SeedAssignmentAsync("A1");
            var a2 = await SeedAssignmentAsync("A2");

            _context.Submissions.AddRange(
                CreateSampleSubmission(a1.AssignmentId, studentId: 3),
                CreateSampleSubmission(a1.AssignmentId, studentId: 4),
                CreateSampleSubmission(a2.AssignmentId, studentId: 3)
            );
            await _context.SaveChangesAsync();

            var (items, totalRecords) = await _repository.GetPagedAsync(
                pageNumber: 1,
                pageSize: 10,
                sortBy: null,
                sortOrder: null,
                assignmentId: a1.AssignmentId,
                studentId: 3,
                status: null);

            Assert.Equal(1, totalRecords);
            Assert.Single(items);
            Assert.Equal(a1.AssignmentId, items[0].AssignmentId);
            Assert.Equal(3, items[0].StudentId);
        }

        [Fact]
        public async Task GetPagedAsync_ShouldFilterByStatus()
        {
            var a1 = await SeedAssignmentAsync("Status Test Assignment");

            _context.Submissions.AddRange(
                CreateSampleSubmission(a1.AssignmentId, studentId: 3, status: "Submitted"),
                CreateSampleSubmission(a1.AssignmentId, studentId: 4, status: "Graded")
            );
            await _context.SaveChangesAsync();

            var (items, totalRecords) = await _repository.GetPagedAsync(
                pageNumber: 1,
                pageSize: 10,
                sortBy: null,
                sortOrder: null,
                assignmentId: null,
                studentId: null,
                status: "Graded");

            Assert.Equal(1, totalRecords);
            Assert.Single(items);
            Assert.Equal("Graded", items[0].Status);
        }

        [Fact]
        public async Task GetPagedAsync_ShouldExcludeDeletedSubmissions()
        {
            var a1 = await SeedAssignmentAsync();

            _context.Submissions.AddRange(
                CreateSampleSubmission(a1.AssignmentId, studentId: 3, isDeleted: false),
                CreateSampleSubmission(a1.AssignmentId, studentId: 4, isDeleted: true)
            );
            await _context.SaveChangesAsync();

            var (items, totalRecords) = await _repository.GetPagedAsync(
                pageNumber: 1,
                pageSize: 10,
                sortBy: null,
                sortOrder: null,
                assignmentId: null,
                studentId: null,
                status: null);

            Assert.DoesNotContain(items, s => s.IsDeleted);
        }

        [Fact]
        public async Task Update_ShouldPersistGradingDetails_WhenSaveChangesAsyncIsCalled()
        {
            var assignment = await SeedAssignmentAsync();
            var submission = CreateSampleSubmission(assignment.AssignmentId, studentId: 3);
            _context.Submissions.Add(submission);
            await _context.SaveChangesAsync();

            var toUpdate = await _repository.GetEntityByIdAsync(submission.SubmissionId);
            Assert.NotNull(toUpdate);
            toUpdate.MarksObtained = 95;
            toUpdate.Remarks = "Excellent work!";
            toUpdate.Status = "Graded";
            toUpdate.GradedAt = DateTime.UtcNow;
            toUpdate.GradedBy = 2;
            toUpdate.UpdatedAt = DateTime.UtcNow;

            await _repository.SaveChangesAsync();

            var updated = await _context.Submissions.AsNoTracking().FirstOrDefaultAsync(s => s.SubmissionId == submission.SubmissionId);
            Assert.NotNull(updated);
            Assert.Equal(95, updated.MarksObtained);
            Assert.Equal("Excellent work!", updated.Remarks);
            Assert.Equal("Graded", updated.Status);
            Assert.Equal(2, updated.GradedBy);
            Assert.NotNull(updated.GradedAt);
            Assert.NotNull(updated.UpdatedAt);
        }

        [Fact]
        public async Task DeleteAsync_WhenSubmissionExists_ShouldSoftDelete_AndReturnTrue()
        {
            var assignment = await SeedAssignmentAsync();
            var submission = CreateSampleSubmission(assignment.AssignmentId, studentId: 3);
            _context.Submissions.Add(submission);
            await _context.SaveChangesAsync();

            var result = await _repository.DeleteAsync(submission.SubmissionId);

            Assert.True(result);

            var dbSubmission = await _context.Submissions.AsNoTracking().FirstOrDefaultAsync(s => s.SubmissionId == submission.SubmissionId);
            Assert.NotNull(dbSubmission);
            Assert.True(dbSubmission.IsDeleted);
            Assert.NotNull(dbSubmission.UpdatedAt);
        }

        [Fact]
        public async Task DeleteAsync_WhenSubmissionDoesNotExist_ShouldReturnFalse()
        {
            var result = await _repository.DeleteAsync(9999);

            Assert.False(result);
        }

        [Fact]
        public async Task DeleteAsync_WhenSubmissionAlreadyDeleted_ShouldReturnFalse()
        {
            var assignment = await SeedAssignmentAsync();
            var submission = CreateSampleSubmission(assignment.AssignmentId, studentId: 3, isDeleted: true);
            _context.Submissions.Add(submission);
            await _context.SaveChangesAsync();

            var result = await _repository.DeleteAsync(submission.SubmissionId);

            Assert.False(result);
        }
    }
}
