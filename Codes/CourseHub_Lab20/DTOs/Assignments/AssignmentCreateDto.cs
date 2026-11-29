namespace CourseHub.Lab20.DTOs.Assignments
{
    public class AssignmentCreateDto
    {
        public int CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        public int MaxMarks { get; set; } = 100;
        public int CreatedBy { get; set; }
    }
}
