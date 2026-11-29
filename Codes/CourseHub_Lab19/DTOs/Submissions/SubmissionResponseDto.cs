namespace CourseHub.Lab19.DTOs.Submissions
{
    public class SubmissionResponseDto
    {
        public int SubmissionId { get; set; }
        public int AssignmentId { get; set; }
        public string AssignmentTitle { get; set; } = string.Empty;
        public int StudentId { get; set; }
        public string StudentFullName { get; set; } = string.Empty;
        public string CourseTitle { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public int? MarksObtained { get; set; }
        public string? Remarks { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
        public DateTime? GradedAt { get; set; }
        public int? GradedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
