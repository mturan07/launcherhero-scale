using LauncherHero.Scale.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LauncherHero.Scale.Infrastructure.Persistence.Configurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("user");

        builder.HasKey(u => u.id);
        builder.Property(u => u.id)
            .HasColumnType("uuid")
            .ValueGeneratedNever();

        builder.Property(u => u.email)
            .HasMaxLength(254)
            .IsRequired();

        builder.HasIndex(u => u.email)
            .IsUnique()
            .HasDatabaseName("ix_user_email");

        builder.Property(u => u.password_hash)
            .IsRequired();

        builder.Property(u => u.role_id)
            .HasColumnType("uuid")
            .IsRequired();

        builder.Property(u => u.created_at)
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.Property(u => u.updated_at)
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.HasOne(u => u.role)
            .WithMany()
            .HasForeignKey(u => u.role_id)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
