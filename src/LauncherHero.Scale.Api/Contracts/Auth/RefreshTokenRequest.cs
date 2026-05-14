using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LauncherHero.Scale.Api.Contracts.Auth;

public class RefreshTokenRequest
{
    [Required]
    [JsonPropertyName("refreshToken")]
    public string RefreshToken { get; set; } = string.Empty;
}