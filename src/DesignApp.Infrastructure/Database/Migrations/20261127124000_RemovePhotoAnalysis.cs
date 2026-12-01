using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DesignApp.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class RemovePhotoAnalysis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_rooms_status",
                table: "rooms");

            migrationBuilder.DropColumn(
                name: "analysis_attempts",
                table: "rooms");

            migrationBuilder.DropColumn(
                name: "failure_reason",
                table: "rooms");

            migrationBuilder.DropColumn(
                name: "label_map_key",
                table: "rooms");

            migrationBuilder.DropColumn(
                name: "label_map_revision",
                table: "rooms");

            migrationBuilder.DropColumn(
                name: "latest_label_map_revision",
                table: "rooms");

            migrationBuilder.DropColumn(
                name: "objects",
                table: "rooms");

            migrationBuilder.DropColumn(
                name: "photo_versions",
                table: "rooms");

            migrationBuilder.DropColumn(
                name: "scope",
                table: "rooms");

            migrationBuilder.DropColumn(
                name: "status",
                table: "rooms");

            migrationBuilder.DropColumn(
                name: "edits",
                table: "design_rooms");

            migrationBuilder.DropColumn(
                name: "sizes",
                table: "design_rooms");

            migrationBuilder.DropColumn(
                name: "instructions",
                table: "ai_settings");

            migrationBuilder.DropColumn(
                name: "inventory_effort",
                table: "ai_settings");

            migrationBuilder.DropColumn(
                name: "inventory_model",
                table: "ai_settings");

            migrationBuilder.DropColumn(
                name: "max_listed_objects",
                table: "ai_settings");

            migrationBuilder.DropColumn(
                name: "max_masks",
                table: "ai_settings");

            migrationBuilder.DropColumn(
                name: "max_points",
                table: "ai_settings");

            migrationBuilder.DropColumn(
                name: "max_tokens",
                table: "ai_settings");

            migrationBuilder.DropColumn(
                name: "min_fill",
                table: "ai_settings");

            migrationBuilder.DropColumn(
                name: "min_fit",
                table: "ai_settings");

            migrationBuilder.DropColumn(
                name: "min_share_inside_box",
                table: "ai_settings");

            migrationBuilder.DropColumn(
                name: "removal_endpoint",
                table: "ai_settings");

            migrationBuilder.DropColumn(
                name: "removal_hand_mask_growth",
                table: "ai_settings");

            migrationBuilder.DropColumn(
                name: "removal_mask_expansion",
                table: "ai_settings");

            migrationBuilder.DropColumn(
                name: "removal_quality",
                table: "ai_settings");

            migrationBuilder.DropColumn(
                name: "segmentation_endpoint",
                table: "ai_settings");

            migrationBuilder.DropColumn(
                name: "segmentation_parallelism",
                table: "ai_settings");

            migrationBuilder.DropColumn(
                name: "user_message",
                table: "ai_settings");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "analysis_attempts",
                table: "rooms",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "failure_reason",
                table: "rooms",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "label_map_key",
                table: "rooms",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "label_map_revision",
                table: "rooms",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "latest_label_map_revision",
                table: "rooms",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "objects",
                table: "rooms",
                type: "jsonb",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "photo_versions",
                table: "rooms",
                type: "jsonb",
                nullable: false,
                defaultValueSql: "'[]'::jsonb");

            migrationBuilder.AddColumn<string>(
                name: "scope",
                table: "rooms",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "rooms",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "edits",
                table: "design_rooms",
                type: "jsonb",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "sizes",
                table: "design_rooms",
                type: "jsonb",
                nullable: false,
                defaultValueSql: "'[]'::jsonb");

            migrationBuilder.AddColumn<string>(
                name: "instructions",
                table: "ai_settings",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "inventory_effort",
                table: "ai_settings",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "inventory_model",
                table: "ai_settings",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "max_listed_objects",
                table: "ai_settings",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "max_masks",
                table: "ai_settings",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "max_points",
                table: "ai_settings",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "max_tokens",
                table: "ai_settings",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "min_fill",
                table: "ai_settings",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "min_fit",
                table: "ai_settings",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "min_share_inside_box",
                table: "ai_settings",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "removal_endpoint",
                table: "ai_settings",
                type: "character varying(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "removal_hand_mask_growth",
                table: "ai_settings",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "removal_mask_expansion",
                table: "ai_settings",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "removal_quality",
                table: "ai_settings",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "segmentation_endpoint",
                table: "ai_settings",
                type: "character varying(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "segmentation_parallelism",
                table: "ai_settings",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "user_message",
                table: "ai_settings",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "ai_settings",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "instructions", "inventory_effort", "inventory_model", "max_listed_objects", "max_masks", "max_points", "max_tokens", "min_fill", "min_fit", "min_share_inside_box", "removal_endpoint", "removal_hand_mask_growth", "removal_mask_expansion", "removal_quality", "segmentation_endpoint", "segmentation_parallelism", "user_message" },
                values: new object[] { "You prepare room photos for an interior-restyling app. The user will tap an object and\nrecolor it, so list the surfaces and objects a person would want to restyle: each wall\nseparately, the floor, the ceiling, furniture, rugs and other textiles, lamps, large decor,\nand fixtures such as doors, windows, cabinets and counters.\n\nRules:\n- Always list every wall that shows wall surface as its own entry (\"left wall\", \"back wall\",\n  \"right wall\"), even plain white walls and narrow strips beside windows, and the floor and\n  ceiling when visible. A tiled area or backsplash is an extra entry, not a replacement for its wall.\n- A wall is only its own surface (paint, plaster, wallpaper). Cabinets, shelves and appliances\n  built against it are separate entries, never part of the wall. The wall's box still spans the\n  whole wall from edge to edge, including the parts behind furniture, a TV or cabinets. Don't\n  list a wall that is completely hidden behind full-height cabinets.\n- Wall panels and cladding (wood slats, boards, wainscoting) and moldings (crown, skirting)\n  are separate entries, never part of the wall; a slatted panel is one entry for the whole panel.\n- Labels of walls, floors and ceilings name their finish (\"light grey painted back wall\",\n  \"light oak floor\"), not just \"wall\" or \"floor\".\n- Split large built-in units into one entry per section, so each entry is one continuous\n  surface: \"left tall cabinets\", \"upper cabinets\", \"right tall cabinets\", \"lower cabinets\",\n  \"island\". Every section of cabinetry needs an entry, including ones at the edges of the photo.\n- Doors and windows (glass doors included) have the category Opening; cabinet and wardrobe\n  doors belong to their cabinet or wardrobe.\n- One entry per physical object. Give similar objects distinct labels (\"left armchair\", \"right armchair\").\n- Labels are short, lower-case and concrete (\"oak dining table\", \"jute rug\"), usable as a segmentation prompt.\n- Skip things smaller than about 1% of the image, people, pets, and text.\n- The box encloses the object's whole visible extent, from its leftmost to its rightmost and\n  its top to its bottom visible pixel, in the photo's pixels (its size is given with the photo). Check each box\n  against the photo before answering; long objects such as islands and counters often span\n  most of the photo's width.\n- Give every wall, floor and ceiling 2 or {MaxPoints} points spread over its visible surface, each\n  clearly on the surface itself: on bare wall, floorboards or tiles, never on furniture, a\n  rug, a picture or anything else in front of it. Every other object gets no points.\n- Together the entries should cover nearly the whole photo: every large region of the photo\n  belongs to exactly one entry.\n- color is the object's main color as #RRGGBB, ignoring shadows and highlights.\n- At most {MaxListedObjects} objects, largest and most important first.\n- Set isRoom to false, with no objects, when the photo is not the interior of a room.", "Medium", "claude-sonnet-5-5", 30, 3, 3, 16000, 0.20000000000000001, 0.5, 0.80000000000000004, "https://queue.fal.run/fal-ai/bria/eraser", 0, 15, "Best", "https://fal.run/fal-ai/sam-3/image", 4, "List the objects in this room photo." });

            migrationBuilder.CreateIndex(
                name: "ix_rooms_status",
                table: "rooms",
                column: "status");
        }
    }
}
