using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using LauncherHero.Scale.Application.Auth.Interfaces;
using LauncherHero.Scale.Application.Common.Interfaces;
using LauncherHero.Scale.Domain.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace LauncherHero.Scale.Infrastructure.Security;

public class JwtService : IJwtService
{
    private readonly JwtSettings _settings;
    private readonly IUserRepository _userRepository;

    public JwtService(IOptions<JwtSettings> options, IUserRepository userRepository)
    {
        _settings = options.Value;
        _userRepository = userRepository;
    }

    public string GenerateAccessToken(Guid userId, string email, string role)
    {
        var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_settings.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, email),
            new Claim(ClaimTypes.Role, role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        var bytes = new byte[64];
        RandomNumberGenerator.Fill(bytes);
        return Convert.ToBase64String(bytes);
    }

    public async Task<RefreshToken?> ValidateRefreshTokenAsync(string token)
    {
        return await _userRepository.GetRefreshTokenByTokenAsync(token);
    }
}
