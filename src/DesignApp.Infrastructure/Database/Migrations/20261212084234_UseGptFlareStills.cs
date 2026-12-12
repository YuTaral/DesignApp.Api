using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DesignApp.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class UseGptFlareStills : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE ai_settings
                SET image_endpoint = 'https://queue.fal.run/openai/gpt-image-2.5/flare/edit'
                WHERE id = 1 AND image_endpoint = 'https://queue.fal.run/blackforestlabs/flux-3/klein/edit-image';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE ai_settings
                SET image_endpoint = 'https://queue.fal.run/blackforestlabs/flux-3/klein/edit-image'
                WHERE id = 1 AND image_endpoint = 'https://queue.fal.run/openai/gpt-image-2.5/flare/edit';
                """);
        }
    }
}
