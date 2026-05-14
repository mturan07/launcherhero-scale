using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LauncherHero.Scale.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRefreshTokenIpAndRevokedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_revoked",
                table: "refresh_token");

            migrationBuilder.AddColumn<string>(
                name: "created_by_ip",
                table: "refresh_token",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "revoked_at",
                table: "refresh_token",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "created_by_ip",
                table: "refresh_token");

            migrationBuilder.DropColumn(
                name: "revoked_at",
                table: "refresh_token");

            migrationBuilder.AddColumn<bool>(
                name: "is_revoked",
                table: "refresh_token",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }
    }
}
