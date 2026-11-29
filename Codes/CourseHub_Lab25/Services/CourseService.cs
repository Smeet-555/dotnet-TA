using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using CourseHub.Lab25.Data;
using CourseHub.Lab25.DTOs.Assignments;
using CourseHub.Lab25.DTOs.Courses;
using CourseHub.Lab25.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseHub.Lab25.Services
{
    public class CourseService : ICourseService
    {
        private readonly CourseHubDbContext _context;
        private readonly IMapper _mapper;

        public CourseService(CourseHubDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<CourseResponseDto>> GetAllCoursesAsync()
        {
            var courses = await _context.Courses
                .Include(c => c.Faculty)
                .Where(c => !c.IsDeleted)
                .ToListAsync();

            return _mapper.Map<List<CourseResponseDto>>(courses);
        }

        public async Task<CourseResponseDto?> GetCourseByIdAsync(int courseId)
        {
            var course = await _context.Courses
                .Include(c => c.Faculty)
                .FirstOrDefaultAsync(c => c.CourseId == courseId && !c.IsDeleted);

            return course == null ? null : _mapper.Map<CourseResponseDto>(course);
        }

        public async Task<Course?> GetCourseEntityByIdAsync(int courseId)
        {
            return await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == courseId && !c.IsDeleted);
        }

        public async Task<CourseResponseDto?> GetCourseByCodeAsync(string code)
        {
            var course = await _context.Courses
                .Include(c => c.Faculty)
                .FirstOrDefaultAsync(c => c.CourseCode == code && !c.IsDeleted);

            return course == null ? null : _mapper.Map<CourseResponseDto>(course);
        }

        public async Task<CourseResponseDto> CreateCourseAsync(CourseCreateDto createDto)
        {
            var course = _mapper.Map<Course>(createDto);
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            var courseWithFaculty = await _context.Courses
                .Include(c => c.Faculty)
                .FirstOrDefaultAsync(c => c.CourseId == course.CourseId);

            return _mapper.Map<CourseResponseDto>(courseWithFaculty);
        }

        public async Task<CourseResponseDto?> UpdateCourseAsync(int courseId, CourseUpdateDto updateDto)
        {
            var existingCourse = await _context.Courses.FindAsync(courseId);
            if (existingCourse == null || existingCourse.IsDeleted)
            {
                return null;
            }

            _mapper.Map(updateDto, existingCourse);
            await _context.SaveChangesAsync();

            var courseWithFaculty = await _context.Courses
                .Include(c => c.Faculty)
                .FirstOrDefaultAsync(c => c.CourseId == courseId);

            return _mapper.Map<CourseResponseDto>(courseWithFaculty);
        }

        public async Task<bool> DeleteCourseAsync(int courseId)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course == null || course.IsDeleted)
            {
                return false;
            }

            course.IsDeleted = true;
            course.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<AssignmentResponseDto>?> GetCourseAssignmentsAsync(int courseId)
        {
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.CourseId == courseId && !c.IsDeleted);

            if (course == null)
            {
                return null;
            }

            var assignments = await _context.Assignments
                .Include(a => a.Course)
                .Where(a => a.CourseId == courseId && !a.IsDeleted)
                .ToListAsync();

            return _mapper.Map<List<AssignmentResponseDto>>(assignments);
        }
    }
}
