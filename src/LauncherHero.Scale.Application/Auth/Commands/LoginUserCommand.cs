using LauncherHero.Scale.Application.Auth.DTO;
using MediatR;

namespace LauncherHero.Scale.Application.Auth.Commands;

public record LoginUserCommand(string Email, string Password, string? IpAddress) : IRequest<AuthResponse>;