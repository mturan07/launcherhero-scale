using LauncherHero.Scale.Application.Auth.Interfaces;
using LauncherHero.Scale.Application.Common.Interfaces;
using LauncherHero.Scale.Infrastructure.Persistence;
using LauncherHero.Scale.Infrastructure.Repositories;
using LauncherHero.Scale.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LauncherHero.Scale.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<app_db_context>(options =>
            options
                .UseNpgsql(configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly("LauncherHero.Scale.Infrastructure"))
                .UseSnakeCaseNamingConvention());

        services.AddHealthChecks()
            .AddDbContextCheck<app_db_context>();

        services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();

        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.AddScoped<IJwtService, JwtService>();

        return services;
    }
}
