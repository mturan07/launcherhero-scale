using LauncherHero.Scale.Application.Auth.DTO;
using MediatR;

namespace LauncherHero.Scale.Application.Auth.Commands;

public record RegisterUserCommand(string Email, string Password, string Role, string? IpAddress) : IRequest<AuthResponse>;
