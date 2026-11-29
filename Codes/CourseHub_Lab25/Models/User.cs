using System.Collections.Generic;

namespace CourseHub.Lab25.Models
{
    public class User
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string? ProfilePicturePath { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public Role Role { get; set; } = null!;

        public ICollection<Course> FacultyCourses { get; set; } = new List<Course>();
        public ICollection<Course> CreatedCourses { get; set; } = new List<Course>();
        public ICollection<Course> UpdatedCourses { get; set; } = new List<Course>();

        public ICollection<Assignment> CreatedAssignments { get; set; } = new List<Assignment>();
        public ICollection<Assignment> UpdatedAssignments { get; set; } = new List<Assignment>();

        public ICollection<Submission> StudentSubmissions { get; set; } = new List<Submission>();
        public ICollection<Submission> GradedSubmissions { get; set; } = new List<Submission>();

        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}
