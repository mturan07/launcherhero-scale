using LauncherHero.Scale.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LauncherHero.Scale.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(app_db_context context)
    {
        if (await context.roles.AnyAsync())
            return;

        var now = DateTime.UtcNow;
        var roles = new[]
        {
            new Role { id = Guid.Parse("a1b2c3d4-0001-0000-0000-000000000001"), name = "user", created_at = now, updated_at = now },
            new Role { id = Guid.Parse("a1b2c3d4-0002-0000-0000-000000000002"), name = "admin", created_at = now, updated_at = now }
        };

        context.roles.AddRange(roles);
        await context.SaveChangesAsync();
    }
}
