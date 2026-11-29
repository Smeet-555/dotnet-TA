using Microsoft.AspNetCore.Http;

namespace CourseHub.Lab24.DTOs.Users
{
    public class UploadProfilePictureDto
    {
        public IFormFile? File { get; set; }
    }
}
