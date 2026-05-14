using LauncherHero.Scale.Domain.Entities;

namespace LauncherHero.Scale.Application.Auth.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByIdAsync(Guid id);
    Task AddUserAsync(User user);
    Task AddRefreshTokenAsync(RefreshToken token);
    Task<RefreshToken?> GetRefreshTokenByTokenAsync(string token);
    Task RevokeRefreshTokenAsync(string token);
    Task SaveChangesAsync();
}
