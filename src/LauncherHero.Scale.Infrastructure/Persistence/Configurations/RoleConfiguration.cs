using LauncherHero.Scale.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LauncherHero.Scale.Infrastructure.Persistence.Configurations;

internal sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("role");

        builder.HasKey(r => r.id);
        builder.Property(r => r.id)
            .HasColumnType("uuid")
            .ValueGeneratedNever();

        builder.Property(r => r.name)
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(r => r.name)
            .IsUnique()
            .HasDatabaseName("ix_role_name");

        builder.Property(r => r.created_at)
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.Property(r => r.updated_at)
            .HasColumnType("timestamptz")
            .IsRequired();
    }
}
