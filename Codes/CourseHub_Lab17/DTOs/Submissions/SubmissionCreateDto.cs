namespace CourseHub.Lab17.DTOs.Submissions
{
    public class SubmissionCreateDto
    {
        public int AssignmentId { get; set; }
        public int StudentId { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
    }
}
