using LauncherHero.Scale.Application.Auth.Interfaces;
using LauncherHero.Scale.Domain.Entities;
using LauncherHero.Scale.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LauncherHero.Scale.Infrastructure.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly app_db_context _context;

    public RoleRepository(app_db_context context)
    {
        _context = context;
    }

    public async Task<Role?> GetByNameAsync(string name)
    {
        return await _context.roles.FirstOrDefaultAsync(x => x.name == name);
    }
}
