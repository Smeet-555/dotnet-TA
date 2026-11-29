namespace CourseHub.Lab17.DTOs.Users
{
    public class UserUpdateDto
    {
        public int RoleId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Password { get; set; } = null;
        public string? ProfilePicturePath { get; set; }
        public bool IsActive { get; set; }
    }
}
