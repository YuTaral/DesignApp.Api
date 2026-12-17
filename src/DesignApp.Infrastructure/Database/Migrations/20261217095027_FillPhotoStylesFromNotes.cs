using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DesignApp.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class FillPhotoStylesFromNotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Photos made before styles were kept: an Automatic photo's note ends with its style's name (" · Modern"), in
            // English or Bulgarian. A photo changed from another one takes its style, a level at a time.
            migrationBuilder.Sql(
                "UPDATE photo_takes SET style = CASE WHEN note LIKE '% · Modern' THEN 'Modern' WHEN note LIKE '% · Модерен' THEN 'Modern' WHEN note LIKE '% · Scandinavian' THEN 'Scandinavian' WHEN note LIKE '% · Скандинавски' THEN 'Scandinavian' WHEN note LIKE '% · Boho' THEN 'Boho' WHEN note LIKE '% · Бохо' THEN 'Boho' WHEN note LIKE '% · Industrial' THEN 'Industrial' WHEN note LIKE '% · Индустриален' THEN 'Industrial' WHEN note LIKE '% · Japandi' THEN 'Japandi' WHEN note LIKE '% · Джапанди' THEN 'Japandi' WHEN note LIKE '% · Mid-century' THEN 'MidCentury' WHEN note LIKE '% · Средата на века' THEN 'MidCentury' WHEN note LIKE '% · Farmhouse' THEN 'Farmhouse' WHEN note LIKE '% · Селски' THEN 'Farmhouse' WHEN note LIKE '% · Coastal' THEN 'Coastal' WHEN note LIKE '% · Крайбрежен' THEN 'Coastal' WHEN note LIKE '% · Minimalist' THEN 'Minimalist' WHEN note LIKE '% · Минималистичен' THEN 'Minimalist' WHEN note LIKE '% · Traditional' THEN 'Traditional' WHEN note LIKE '% · Традиционен' THEN 'Traditional' WHEN note LIKE '% · Art deco' THEN 'ArtDeco' WHEN note LIKE '% · Арт деко' THEN 'ArtDeco' END " +
                "WHERE style IS NULL AND note LIKE '% · %';");

            for (var level = 0; level < 5; level++)
            {
                migrationBuilder.Sql(
                    "UPDATE photo_takes AS t SET style = s.style FROM photo_takes AS s " +
                    "WHERE t.changed_from = s.id AND t.style IS NULL AND s.style IS NOT NULL;");
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
