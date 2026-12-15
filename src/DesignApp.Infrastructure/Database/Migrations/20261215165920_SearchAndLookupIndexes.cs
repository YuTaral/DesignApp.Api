using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DesignApp.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class SearchAndLookupIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_designs_owner_id_updated_at",
                table: "designs");

            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:pg_trgm", ",,");

            migrationBuilder.CreateIndex(
                name: "ix_rooms_created_at",
                table: "rooms",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "ix_rooms_plan_id",
                table: "rooms",
                column: "plan_id");

            migrationBuilder.CreateIndex(
                name: "ix_room_plans_from_room_id",
                table: "room_plans",
                column: "from_room_id");

            migrationBuilder.CreateIndex(
                name: "ix_room_plans_updated_at",
                table: "room_plans",
                column: "updated_at");

            migrationBuilder.CreateIndex(
                name: "ix_designs_description",
                table: "designs",
                column: "description")
                .Annotation("Npgsql:IndexMethod", "gin")
                .Annotation("Npgsql:IndexOperators", new[] { "gin_trgm_ops" });

            migrationBuilder.CreateIndex(
                name: "ix_designs_name",
                table: "designs",
                column: "name")
                .Annotation("Npgsql:IndexMethod", "gin")
                .Annotation("Npgsql:IndexOperators", new[] { "gin_trgm_ops" });

            migrationBuilder.CreateIndex(
                name: "ix_designs_owner_id_created_at",
                table: "designs",
                columns: new[] { "owner_id", "created_at" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_rooms_created_at",
                table: "rooms");

            migrationBuilder.DropIndex(
                name: "ix_rooms_plan_id",
                table: "rooms");

            migrationBuilder.DropIndex(
                name: "ix_room_plans_from_room_id",
                table: "room_plans");

            migrationBuilder.DropIndex(
                name: "ix_room_plans_updated_at",
                table: "room_plans");

            migrationBuilder.DropIndex(
                name: "ix_designs_description",
                table: "designs");

            migrationBuilder.DropIndex(
                name: "ix_designs_name",
                table: "designs");

            migrationBuilder.DropIndex(
                name: "ix_designs_owner_id_created_at",
                table: "designs");

            migrationBuilder.AlterDatabase()
                .OldAnnotation("Npgsql:PostgresExtension:pg_trgm", ",,");

            migrationBuilder.CreateIndex(
                name: "ix_designs_owner_id_updated_at",
                table: "designs",
                columns: new[] { "owner_id", "updated_at" });
        }
    }
}
