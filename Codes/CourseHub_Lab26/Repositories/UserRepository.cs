using CourseHub.Lab26.Data;
using CourseHub.Lab26.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseHub.Lab26.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly CourseHubDbContext _context;

        public UserRepository(CourseHubDbContext context)
        {
            _context = context;
        }

        public async Task<(List<User> Items, int TotalRecords)> GetPagedAsync(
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
            var data = await query.Skip(skipRecords).Take(pageSize).ToListAsync();

            return (data, totalRecords);
        }

        public async Task<User?> GetByIdAsync(int userId)
        {
            return await _context.Users.FindAsync(userId);
        }

        public async Task<User?> GetByIdWithRoleAsync(int userId)
        {
            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == userId && !u.IsDeleted);
        }

        public async Task<User?> GetByIdWithRoleIncludeDeletedAsync(int userId)
        {
            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == userId);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetByEmailWithRoleAsync(string email)
        {
            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User> AddAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
