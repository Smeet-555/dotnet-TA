using CourseHub.Lab26.Models;

namespace CourseHub.Lab26.Repositories
{
    public interface IRefreshTokenRepository
    {
        Task AddAsync(RefreshToken token);
        Task<RefreshToken?> GetByHashAsync(string tokenHash);
        Task<RefreshToken?> GetByHashWithUserAsync(string tokenHash);
        Task SaveChangesAsync();
    }
}
