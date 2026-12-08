using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DesignApp.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class RemoveOpenPlanAndStudio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // The two room types are gone: their saved plans, with everything in them, become living rooms.
            migrationBuilder.Sql("update room_plans set room_type = 'LivingRoom' where room_type in ('OpenPlan', 'Studio')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
