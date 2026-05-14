namespace LauncherHero.Scale.Domain.Entities;

public abstract class BaseEntity
{
    public Guid id { get; set; }
    public DateTime created_at { get; set; }
    public DateTime updated_at { get; set; }
}
