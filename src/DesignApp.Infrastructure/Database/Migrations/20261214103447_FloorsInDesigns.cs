using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DesignApp.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class FloorsInDesigns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "design_id",
                table: "floors",
                type: "uuid",
                nullable: true);

            // Floors made before they belonged to a design: each takes the design most of its rooms are in; an account's
            // floor with none gets an empty design of its name, and a guest's (guests have no floors now) is dropped.
            // Rooms of other designs come off, and the rest become the floor's design's.
            migrationBuilder.Sql("""
                UPDATE floors f SET design_id = (
                    SELECT p.design_id FROM floor_rooms r
                    JOIN room_plans p ON p.id = r.plan_id
                    JOIN designs d ON d.id = p.design_id AND d.owner_id = f.owner_id
                    WHERE r.floor_id = f.id
                    GROUP BY p.design_id ORDER BY count(*) DESC, p.design_id LIMIT 1);

                DELETE FROM floors WHERE design_id IS NULL AND owner_id LIKE 'guest:%';

                UPDATE floors SET design_id = gen_random_uuid() WHERE design_id IS NULL;

                INSERT INTO designs (id, owner_id, name, description, created_at, updated_at)
                SELECT f.design_id, f.owner_id, f.name, '', f.created_at, f.updated_at FROM floors f
                WHERE NOT EXISTS (SELECT 1 FROM designs d WHERE d.id = f.design_id);

                DELETE FROM floor_rooms r USING floors f, room_plans p, designs d
                WHERE f.id = r.floor_id AND p.id = r.plan_id AND d.id = p.design_id AND p.design_id <> f.design_id;

                UPDATE room_plans p SET design_id = f.design_id FROM floor_rooms r JOIN floors f ON f.id = r.floor_id
                WHERE r.plan_id = p.id AND p.design_id IS DISTINCT FROM f.design_id;
                """);

            migrationBuilder.AlterColumn<Guid>(
                name: "design_id",
                table: "floors",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_floors_design_id",
                table: "floors",
                column: "design_id");

            migrationBuilder.AddForeignKey(
                name: "fk_floors_designs_design_id",
                table: "floors",
                column: "design_id",
                principalTable: "designs",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_floors_designs_design_id",
                table: "floors");

            migrationBuilder.DropIndex(
                name: "ix_floors_design_id",
                table: "floors");

            migrationBuilder.DropColumn(
                name: "design_id",
                table: "floors");
        }
    }
}
