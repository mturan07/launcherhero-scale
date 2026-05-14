namespace LauncherHero.Scale.Domain.Entities;

public class User : BaseEntity
{
    public string email { get; set; } = default!;
    public string password_hash { get; set; } = default!;
    public Guid role_id { get; set; }
    public Role role { get; set; } = default!;
}
