using System.Collections.Generic;
using System.Threading.Tasks;
using CourseHub.Lab25.DTOs.Users;
using Microsoft.AspNetCore.Http;

namespace CourseHub.Lab25.Services
{
    public interface IUserService
    {
        Task<(List<UserResponseDto> Items, int TotalRecords, int TotalPages)> GetUsersPagedAsync(
            int pageNumber,
            int pageSize,
            string? sortBy,
            string? sortOrder);

        Task<UserResponseDto?> GetUserByIdAsync(int userId);
        Task<UserResponseDto> CreateUserAsync(UserCreateDto createDto);
        Task<UserResponseDto?> UpdateUserAsync(int userId, UserUpdateDto updateDto);
        Task<bool> DeleteUserAsync(int userId);
        Task<string?> UploadProfilePictureAsync(int userId, IFormFile file, string webRootPath);
    }
}
