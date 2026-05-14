using LauncherHero.Scale.Application.Auth.Interfaces;
using LauncherHero.Scale.Domain.Entities;
using LauncherHero.Scale.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LauncherHero.Scale.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly app_db_context _context;

    public UserRepository(app_db_context context)
    {
        _context = context;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.users
            .Include(u => u.role)
            .FirstOrDefaultAsync(x => x.email == email);
    }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        return await _context.users
            .Include(u => u.role)
            .FirstOrDefaultAsync(x => x.id == id);
    }

    public async Task AddUserAsync(User user)
    {
        await _context.users.AddAsync(user);
    }

    public async Task AddRefreshTokenAsync(RefreshToken token)
    {
        await _context.refresh_tokens.AddAsync(token);
    }

    public async Task<RefreshToken?> GetRefreshTokenByTokenAsync(string token)
    {
        return await _context.refresh_tokens
            .Include(rt => rt.user)
            .ThenInclude(u => u.role)
            .FirstOrDefaultAsync(rt => rt.token == token && rt.revoked_at == null && rt.expires_at > DateTime.UtcNow);
    }

    public async Task RevokeRefreshTokenAsync(string token)
    {
        var refreshToken = await _context.refresh_tokens
            .FirstOrDefaultAsync(rt => rt.token == token);

        if (refreshToken != null)
        {
            refreshToken.revoked_at = DateTime.UtcNow;
            refreshToken.updated_at = DateTime.UtcNow;
        }
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
