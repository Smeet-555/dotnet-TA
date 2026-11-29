using Microsoft.AspNetCore.Http;

namespace CourseHub.Lab23.DTOs.Users
{
    public class UploadProfilePictureDto
    {
        public IFormFile? File { get; set; }
    }
}
