using AutoMapper;
using CourseHub.Lab26.DTOs.Assignments;
using CourseHub.Lab26.DTOs.Courses;
using CourseHub.Lab26.Models;
using CourseHub.Lab26.Repositories;

namespace CourseHub.Lab26.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;
        private readonly IAssignmentRepository _assignmentRepository;
        private readonly IMapper _mapper;

        public CourseService(
            ICourseRepository courseRepository,
            IAssignmentRepository assignmentRepository,
            IMapper mapper)
        {
            _courseRepository = courseRepository;
            _assignmentRepository = assignmentRepository;
            _mapper = mapper;
        }

        public async Task<List<CourseResponseDto>> GetAllCoursesAsync()
        {
            var courses = await _courseRepository.GetAllAsync();
            return _mapper.Map<List<CourseResponseDto>>(courses);
        }

        public async Task<CourseResponseDto?> GetCourseByIdAsync(int courseId)
        {
            var course = await _courseRepository.GetByIdWithFacultyAsync(courseId);
            return course == null ? null : _mapper.Map<CourseResponseDto>(course);
        }

        public async Task<Course?> GetCourseEntityByIdAsync(int courseId)
        {
            return await _courseRepository.GetEntityByIdAsync(courseId);
        }

        public async Task<CourseResponseDto?> GetCourseByCodeAsync(string code)
        {
            var course = await _courseRepository.GetByCodeAsync(code);
            return course == null ? null : _mapper.Map<CourseResponseDto>(course);
        }

        public async Task<CourseResponseDto> CreateCourseAsync(CourseCreateDto createDto)
        {
            var course = _mapper.Map<Course>(createDto);
            await _courseRepository.AddAsync(course);

            var courseWithFaculty = await _courseRepository.GetByIdWithFacultyAsync(course.CourseId);
            return _mapper.Map<CourseResponseDto>(courseWithFaculty);
        }

        public async Task<CourseResponseDto?> UpdateCourseAsync(int courseId, CourseUpdateDto updateDto)
        {
            var existingCourse = await _courseRepository.GetByIdAsync(courseId);
            if (existingCourse == null || existingCourse.IsDeleted) return null;

            _mapper.Map(updateDto, existingCourse);
            await _courseRepository.SaveChangesAsync();

            var courseWithFaculty = await _courseRepository.GetByIdWithFacultyAsync(courseId);
            return _mapper.Map<CourseResponseDto>(courseWithFaculty);
        }

        public async Task<bool> DeleteCourseAsync(int courseId)
        {
            return await _courseRepository.DeleteAsync(courseId);
        }

        public async Task<List<AssignmentResponseDto>?> GetCourseAssignmentsAsync(int courseId)
        {
            var exists = await _courseRepository.ExistsAsync(courseId);
            if (!exists) return null;

            var assignments = await _assignmentRepository.GetByCourseIdAsync(courseId);
            return _mapper.Map<List<AssignmentResponseDto>>(assignments);
        }
    }
}
