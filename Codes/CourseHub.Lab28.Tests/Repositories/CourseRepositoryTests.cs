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
    public class CourseRepositoryTests : IDisposable
    {
        private readonly CourseHubDbContext _context;
        private readonly CourseRepository _repository;

        public CourseRepositoryTests()
        {
            _context = TestDbContextFactory.Create();
            _repository = new CourseRepository(_context);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        [Fact]
        public async Task AddAsync_ShouldAddCourseToDatabase_AndReturnEntityWithId()
        {
            var newCourse = new Course
            {
                CourseCode = "TEST101",
                CourseTitle = "Introduction to Cloud Computing",
                FacultyId = 2,
                Credits = 4,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _repository.AddAsync(newCourse);

            Assert.NotNull(result);
            Assert.True(result.CourseId > 0);

            var dbCourse = await _context.Courses.AsNoTracking().FirstOrDefaultAsync(c => c.CourseId == result.CourseId);
            Assert.NotNull(dbCourse);
            Assert.Equal("TEST101", dbCourse.CourseCode);
            Assert.Equal("Introduction to Cloud Computing", dbCourse.CourseTitle);
            Assert.Equal(4, dbCourse.Credits);
            Assert.Equal(2, dbCourse.FacultyId);
            Assert.False(dbCourse.IsDeleted);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnOnlyNonDeletedCourses_WithFacultyLoaded()
        {
            var deletedCourse = new Course
            {
                CourseCode = "DEL101",
                CourseTitle = "Deleted Course",
                FacultyId = 2,
                Credits = 3,
                IsDeleted = true,
                CreatedAt = DateTime.UtcNow
            };
            _context.Courses.Add(deletedCourse);
            await _context.SaveChangesAsync();

            var result = await _repository.GetAllAsync();

            Assert.NotEmpty(result);
            Assert.DoesNotContain(result, c => c.IsDeleted);
            Assert.DoesNotContain(result, c => c.CourseCode == "DEL101");
            Assert.All(result, c => Assert.NotNull(c.Faculty));
        }

        [Fact]
        public async Task GetByIdAsync_WhenCourseExists_ShouldReturnCourse()
        {
            var result = await _repository.GetByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.CourseId);
            Assert.Equal("2401CS521", result.CourseCode);
        }

        [Fact]
        public async Task GetByIdAsync_WhenCourseDoesNotExist_ShouldReturnNull()
        {
            var result = await _repository.GetByIdAsync(9999);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByIdWithFacultyAsync_WhenCourseExists_ShouldReturnCourseWithFaculty()
        {
            var result = await _repository.GetByIdWithFacultyAsync(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.CourseId);
            Assert.NotNull(result.Faculty);
            Assert.Equal(2, result.Faculty.UserId);
            Assert.Equal("Lab Faculty", result.Faculty.FullName);
        }

        [Fact]
        public async Task GetByIdWithFacultyAsync_WhenCourseIsDeleted_ShouldReturnNull()
        {
            var course = await _context.Courses.FindAsync(1);
            Assert.NotNull(course);
            course.IsDeleted = true;
            await _context.SaveChangesAsync();

            var result = await _repository.GetByIdWithFacultyAsync(1);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByCodeAsync_WhenCourseExists_ShouldReturnCourseWithFaculty()
        {
            var result = await _repository.GetByCodeAsync("2401CS521");

            Assert.NotNull(result);
            Assert.Equal(1, result.CourseId);
            Assert.NotNull(result.Faculty);
            Assert.Equal("2401CS521", result.CourseCode);
        }

        [Fact]
        public async Task GetByCodeAsync_WhenCourseDoesNotExist_ShouldReturnNull()
        {
            var result = await _repository.GetByCodeAsync("NONEXISTENT_CODE");

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByCodeAsync_WhenCourseIsDeleted_ShouldReturnNull()
        {
            var course = await _context.Courses.FindAsync(2);
            Assert.NotNull(course);
            course.IsDeleted = true;
            await _context.SaveChangesAsync();

            var result = await _repository.GetByCodeAsync("2401CS301");

            Assert.Null(result);
        }

        [Fact]
        public async Task GetEntityByIdAsync_WhenCourseExistsAndActive_ShouldReturnCourse()
        {
            var result = await _repository.GetEntityByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.CourseId);
            Assert.False(result.IsDeleted);
        }

        [Fact]
        public async Task GetEntityByIdAsync_WhenCourseIsDeleted_ShouldReturnNull()
        {
            var course = await _context.Courses.FindAsync(1);
            Assert.NotNull(course);
            course.IsDeleted = true;
            await _context.SaveChangesAsync();

            var result = await _repository.GetEntityByIdAsync(1);

            Assert.Null(result);
        }

        [Fact]
        public async Task Update_ShouldPersistChanges_WhenSaveChangesAsyncIsCalled()
        {
            var course = await _repository.GetByIdAsync(1);
            Assert.NotNull(course);

            course.CourseTitle = "Updated Advanced Web API";
            course.Credits = 5;
            course.UpdatedAt = DateTime.UtcNow;

            await _repository.SaveChangesAsync();

            var updatedCourse = await _context.Courses.AsNoTracking().FirstOrDefaultAsync(c => c.CourseId == 1);
            Assert.NotNull(updatedCourse);
            Assert.Equal("Updated Advanced Web API", updatedCourse.CourseTitle);
            Assert.Equal(5, updatedCourse.Credits);
            Assert.NotNull(updatedCourse.UpdatedAt);
        }

        [Fact]
        public async Task DeleteAsync_WhenCourseExists_ShouldSoftDeleteCourse_AndReturnTrue()
        {
            var result = await _repository.DeleteAsync(1);

            Assert.True(result);

            var dbCourse = await _context.Courses.AsNoTracking().FirstOrDefaultAsync(c => c.CourseId == 1);
            Assert.NotNull(dbCourse);
            Assert.True(dbCourse.IsDeleted);
            Assert.NotNull(dbCourse.UpdatedAt);
        }

        [Fact]
        public async Task DeleteAsync_WhenCourseDoesNotExist_ShouldReturnFalse()
        {
            var result = await _repository.DeleteAsync(9999);

            Assert.False(result);
        }

        [Fact]
        public async Task DeleteAsync_WhenCourseAlreadyDeleted_ShouldReturnFalse()
        {
            var course = await _context.Courses.FindAsync(1);
            Assert.NotNull(course);
            course.IsDeleted = true;
            await _context.SaveChangesAsync();

            var result = await _repository.DeleteAsync(1);

            Assert.False(result);
        }

        [Fact]
        public async Task ExistsAsync_WhenCourseExistsAndNotDeleted_ShouldReturnTrue()
        {
            var result = await _repository.ExistsAsync(1);

            Assert.True(result);
        }

        [Fact]
        public async Task ExistsAsync_WhenCourseDoesNotExist_ShouldReturnFalse()
        {
            var result = await _repository.ExistsAsync(9999);

            Assert.False(result);
        }

        [Fact]
        public async Task ExistsAsync_WhenCourseIsDeleted_ShouldReturnFalse()
        {
            var course = await _context.Courses.FindAsync(1);
            Assert.NotNull(course);
            course.IsDeleted = true;
            await _context.SaveChangesAsync();

            var result = await _repository.ExistsAsync(1);

            Assert.False(result);
        }
    }
}
