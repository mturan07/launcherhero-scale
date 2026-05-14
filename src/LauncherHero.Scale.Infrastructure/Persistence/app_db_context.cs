using LauncherHero.Scale.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LauncherHero.Scale.Infrastructure.Persistence;

public class app_db_context : DbContext
{
    public app_db_context(DbContextOptions<app_db_context> options) : base(options) { }

    public DbSet<User> users => Set<User>();
    public DbSet<Role> roles => Set<Role>();
    public DbSet<RefreshToken> refresh_tokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(app_db_context).Assembly);
    }
}
