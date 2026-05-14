using LauncherHero.Scale.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LauncherHero.Scale.Infrastructure.Persistence.Configurations;

internal sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("refresh_token");

        builder.HasKey(rt => rt.id);
        builder.Property(rt => rt.id)
            .HasColumnType("uuid")
            .ValueGeneratedNever();

        builder.Property(rt => rt.token)
            .HasMaxLength(512)
            .IsRequired();

        builder.HasIndex(rt => rt.token)
            .IsUnique()
            .HasDatabaseName("ix_refresh_token_token");

        builder.Property(rt => rt.user_id)
            .HasColumnType("uuid")
            .IsRequired();

        builder.Property(rt => rt.expires_at)
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.Property(rt => rt.revoked_at)
            .HasColumnType("timestamptz");

        builder.Property(rt => rt.created_by_ip)
            .HasMaxLength(45);

        builder.Property(rt => rt.created_at)
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.Property(rt => rt.updated_at)
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.HasOne(rt => rt.user)
            .WithMany()
            .HasForeignKey(rt => rt.user_id)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
