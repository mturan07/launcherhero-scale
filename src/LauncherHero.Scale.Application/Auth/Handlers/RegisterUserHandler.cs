using LauncherHero.Scale.Application.Auth.Commands;
using LauncherHero.Scale.Application.Auth.DTO;
using LauncherHero.Scale.Application.Auth.Interfaces;
using LauncherHero.Scale.Application.Common.Interfaces;
using LauncherHero.Scale.Domain.Entities;
using MediatR;

namespace LauncherHero.Scale.Application.Auth.Handlers;

public class RegisterUserHandler : IRequestHandler<RegisterUserCommand, AuthResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;

    public RegisterUserHandler(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IPasswordHasher passwordHasher,
        IJwtService jwtService)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
    }

    public async Task<AuthResponse> Handle(RegisterUserCommand command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.Email))
            throw new ArgumentException("Email is required.");

        if (string.IsNullOrWhiteSpace(command.Password) || command.Password.Length < 8)
            throw new ArgumentException("Password must be at least 8 characters.");

        if (string.IsNullOrWhiteSpace(command.Role))
            throw new ArgumentException("Role is required.");

        if (!command.Email.Contains('@'))
            throw new ArgumentException("Email format is invalid.");

        var existing = await _userRepository.GetByEmailAsync(command.Email);
        if (existing != null)
            throw new InvalidOperationException("User with this email already exists.");

        var role = await _roleRepository.GetByNameAsync(command.Role);
        if (role == null)
            throw new InvalidOperationException("Role not found.");

        var passwordHash = _passwordHasher.Hash(command.Password);

        var now = DateTime.UtcNow;
        var user = new User
        {
            id = Guid.NewGuid(),
            email = command.Email,
            password_hash = passwordHash,
            role_id = role.id,
            created_at = now,
            updated_at = now
        };

        await _userRepository.AddUserAsync(user);

        // Generate tokens
        var accessToken = _jwtService.GenerateAccessToken(user.id, user.email, role.name);
        var refreshToken = _jwtService.GenerateRefreshToken();

        // Save refresh token
        var refreshTokenEntity = new RefreshToken
        {
            id = Guid.NewGuid(),
            token = refreshToken,
            user_id = user.id,
            expires_at = DateTime.UtcNow.AddDays(7),
            created_by_ip = command.IpAddress,
            created_at = now,
            updated_at = now
        };

        await _userRepository.AddRefreshTokenAsync(refreshTokenEntity);
        await _userRepository.SaveChangesAsync();

        var userDto = new UserDto(user.id, user.email, role.name);

        return new AuthResponse(accessToken, refreshToken, 900, userDto); // 15 minutes
    }
}
