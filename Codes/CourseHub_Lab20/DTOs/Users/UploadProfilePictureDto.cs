using Microsoft.AspNetCore.Http;

namespace CourseHub.Lab20.DTOs.Users
{
    public class UploadProfilePictureDto
    {
        public IFormFile? File { get; set; }
    }
}
