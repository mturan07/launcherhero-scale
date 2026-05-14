namespace LauncherHero.Scale.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public Guid user_id { get; set; }
    public string token { get; set; } = default!;
    public DateTime expires_at { get; set; }
    public DateTime? revoked_at { get; set; }
    public string? created_by_ip { get; set; }
    public User user { get; set; } = default!;
}
