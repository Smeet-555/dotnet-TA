using Microsoft.AspNetCore.Http;

namespace CourseHub.Lab18.DTOs.Users
{
    public class UploadProfilePictureDto
    {
        public IFormFile? File { get; set; }
    }
}
