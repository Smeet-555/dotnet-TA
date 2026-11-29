using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using CourseHub.Lab25.Data;
using CourseHub.Lab25.DTOs.Users;
using CourseHub.Lab25.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CourseHub.Lab25.Services
{
    public class UserService : IUserService
    {
        private readonly CourseHubDbContext _context;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserService(
            CourseHubDbContext context,
            IMapper mapper,
            IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
        }

        public async Task<(List<UserResponseDto> Items, int TotalRecords, int TotalPages)> GetUsersPagedAsync(
            int pageNumber,
            int pageSize,
            string? sortBy,
            string? sortOrder)
        {
            var query = _context.Users
                .Include(u => u.Role)
                .Where(u => !u.IsDeleted)
                .AsQueryable();

            var totalRecords = await query.CountAsync();

            query = sortBy?.ToLower() switch
            {
                "userid" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(u => u.UserId)
                    : query.OrderBy(u => u.UserId),
                "fullname" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(u => u.FullName).ThenBy(u => u.UserId)
                    : query.OrderBy(u => u.FullName).ThenBy(u => u.UserId),
                "email" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(u => u.Email).ThenBy(u => u.UserId)
                    : query.OrderBy(u => u.Email).ThenBy(u => u.UserId),
                "createdat" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(u => u.CreatedAt).ThenBy(u => u.UserId)
                    : query.OrderBy(u => u.CreatedAt).ThenBy(u => u.UserId),
                _ => query.OrderBy(u => u.UserId)
            };

            var skipRecords = (pageNumber - 1) * pageSize;
            var data = await query
                .Skip(skipRecords)
                .Take(pageSize)
                .ToListAsync();

            var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            var dtos = _mapper.Map<List<UserResponseDto>>(data);

            return (dtos, totalRecords, totalPages);
        }

        public async Task<UserResponseDto?> GetUserByIdAsync(int userId)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == userId && !u.IsDeleted);

            return user == null ? null : _mapper.Map<UserResponseDto>(user);
        }

        public async Task<UserResponseDto> CreateUserAsync(UserCreateDto createDto)
        {
            var user = _mapper.Map<User>(createDto);
            user.PasswordHash = _passwordHasher.HashPassword(user, createDto.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var userWithRole = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == user.UserId);

            return _mapper.Map<UserResponseDto>(userWithRole);
        }

        public async Task<UserResponseDto?> UpdateUserAsync(int userId, UserUpdateDto updateDto)
        {
            var existingUser = await _context.Users.FindAsync(userId);
            if (existingUser == null || existingUser.IsDeleted)
            {
                return null;
            }

            _mapper.Map(updateDto, existingUser);

            if (!string.IsNullOrEmpty(updateDto.Password))
            {
                existingUser.PasswordHash = _passwordHasher.HashPassword(existingUser, updateDto.Password);
            }

            await _context.SaveChangesAsync();

            var userWithRole = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            return _mapper.Map<UserResponseDto>(userWithRole);
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null || user.IsDeleted)
            {
                return false;
            }

            user.IsDeleted = true;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<string?> UploadProfilePictureAsync(int userId, IFormFile file, string webRootPath)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UserId == userId && !u.IsDeleted);

            if (user == null)
            {
                return null;
            }

            const string uploadsFolder = "uploads";
            const string profileImagesFolder = "profile-images";
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            var uploadPath = Path.Combine(webRootPath, uploadsFolder, profileImagesFolder);
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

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

            await _context.SaveChangesAsync();

            if (!string.IsNullOrEmpty(oldProfilePicturePath))
            {
                var oldFilePath = Path.Combine(webRootPath, oldProfilePicturePath.TrimStart('/'));
                if (File.Exists(oldFilePath))
                {
                    File.Delete(oldFilePath);
                }
            }

            return relativePath;
        }
    }
}
