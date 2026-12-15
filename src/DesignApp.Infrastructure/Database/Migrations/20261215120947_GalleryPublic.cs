using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DesignApp.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class GalleryPublic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "is_public",
                table: "rooms",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "published_at",
                table: "rooms",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_public",
                table: "designs",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "published_at",
                table: "designs",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_rooms_is_public_published_at",
                table: "rooms",
                columns: new[] { "is_public", "published_at" });

            migrationBuilder.CreateIndex(
                name: "ix_designs_is_public_published_at",
                table: "designs",
                columns: new[] { "is_public", "published_at" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_rooms_is_public_published_at",
                table: "rooms");

            migrationBuilder.DropIndex(
                name: "ix_designs_is_public_published_at",
                table: "designs");

            migrationBuilder.DropColumn(
                name: "is_public",
                table: "rooms");

            migrationBuilder.DropColumn(
                name: "published_at",
                table: "rooms");

            migrationBuilder.DropColumn(
                name: "is_public",
                table: "designs");

            migrationBuilder.DropColumn(
                name: "published_at",
                table: "designs");
        }
    }
}
