using Microsoft.AspNetCore.Http;

namespace CourseHub.Lab21.DTOs.Users
{
    public class UploadProfilePictureDto
    {
        public IFormFile? File { get; set; }
    }
}
