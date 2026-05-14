namespace LauncherHero.Scale.Application.Auth.DTO;

public record AuthResponse(string AccessToken, string RefreshToken, int ExpiresIn, UserDto User);
