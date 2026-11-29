using Microsoft.AspNetCore.Http;

namespace CourseHub.Lab19.DTOs.Users
{
    public class UploadProfilePictureDto
    {
        public IFormFile? File { get; set; }
    }
}
