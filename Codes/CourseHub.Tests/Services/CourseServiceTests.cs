using AutoMapper;
using CourseHub.Lab26.DTOs.Assignments;
using CourseHub.Lab26.DTOs.Courses;
using CourseHub.Lab26.Mappings;
using CourseHub.Lab26.Models;
using CourseHub.Lab26.Repositories;
using CourseHub.Lab26.Services;
using Moq;

namespace CourseHub.Tests.Services
{
    public class CourseServiceTests
    {
        // ─── shared fixtures ───────────────────────────────────────────────
        private readonly Mock<ICourseRepository>     _courseRepoMock      = new();
        private readonly Mock<IAssignmentRepository> _assignmentRepoMock  = new();
        private readonly IMapper                      _mapper;

        private CourseService CreateService() =>
            new(_courseRepoMock.Object, _assignmentRepoMock.Object, _mapper);

        public CourseServiceTests()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<CourseMappingProfile>();
                cfg.AddProfile<AssignmentMappingProfile>();
            });
            _mapper = config.CreateMapper();
        }

        // ─── helpers ───────────────────────────────────────────────────────
        private static Course MakeCourse(int id = 1, string code = "CS101", string title = "Intro to CS", int facultyId = 10, int credits = 3, bool deleted = false) =>
            new()
            {
                CourseId    = id,
                CourseCode  = code,
                CourseTitle = title,
                FacultyId   = facultyId,
                Credits     = credits,
                IsDeleted   = deleted,
                CreatedAt   = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                Faculty     = new User { UserId = facultyId, FullName = "Prof. Smith", Email = "smith@test.com" }
            };

        private static CourseCreateDto MakeCreateDto(string code = "CS101", string title = "Intro to CS", int facultyId = 10, int credits = 3) =>
            new() { CourseCode = code, CourseTitle = title, FacultyId = facultyId, Credits = credits };

        private static CourseUpdateDto MakeUpdateDto(string code = "CS102", string title = "Updated Title", int facultyId = 10, int credits = 4) =>
            new() { CourseCode = code, CourseTitle = title, FacultyId = facultyId, Credits = credits };

        // ═══════════════════════════════════════════════════════════════════
        // GetAllCoursesAsync
        // ═══════════════════════════════════════════════════════════════════

        [Fact]
        public async Task GetAllCoursesAsync_ReturnsAllCourses_WhenCoursesExist()
        {
            var courses = new List<Course>
            {
                MakeCourse(1, "CS101", "Intro to CS"),
                MakeCourse(2, "CS102", "Data Structures")
            };
            _courseRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(courses);

            var result = await CreateService().GetAllCoursesAsync();

            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Equal("CS101", result[0].CourseCode);
            Assert.Equal("CS102", result[1].CourseCode);
        }

        [Fact]
        public async Task GetAllCoursesAsync_ReturnsEmptyList_WhenNoCourses()
        {
            _courseRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Course>());

            var result = await CreateService().GetAllCoursesAsync();

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAllCoursesAsync_MapsPropertiesCorrectly()
        {
            var course = MakeCourse(1, "CS101", "Intro to CS", 10, 3);
            _courseRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Course> { course });

            var result = await CreateService().GetAllCoursesAsync();

            var dto = result.Single();
            Assert.Equal(1, dto.CourseId);
            Assert.Equal("CS101", dto.CourseCode);
            Assert.Equal("Intro to CS", dto.CourseTitle);
            Assert.Equal(10, dto.FacultyId);
            Assert.Equal(3, dto.Credits);
            Assert.Equal("Prof. Smith", dto.FacultyFullName);
        }

        [Fact]
        public async Task GetAllCoursesAsync_CallsRepositoryExactlyOnce()
        {
            _courseRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Course>());

            await CreateService().GetAllCoursesAsync();

            _courseRepoMock.Verify(r => r.GetAllAsync(), Times.Once);
        }

        // ═══════════════════════════════════════════════════════════════════
        // GetCourseByIdAsync
        // ═══════════════════════════════════════════════════════════════════

        [Fact]
        public async Task GetCourseByIdAsync_ReturnsCourseDto_WhenCourseExists()
        {
            var course = MakeCourse(5, "CS201");
            _courseRepoMock.Setup(r => r.GetByIdWithFacultyAsync(5)).ReturnsAsync(course);

            var result = await CreateService().GetCourseByIdAsync(5);

            Assert.NotNull(result);
            Assert.Equal(5, result.CourseId);
            Assert.Equal("CS201", result.CourseCode);
        }

        [Fact]
        public async Task GetCourseByIdAsync_ReturnsNull_WhenCourseDoesNotExist()
        {
            _courseRepoMock.Setup(r => r.GetByIdWithFacultyAsync(99)).ReturnsAsync((Course?)null);

            var result = await CreateService().GetCourseByIdAsync(99);

            Assert.Null(result);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(5)]
        [InlineData(100)]
        public async Task GetCourseByIdAsync_PassesCorrectIdToRepository(int courseId)
        {
            _courseRepoMock.Setup(r => r.GetByIdWithFacultyAsync(courseId)).ReturnsAsync((Course?)null);

            await CreateService().GetCourseByIdAsync(courseId);

            _courseRepoMock.Verify(r => r.GetByIdWithFacultyAsync(courseId), Times.Once);
        }

        [Fact]
        public async Task GetCourseByIdAsync_MapsAllResponseProperties()
        {
            var course = MakeCourse(3, "CS300", "Algorithms", 7, 4);
            _courseRepoMock.Setup(r => r.GetByIdWithFacultyAsync(3)).ReturnsAsync(course);

            var result = await CreateService().GetCourseByIdAsync(3);

            Assert.NotNull(result);
            Assert.Equal(3,            result.CourseId);
            Assert.Equal("CS300",      result.CourseCode);
            Assert.Equal("Algorithms", result.CourseTitle);
            Assert.Equal(7,            result.FacultyId);
            Assert.Equal(4,            result.Credits);
            Assert.Equal("Prof. Smith",result.FacultyFullName);
        }

        // ═══════════════════════════════════════════════════════════════════
        // CreateCourseAsync
        // ═══════════════════════════════════════════════════════════════════

        [Fact]
        public async Task CreateCourseAsync_ReturnsCourseResponseDto_OnSuccess()
        {
            var createDto = MakeCreateDto("CS101", "Intro to CS", 10, 3);
            var savedCourse = MakeCourse(1, "CS101", "Intro to CS", 10, 3);

            _courseRepoMock
                .Setup(r => r.AddAsync(It.IsAny<Course>()))
                .Callback<Course>(c => c.CourseId = 1)
                .ReturnsAsync((Course c) => c);

            _courseRepoMock
                .Setup(r => r.GetByIdWithFacultyAsync(1))
                .ReturnsAsync(savedCourse);

            var result = await CreateService().CreateCourseAsync(createDto);

            Assert.NotNull(result);
            Assert.Equal("CS101",       result.CourseCode);
            Assert.Equal("Intro to CS", result.CourseTitle);
            Assert.Equal(10,            result.FacultyId);
            Assert.Equal(3,             result.Credits);
        }

        [Fact]
        public async Task CreateCourseAsync_CallsRepositoryAddOnce()
        {
            var createDto = MakeCreateDto();
            var savedCourse = MakeCourse(1);

            _courseRepoMock
                .Setup(r => r.AddAsync(It.IsAny<Course>()))
                .Callback<Course>(c => c.CourseId = 1)
                .ReturnsAsync((Course c) => c);

            _courseRepoMock.Setup(r => r.GetByIdWithFacultyAsync(1)).ReturnsAsync(savedCourse);

            await CreateService().CreateCourseAsync(createDto);

            _courseRepoMock.Verify(r => r.AddAsync(It.IsAny<Course>()), Times.Once);
        }

        [Theory]
        [InlineData("CS101", "Intro to CS",     10, 3)]
        [InlineData("CS202", "Data Structures",  5, 4)]
        [InlineData("CS303", "Algorithms",        7, 2)]
        public async Task CreateCourseAsync_MapsCreateDtoToEntityCorrectly(
            string code, string title, int facultyId, int credits)
        {
            var createDto = MakeCreateDto(code, title, facultyId, credits);
            Course? capturedCourse = null;

            _courseRepoMock
                .Setup(r => r.AddAsync(It.IsAny<Course>()))
                .Callback<Course>(c => { capturedCourse = c; c.CourseId = 1; })
                .ReturnsAsync((Course c) => c);

            _courseRepoMock.Setup(r => r.GetByIdWithFacultyAsync(1))
                .ReturnsAsync(MakeCourse(1, code, title, facultyId, credits));

            await CreateService().CreateCourseAsync(createDto);

            Assert.NotNull(capturedCourse);
            Assert.Equal(code,     capturedCourse!.CourseCode);
            Assert.Equal(title,    capturedCourse.CourseTitle);
            Assert.Equal(facultyId,capturedCourse.FacultyId);
            Assert.Equal(credits,  capturedCourse.Credits);
            Assert.False(capturedCourse.IsDeleted);
        }

        [Fact]
        public async Task CreateCourseAsync_FetchesCourseWithFacultyAfterSave()
        {
            var createDto = MakeCreateDto();
            var savedCourse = MakeCourse(1);

            _courseRepoMock
                .Setup(r => r.AddAsync(It.IsAny<Course>()))
                .Callback<Course>(c => c.CourseId = 1)
                .ReturnsAsync((Course c) => c);

            _courseRepoMock.Setup(r => r.GetByIdWithFacultyAsync(1)).ReturnsAsync(savedCourse);

            await CreateService().CreateCourseAsync(createDto);

            _courseRepoMock.Verify(r => r.GetByIdWithFacultyAsync(1), Times.Once);
        }

        [Fact]
        public async Task CreateCourseAsync_IsDeletedDefaultsFalse()
        {
            var createDto = MakeCreateDto();
            Course? capturedCourse = null;

            _courseRepoMock
                .Setup(r => r.AddAsync(It.IsAny<Course>()))
                .Callback<Course>(c => { capturedCourse = c; c.CourseId = 1; })
                .ReturnsAsync((Course c) => c);

            _courseRepoMock.Setup(r => r.GetByIdWithFacultyAsync(1))
                .ReturnsAsync(MakeCourse(1));

            await CreateService().CreateCourseAsync(createDto);

            Assert.NotNull(capturedCourse);
            Assert.False(capturedCourse!.IsDeleted);
        }

        // ═══════════════════════════════════════════════════════════════════
        // UpdateCourseAsync
        // ═══════════════════════════════════════════════════════════════════

        [Fact]
        public async Task UpdateCourseAsync_ReturnsUpdatedDto_WhenCourseExists()
        {
            var existing = MakeCourse(1, "CS101", "Old Title");
            var updateDto = MakeUpdateDto("CS102", "New Title");
            var updatedCourse = MakeCourse(1, "CS102", "New Title", 10, 4);

            _courseRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
            _courseRepoMock.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);
            _courseRepoMock.Setup(r => r.GetByIdWithFacultyAsync(1)).ReturnsAsync(updatedCourse);

            var result = await CreateService().UpdateCourseAsync(1, updateDto);

            Assert.NotNull(result);
            Assert.Equal("CS102",     result.CourseCode);
            Assert.Equal("New Title", result.CourseTitle);
        }

        [Fact]
        public async Task UpdateCourseAsync_ReturnsNull_WhenCourseDoesNotExist()
        {
            _courseRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Course?)null);

            var result = await CreateService().UpdateCourseAsync(99, MakeUpdateDto());

            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateCourseAsync_ReturnsNull_WhenCourseIsSoftDeleted()
        {
            var deleted = MakeCourse(1, deleted: true);
            _courseRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(deleted);

            var result = await CreateService().UpdateCourseAsync(1, MakeUpdateDto());

            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateCourseAsync_CallsSaveChanges_WhenCourseExists()
        {
            var existing = MakeCourse(1);
            _courseRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
            _courseRepoMock.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);
            _courseRepoMock.Setup(r => r.GetByIdWithFacultyAsync(1)).ReturnsAsync(MakeCourse(1));

            await CreateService().UpdateCourseAsync(1, MakeUpdateDto());

            _courseRepoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateCourseAsync_DoesNotCallSaveChanges_WhenCourseNotFound()
        {
            _courseRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Course?)null);

            await CreateService().UpdateCourseAsync(99, MakeUpdateDto());

            _courseRepoMock.Verify(r => r.SaveChangesAsync(), Times.Never);
        }

        [Theory]
        [InlineData("CS200", "Advanced Algorithms", 5, 4)]
        [InlineData("CS300", "Machine Learning",    8, 3)]
        public async Task UpdateCourseAsync_AppliesAllFieldsFromUpdateDto(
            string code, string title, int facultyId, int credits)
        {
            var existing = MakeCourse(1);
            var updateDto = MakeUpdateDto(code, title, facultyId, credits);

            _courseRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
            _courseRepoMock.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);
            _courseRepoMock.Setup(r => r.GetByIdWithFacultyAsync(1))
                .ReturnsAsync(MakeCourse(1, code, title, facultyId, credits));

            var result = await CreateService().UpdateCourseAsync(1, updateDto);

            Assert.NotNull(result);
            Assert.Equal(code,     result.CourseCode);
            Assert.Equal(title,    result.CourseTitle);
            Assert.Equal(facultyId,result.FacultyId);
            Assert.Equal(credits,  result.Credits);
        }

        // ═══════════════════════════════════════════════════════════════════
        // DeleteCourseAsync
        // ═══════════════════════════════════════════════════════════════════

        [Fact]
        public async Task DeleteCourseAsync_ReturnsTrue_WhenCourseExists()
        {
            _courseRepoMock.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);

            var result = await CreateService().DeleteCourseAsync(1);

            Assert.True(result);
        }

        [Fact]
        public async Task DeleteCourseAsync_ReturnsFalse_WhenCourseDoesNotExist()
        {
            _courseRepoMock.Setup(r => r.DeleteAsync(99)).ReturnsAsync(false);

            var result = await CreateService().DeleteCourseAsync(99);

            Assert.False(result);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(5)]
        [InlineData(42)]
        public async Task DeleteCourseAsync_CallsRepositoryWithCorrectId(int courseId)
        {
            _courseRepoMock.Setup(r => r.DeleteAsync(courseId)).ReturnsAsync(true);

            await CreateService().DeleteCourseAsync(courseId);

            _courseRepoMock.Verify(r => r.DeleteAsync(courseId), Times.Once);
        }

        // ═══════════════════════════════════════════════════════════════════
        // GetCourseEntityByIdAsync
        // ═══════════════════════════════════════════════════════════════════

        [Fact]
        public async Task GetCourseEntityByIdAsync_ReturnsEntity_WhenExists()
        {
            var course = MakeCourse(1);
            _courseRepoMock.Setup(r => r.GetEntityByIdAsync(1)).ReturnsAsync(course);

            var result = await CreateService().GetCourseEntityByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.CourseId);
        }

        [Fact]
        public async Task GetCourseEntityByIdAsync_ReturnsNull_WhenNotFound()
        {
            _courseRepoMock.Setup(r => r.GetEntityByIdAsync(99)).ReturnsAsync((Course?)null);

            var result = await CreateService().GetCourseEntityByIdAsync(99);

            Assert.Null(result);
        }

        // ═══════════════════════════════════════════════════════════════════
        // GetCourseByCodeAsync
        // ═══════════════════════════════════════════════════════════════════

        [Fact]
        public async Task GetCourseByCodeAsync_ReturnsCourseDto_WhenCodeMatches()
        {
            var course = MakeCourse(1, "CS101");
            _courseRepoMock.Setup(r => r.GetByCodeAsync("CS101")).ReturnsAsync(course);

            var result = await CreateService().GetCourseByCodeAsync("CS101");

            Assert.NotNull(result);
            Assert.Equal("CS101", result.CourseCode);
        }

        [Fact]
        public async Task GetCourseByCodeAsync_ReturnsNull_WhenCodeNotFound()
        {
            _courseRepoMock.Setup(r => r.GetByCodeAsync("UNKNOWN")).ReturnsAsync((Course?)null);

            var result = await CreateService().GetCourseByCodeAsync("UNKNOWN");

            Assert.Null(result);
        }

        [Theory]
        [InlineData("CS101")]
        [InlineData("MATH201")]
        [InlineData("PHY301")]
        public async Task GetCourseByCodeAsync_PassesCorrectCodeToRepository(string code)
        {
            _courseRepoMock.Setup(r => r.GetByCodeAsync(code)).ReturnsAsync((Course?)null);

            await CreateService().GetCourseByCodeAsync(code);

            _courseRepoMock.Verify(r => r.GetByCodeAsync(code), Times.Once);
        }

        // ═══════════════════════════════════════════════════════════════════
        // GetCourseAssignmentsAsync
        // ═══════════════════════════════════════════════════════════════════

        [Fact]
        public async Task GetCourseAssignmentsAsync_ReturnsNull_WhenCourseDoesNotExist()
        {
            _courseRepoMock.Setup(r => r.ExistsAsync(99)).ReturnsAsync(false);

            var result = await CreateService().GetCourseAssignmentsAsync(99);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetCourseAssignmentsAsync_ReturnsEmptyList_WhenNoAssignments()
        {
            _courseRepoMock.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
            _assignmentRepoMock.Setup(r => r.GetByCourseIdAsync(1)).ReturnsAsync(new List<Assignment>());

            var result = await CreateService().GetCourseAssignmentsAsync(1);

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetCourseAssignmentsAsync_ReturnsAssignments_WhenCourseExists()
        {
            _courseRepoMock.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);

            var assignments = new List<Assignment>
            {
                new()
                {
                    AssignmentId = 1,
                    CourseId     = 1,
                    Title        = "Assignment 1",
                    MaxMarks     = 100,
                    DueDate      = DateTime.UtcNow.AddDays(7),
                    CreatedAt    = DateTime.UtcNow,
                    IsDeleted    = false,
                    Course       = MakeCourse(1)
                }
            };

            _assignmentRepoMock.Setup(r => r.GetByCourseIdAsync(1)).ReturnsAsync(assignments);

            var result = await CreateService().GetCourseAssignmentsAsync(1);

            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("Assignment 1", result[0].Title);
        }

        [Fact]
        public async Task GetCourseAssignmentsAsync_DoesNotQueryAssignments_WhenCourseNotFound()
        {
            _courseRepoMock.Setup(r => r.ExistsAsync(99)).ReturnsAsync(false);

            await CreateService().GetCourseAssignmentsAsync(99);

            _assignmentRepoMock.Verify(r => r.GetByCourseIdAsync(It.IsAny<int>()), Times.Never);
        }
    }
}
