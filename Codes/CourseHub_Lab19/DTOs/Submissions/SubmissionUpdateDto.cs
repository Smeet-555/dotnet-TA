namespace CourseHub.Lab19.DTOs.Submissions
{
    public class SubmissionUpdateDto
    {
        public string FilePath { get; set; } = string.Empty;
        public int? MarksObtained { get; set; }
        public string? Remarks { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
        public DateTime? GradedAt { get; set; }
        public int? GradedBy { get; set; }
    }
}
