using AutoMapper;
using CourseHub.Lab26.DTOs.Users;
using CourseHub.Lab26.Models;
using CourseHub.Lab26.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace CourseHub.Lab26.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserService(
            IUserRepository userRepository,
            IMapper mapper,
            IPasswordHasher<User> passwordHasher)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
        }

        public async Task<(List<UserResponseDto> Items, int TotalRecords, int TotalPages)> GetUsersPagedAsync(
            int pageNumber,
            int pageSize,
            string? sortBy,
            string? sortOrder)
        {
            var (users, totalRecords) = await _userRepository.GetPagedAsync(pageNumber, pageSize, sortBy, sortOrder);
            var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            var dtos = _mapper.Map<List<UserResponseDto>>(users);
            return (dtos, totalRecords, totalPages);
        }

        public async Task<UserResponseDto?> GetUserByIdAsync(int userId)
        {
            var user = await _userRepository.GetByIdWithRoleAsync(userId);
            return user == null ? null : _mapper.Map<UserResponseDto>(user);
        }

        public async Task<UserResponseDto> CreateUserAsync(UserCreateDto createDto)
        {
            var user = _mapper.Map<User>(createDto);
            user.PasswordHash = _passwordHasher.HashPassword(user, createDto.Password);

            await _userRepository.AddAsync(user);

            var userWithRole = await _userRepository.GetByIdWithRoleIncludeDeletedAsync(user.UserId);
            return _mapper.Map<UserResponseDto>(userWithRole);
        }

        public async Task<UserResponseDto?> UpdateUserAsync(int userId, UserUpdateDto updateDto)
        {
            var existingUser = await _userRepository.GetByIdAsync(userId);
            if (existingUser == null || existingUser.IsDeleted) return null;

            _mapper.Map(updateDto, existingUser);

            if (!string.IsNullOrEmpty(updateDto.Password))
            {
                existingUser.PasswordHash = _passwordHasher.HashPassword(existingUser, updateDto.Password);
            }

            await _userRepository.SaveChangesAsync();

            var userWithRole = await _userRepository.GetByIdWithRoleIncludeDeletedAsync(userId);
            return _mapper.Map<UserResponseDto>(userWithRole);
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null || user.IsDeleted) return false;

            user.IsDeleted = true;
            user.UpdatedAt = DateTime.UtcNow;
            await _userRepository.SaveChangesAsync();
            return true;
        }

        public async Task<string?> UploadProfilePictureAsync(int userId, IFormFile file, string webRootPath)
        {
            var user = await _userRepository.GetByIdWithRoleAsync(userId);
            if (user == null) return null;

            const string uploadsFolder = "uploads";
            const string profileImagesFolder = "profile-images";
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            var uploadPath = Path.Combine(webRootPath, uploadsFolder, profileImagesFolder);
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var uniqueFileName = Guid.NewGuid().ToString("N") + extension;
            var filePath = Path.Combine(uploadPath, uniqueFileName);
            var oldProfilePicturePath = user.ProfilePicturePath;

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var relativePath = $"/{uploadsFolder}/{profileImagesFolder}/{uniqueFileName}";
            user.ProfilePicturePath = relativePath;
            user.UpdatedAt = DateTime.UtcNow;

            await _userRepository.SaveChangesAsync();

            if (!string.IsNullOrEmpty(oldProfilePicturePath))
            {
                var oldFilePath = Path.Combine(webRootPath, oldProfilePicturePath.TrimStart('/'));
                if (File.Exists(oldFilePath))
                    File.Delete(oldFilePath);
            }

            return relativePath;
        }
    }
}
