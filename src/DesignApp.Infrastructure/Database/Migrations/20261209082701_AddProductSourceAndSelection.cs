using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DesignApp.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddProductSourceAndSelection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "selection_height",
                table: "uploaded_products",
                type: "double precision",
                nullable: false,
                defaultValue: 1.0);

            migrationBuilder.AddColumn<double>(
                name: "selection_width",
                table: "uploaded_products",
                type: "double precision",
                nullable: false,
                defaultValue: 1.0);

            migrationBuilder.AddColumn<double>(
                name: "selection_x",
                table: "uploaded_products",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "selection_y",
                table: "uploaded_products",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "source_key",
                table: "uploaded_products",
                type: "character varying(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "updated_at",
                table: "uploaded_products",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            // Products shared before this column existed were last changed when they were made.
            migrationBuilder.Sql("UPDATE uploaded_products SET updated_at = created_at");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "selection_height",
                table: "uploaded_products");

            migrationBuilder.DropColumn(
                name: "selection_width",
                table: "uploaded_products");

            migrationBuilder.DropColumn(
                name: "selection_x",
                table: "uploaded_products");

            migrationBuilder.DropColumn(
                name: "selection_y",
                table: "uploaded_products");

            migrationBuilder.DropColumn(
                name: "source_key",
                table: "uploaded_products");

            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "uploaded_products");
        }
    }
}
