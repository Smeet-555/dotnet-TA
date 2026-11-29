using CourseHub.Lab26.Models;

namespace CourseHub.Lab26.Repositories
{
    public interface IUserRepository
    {
        Task<(List<User> Items, int TotalRecords)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? sortBy,
            string? sortOrder);

        Task<User?> GetByIdAsync(int userId);
        Task<User?> GetByIdWithRoleAsync(int userId);
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByEmailWithRoleAsync(string email);
        Task<User> AddAsync(User user);
        Task<User?> GetByIdWithRoleIncludeDeletedAsync(int userId);
        Task SaveChangesAsync();
    }
}
