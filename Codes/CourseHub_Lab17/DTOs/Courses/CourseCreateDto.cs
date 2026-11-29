namespace CourseHub.Lab17.DTOs.Courses
{
    public class CourseCreateDto
    {
        public string CourseCode { get; set; } = string.Empty;
        public string CourseTitle { get; set; } = string.Empty;
        public int FacultyId { get; set; }
        public int Credits { get; set; } = 3;
    }
}
