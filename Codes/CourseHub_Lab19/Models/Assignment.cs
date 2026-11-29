using System.Collections.Generic;

namespace CourseHub.Lab19.Models
{
    public class Assignment
    {
        public int AssignmentId { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        public int MaxMarks { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }

        public Course Course { get; set; } = null!;

        public User CreatedByUser { get; set; } = null!;
        public User? UpdatedByUser { get; set; }

        public ICollection<Submission> Submissions { get; set; } = new List<Submission>();
    }
}
