using System.Collections.Generic;

namespace CourseHub.Lab18.Models
{
    public class Submission
    {
        public int SubmissionId { get; set; }
        public int AssignmentId { get; set; }
        public int StudentId { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public int? MarksObtained { get; set; }
        public string? Remarks { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
        public DateTime? GradedAt { get; set; }
        public int? GradedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public Assignment Assignment { get; set; } = null!;

        public User Student { get; set; } = null!;
        public User? GradedByUser { get; set; }
    }
}
