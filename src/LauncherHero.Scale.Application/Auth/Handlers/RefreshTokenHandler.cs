using LauncherHero.Scale.Application.Auth.Commands;
using LauncherHero.Scale.Application.Auth.DTO;
using LauncherHero.Scale.Application.Auth.Interfaces;
using LauncherHero.Scale.Application.Common.Interfaces;
using LauncherHero.Scale.Domain.Entities;
using MediatR;

namespace LauncherHero.Scale.Application.Auth.Handlers;

public class RefreshTokenHandler : IRequestHandler<RefreshTokenCommand, AuthResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;

    public RefreshTokenHandler(
        IUserRepository userRepository,
        IJwtService jwtService)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
    }

    public async Task<AuthResponse> Handle(RefreshTokenCommand command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.RefreshToken))
            throw new ArgumentException("Refresh token is required.");

        var refreshToken = await _jwtService.ValidateRefreshTokenAsync(command.RefreshToken);
        if (refreshToken == null || refreshToken.expires_at <= DateTime.UtcNow)
            throw new UnauthorizedAccessException("Invalid or expired refresh token.");

        var user = await _userRepository.GetByIdAsync(refreshToken.user_id);
        if (user == null)
            throw new UnauthorizedAccessException("User not found.");

        // Revoke old refresh token
        await _userRepository.RevokeRefreshTokenAsync(command.RefreshToken);

        // Generate new tokens
        var accessToken = _jwtService.GenerateAccessToken(user.id, user.email, user.role.name);
        var newRefreshToken = _jwtService.GenerateRefreshToken();

        // Save new refresh token
        var now = DateTime.UtcNow;
        var newRefreshTokenEntity = new RefreshToken
        {
            id = Guid.NewGuid(),
            token = newRefreshToken,
            user_id = user.id,
            expires_at = now.AddDays(7),
            created_by_ip = command.IpAddress,
            created_at = now,
            updated_at = now
        };

        await _userRepository.AddRefreshTokenAsync(newRefreshTokenEntity);
        await _userRepository.SaveChangesAsync();

        var userDto = new UserDto(user.id, user.email, user.role.name);

        return new AuthResponse(accessToken, newRefreshToken, 900, userDto); // 15 minutes
    }
}