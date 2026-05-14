using LauncherHero.Scale.Domain.Entities;

namespace LauncherHero.Scale.Application.Auth.Interfaces;

public interface IRoleRepository
{
    Task<Role?> GetByNameAsync(string name);
}
