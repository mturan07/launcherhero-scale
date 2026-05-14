using LauncherHero.Scale.Application.Auth.DTO;
using MediatR;

namespace LauncherHero.Scale.Application.Auth.Commands;

public record RefreshTokenCommand(string RefreshToken, string? IpAddress) : IRequest<AuthResponse>;