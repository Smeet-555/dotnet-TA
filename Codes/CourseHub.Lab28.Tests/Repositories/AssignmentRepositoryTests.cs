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
    public class AssignmentRepositoryTests : IDisposable
    {
        private readonly CourseHubDbContext _context;
        private readonly AssignmentRepository _repository;

        public AssignmentRepositoryTests()
        {
            _context = TestDbContextFactory.Create();
            _repository = new AssignmentRepository(_context);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        private Assignment CreateSampleAssignment(
            string title = "Assignment 1",
            int courseId = 1,
            int createdBy = 2,
            int maxMarks = 100,
            bool isDeleted = false)
        {
            return new Assignment
            {
                CourseId = courseId,
                Title = title,
                Description = $"{title} Description",
                DueDate = DateTime.UtcNow.AddDays(7),
                MaxMarks = maxMarks,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = isDeleted
            };
        }

        [Fact]
        public async Task AddAsync_ShouldAddAssignment_AndReturnEntityWithId()
        {
            var assignment = CreateSampleAssignment("New Lab Assignment");

            var result = await _repository.AddAsync(assignment);

            Assert.NotNull(result);
            Assert.True(result.AssignmentId > 0);

            var dbAssignment = await _context.Assignments.AsNoTracking().FirstOrDefaultAsync(a => a.AssignmentId == result.AssignmentId);
            Assert.NotNull(dbAssignment);
            Assert.Equal("New Lab Assignment", dbAssignment.Title);
            Assert.Equal(1, dbAssignment.CourseId);
            Assert.Equal(2, dbAssignment.CreatedBy);
            Assert.False(dbAssignment.IsDeleted);
        }

        [Fact]
        public async Task AddRangeAsync_ShouldAddMultipleAssignments_AndReturnList()
        {
            var list = new List<Assignment>
            {
                CreateSampleAssignment("Bulk 1"),
                CreateSampleAssignment("Bulk 2"),
                CreateSampleAssignment("Bulk 3")
            };

            var result = await _repository.AddRangeAsync(list);

            Assert.NotNull(result);
            Assert.Equal(3, result.Count);
            Assert.All(result, a => Assert.True(a.AssignmentId > 0));

            var count = await _context.Assignments.CountAsync(a => a.Title.StartsWith("Bulk"));
            Assert.Equal(3, count);
        }

        [Fact]
        public async Task GetByIdAsync_WhenAssignmentExists_ShouldReturnAssignment()
        {
            var assignment = CreateSampleAssignment("Find By Id");
            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync();

            var result = await _repository.GetByIdAsync(assignment.AssignmentId);

            Assert.NotNull(result);
            Assert.Equal(assignment.AssignmentId, result.AssignmentId);
            Assert.Equal("Find By Id", result.Title);
        }

        [Fact]
        public async Task GetByIdAsync_WhenAssignmentDoesNotExist_ShouldReturnNull()
        {
            var result = await _repository.GetByIdAsync(9999);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByIdWithCourseAsync_WhenAssignmentExists_ShouldIncludeCourse()
        {
            var assignment = CreateSampleAssignment("With Course");
            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync();

            var result = await _repository.GetByIdWithCourseAsync(assignment.AssignmentId);

            Assert.NotNull(result);
            Assert.Equal(assignment.AssignmentId, result.AssignmentId);
            Assert.NotNull(result.Course);
            Assert.Equal(1, result.Course.CourseId);
            Assert.Equal("2401CS521", result.Course.CourseCode);
        }

        [Fact]
        public async Task GetByIdWithCourseAsync_WhenAssignmentIsDeleted_ShouldReturnNull()
        {
            var assignment = CreateSampleAssignment("Deleted With Course", isDeleted: true);
            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync();

            var result = await _repository.GetByIdWithCourseAsync(assignment.AssignmentId);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetEntityByIdAsync_WhenAssignmentExistsAndNotDeleted_ShouldReturnAssignment()
        {
            var assignment = CreateSampleAssignment("Entity Test");
            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync();

            var result = await _repository.GetEntityByIdAsync(assignment.AssignmentId);

            Assert.NotNull(result);
            Assert.Equal(assignment.AssignmentId, result.AssignmentId);
            Assert.False(result.IsDeleted);
        }

        [Fact]
        public async Task GetEntityByIdAsync_WhenAssignmentIsDeleted_ShouldReturnNull()
        {
            var assignment = CreateSampleAssignment("Deleted Entity Test", isDeleted: true);
            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync();

            var result = await _repository.GetEntityByIdAsync(assignment.AssignmentId);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetPagedAsync_ShouldFilterByCourseId_AndReturnPagedResults()
        {
            _context.Assignments.AddRange(
                CreateSampleAssignment("C1 A1", courseId: 1),
                CreateSampleAssignment("C1 A2", courseId: 1),
                CreateSampleAssignment("C2 A1", courseId: 2)
            );
            await _context.SaveChangesAsync();

            var (items, totalRecords) = await _repository.GetPagedAsync(
                pageNumber: 1,
                pageSize: 10,
                sortBy: null,
                sortOrder: null,
                courseId: 1,
                title: null);

            Assert.Equal(2, totalRecords);
            Assert.Equal(2, items.Count);
            Assert.All(items, a => Assert.Equal(1, a.CourseId));
        }

        [Fact]
        public async Task GetPagedAsync_ShouldFilterByTitle()
        {
            _context.Assignments.AddRange(
                CreateSampleAssignment("Midterm Exam"),
                CreateSampleAssignment("Final Project"),
                CreateSampleAssignment("Midterm Quiz")
            );
            await _context.SaveChangesAsync();

            var (items, totalRecords) = await _repository.GetPagedAsync(
                pageNumber: 1,
                pageSize: 10,
                sortBy: "title",
                sortOrder: "asc",
                courseId: null,
                title: "Midterm");

            Assert.Equal(2, totalRecords);
            Assert.Equal(2, items.Count);
            Assert.All(items, a => Assert.Contains("Midterm", a.Title));
        }

        [Fact]
        public async Task GetPagedAsync_ShouldExcludeDeletedAssignments()
        {
            _context.Assignments.AddRange(
                CreateSampleAssignment("Active 1"),
                CreateSampleAssignment("Deleted 1", isDeleted: true)
            );
            await _context.SaveChangesAsync();

            var (items, totalRecords) = await _repository.GetPagedAsync(
                pageNumber: 1,
                pageSize: 10,
                sortBy: null,
                sortOrder: null,
                courseId: null,
                title: null);

            Assert.DoesNotContain(items, a => a.IsDeleted);
        }

        [Fact]
        public async Task GetByCourseIdAsync_ShouldReturnOnlyNonDeletedAssignmentsForCourse()
        {
            _context.Assignments.AddRange(
                CreateSampleAssignment("Course 1 Task A", courseId: 1),
                CreateSampleAssignment("Course 1 Task B", courseId: 1),
                CreateSampleAssignment("Course 1 Task C (Deleted)", courseId: 1, isDeleted: true),
                CreateSampleAssignment("Course 2 Task A", courseId: 2)
            );
            await _context.SaveChangesAsync();

            var result = await _repository.GetByCourseIdAsync(1);

            Assert.Equal(2, result.Count);
            Assert.All(result, a =>
            {
                Assert.Equal(1, a.CourseId);
                Assert.False(a.IsDeleted);
                Assert.NotNull(a.Course);
            });
        }

        [Fact]
        public async Task GetByIdsWithCourseAsync_ShouldReturnMatchingAssignmentsWithCourse()
        {
            var a1 = CreateSampleAssignment("Multi 1");
            var a2 = CreateSampleAssignment("Multi 2");
            var a3 = CreateSampleAssignment("Multi 3");
            _context.Assignments.AddRange(a1, a2, a3);
            await _context.SaveChangesAsync();

            var ids = new List<int> { a1.AssignmentId, a3.AssignmentId };
            var result = await _repository.GetByIdsWithCourseAsync(ids);

            Assert.Equal(2, result.Count);
            Assert.Contains(result, a => a.AssignmentId == a1.AssignmentId);
            Assert.Contains(result, a => a.AssignmentId == a3.AssignmentId);
            Assert.All(result, a => Assert.NotNull(a.Course));
        }

        [Fact]
        public async Task Update_ShouldPersistChanges_WhenSaveChangesAsyncIsCalled()
        {
            var assignment = CreateSampleAssignment("Original Title", maxMarks: 50);
            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync();

            var toUpdate = await _repository.GetByIdAsync(assignment.AssignmentId);
            Assert.NotNull(toUpdate);
            toUpdate.Title = "Updated Assignment Title";
            toUpdate.MaxMarks = 100;
            toUpdate.UpdatedAt = DateTime.UtcNow;

            await _repository.SaveChangesAsync();

            var updated = await _context.Assignments.AsNoTracking().FirstOrDefaultAsync(a => a.AssignmentId == assignment.AssignmentId);
            Assert.NotNull(updated);
            Assert.Equal("Updated Assignment Title", updated.Title);
            Assert.Equal(100, updated.MaxMarks);
            Assert.NotNull(updated.UpdatedAt);
        }

        [Fact]
        public async Task DeleteAsync_WhenAssignmentExists_ShouldSoftDelete_AndReturnTrue()
        {
            var assignment = CreateSampleAssignment("To Delete");
            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync();

            var result = await _repository.DeleteAsync(assignment.AssignmentId);

            Assert.True(result);

            var dbAssignment = await _context.Assignments.AsNoTracking().FirstOrDefaultAsync(a => a.AssignmentId == assignment.AssignmentId);
            Assert.NotNull(dbAssignment);
            Assert.True(dbAssignment.IsDeleted);
            Assert.NotNull(dbAssignment.UpdatedAt);
        }

        [Fact]
        public async Task DeleteAsync_WhenAssignmentDoesNotExist_ShouldReturnFalse()
        {
            var result = await _repository.DeleteAsync(9999);

            Assert.False(result);
        }

        [Fact]
        public async Task DeleteAsync_WhenAssignmentAlreadyDeleted_ShouldReturnFalse()
        {
            var assignment = CreateSampleAssignment("Already Deleted", isDeleted: true);
            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync();

            var result = await _repository.DeleteAsync(assignment.AssignmentId);

            Assert.False(result);
        }

        [Fact]
        public async Task ExistsAsync_WhenAssignmentExistsAndNotDeleted_ShouldReturnTrue()
        {
            var assignment = CreateSampleAssignment("Exists Check");
            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync();

            var result = await _repository.ExistsAsync(assignment.AssignmentId);

            Assert.True(result);
        }

        [Fact]
        public async Task ExistsAsync_WhenAssignmentDoesNotExist_ShouldReturnFalse()
        {
            var result = await _repository.ExistsAsync(9999);

            Assert.False(result);
        }

        [Fact]
        public async Task ExistsAsync_WhenAssignmentIsDeleted_ShouldReturnFalse()
        {
            var assignment = CreateSampleAssignment("Deleted Exists Check", isDeleted: true);
            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync();

            var result = await _repository.ExistsAsync(assignment.AssignmentId);

            Assert.False(result);
        }
    }
}
