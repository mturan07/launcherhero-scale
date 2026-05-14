using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LauncherHero.Scale.Api.Contracts.Auth;

public class RegisterRequest
{
    [Required]
    [EmailAddress]
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;

    [Required]
    [JsonPropertyName("role")]
    public string Role { get; set; } = string.Empty;
}
