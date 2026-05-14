using LauncherHero.Scale.Application.Auth.Commands;
using LauncherHero.Scale.Application.Auth.DTO;
using LauncherHero.Scale.Application.Auth.Interfaces;
using LauncherHero.Scale.Application.Common.Interfaces;
using LauncherHero.Scale.Domain.Entities;
using MediatR;

namespace LauncherHero.Scale.Application.Auth.Handlers;

public class LoginUserHandler : IRequestHandler<LoginUserCommand, AuthResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;

    public LoginUserHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtService jwtService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
    }

    public async Task<AuthResponse> Handle(LoginUserCommand command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.Email))
            throw new ArgumentException("Email is required.");

        if (string.IsNullOrWhiteSpace(command.Password))
            throw new ArgumentException("Password is required.");

        var user = await _userRepository.GetByEmailAsync(command.Email);
        if (user == null)
            throw new UnauthorizedAccessException("Invalid credentials.");

        var isValidPassword = _passwordHasher.Verify(command.Password, user.password_hash);
        if (!isValidPassword)
            throw new UnauthorizedAccessException("Invalid credentials.");

        // Generate tokens
        var accessToken = _jwtService.GenerateAccessToken(user.id, user.email, user.role.name);
        var refreshToken = _jwtService.GenerateRefreshToken();

        // Save refresh token
        var now = DateTime.UtcNow;
        var refreshTokenEntity = new RefreshToken
        {
            id = Guid.NewGuid(),
            token = refreshToken,
            user_id = user.id,
            expires_at = now.AddDays(7),
            created_by_ip = command.IpAddress,
            created_at = now,
            updated_at = now
        };

        await _userRepository.AddRefreshTokenAsync(refreshTokenEntity);
        await _userRepository.SaveChangesAsync();

        var userDto = new UserDto(user.id, user.email, user.role.name);

        return new AuthResponse(accessToken, refreshToken, 900, userDto); // 15 minutes
    }
}