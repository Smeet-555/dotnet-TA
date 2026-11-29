using Microsoft.AspNetCore.Http;

namespace CourseHub.Lab25.DTOs.Users
{
    public class UploadProfilePictureDto
    {
        public IFormFile? File { get; set; }
    }
}
