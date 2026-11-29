namespace CourseHub.Lab20.DTOs.Courses
{
    public class CourseResponseDto
    {
        public int CourseId { get; set; }
        public string CourseCode { get; set; } = string.Empty;
        public string CourseTitle { get; set; } = string.Empty;
        public int FacultyId { get; set; }
        public string FacultyFullName { get; set; } = string.Empty;
        public int Credits { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
