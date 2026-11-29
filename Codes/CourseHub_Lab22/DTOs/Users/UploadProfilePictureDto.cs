using Microsoft.AspNetCore.Http;

namespace CourseHub.Lab22.DTOs.Users
{
    public class UploadProfilePictureDto
    {
        public IFormFile? File { get; set; }
    }
}
