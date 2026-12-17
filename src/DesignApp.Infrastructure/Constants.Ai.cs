namespace DesignApp.Infrastructure;

/// <summary>The AI adapters' fixed values (Claude and the image model): models, wire names, tuning and prompts.</summary>
public static partial class Constants
{
    /// <summary>The AI services: Claude reads photos and writes the builder's prompts, and fal.ai makes the photos.</summary>
    public static class Ai
    {
        /// <summary>The dependency-injection key of the real (paid) providers.</summary>
        public const string RealKey = "real";

        /// <summary>
        /// The values the <c>ai_settings</c> row is seeded with, and used when the row is missing.
        /// After seeding, the row is the source: edit it to tune the AI without a rebuild.
        /// </summary>
        public static class Defaults
        {
            /// <summary>The default provider for photo stills.</summary>
            public const string ImageEndpoint = GptFlareImageEndpoint;

            /// <summary>GPT Image 2.5 Flare's image editing queue.</summary>
            public const string GptFlareImageEndpoint = "https://queue.fal.run/openai/gpt-image-2.5/flare/edit";
        }

        /// <summary>The rules a stored setting can break, for the error message.</summary>
        public static class Rules
        {
            /// <summary>An HTTPS address.</summary>
            public const string HttpsUrl = "must be an https:// address";
        }

        /// <summary>The header that names the Anthropic workspace to bill (organization-level keys).</summary>
        public const string WorkspaceHeader = "anthropic-workspace-id";

        /// <summary>The authorization scheme fal.ai expects.</summary>
        public const string FalAuthScheme = "Key";

        /// <summary>
        /// Development only: Claude reached through Claude Code on the developer's PC (<c>claude -p</c>), signed in
        /// with their Claude subscription, so local real-AI runs don't bill the API key.
        /// </summary>
        public static class ClaudeCode
        {
            /// <summary>The Claude Code command when <c>Ai:ClaudeCodePath</c> isn't set (it must be on PATH).</summary>
            public const string DefaultPath = "claude";

            /// <summary>
            /// The empty folder Claude Code runs in (under the temp folder), so no project's CLAUDE.md,
            /// settings, hooks or MCP servers load into the call.
            /// </summary>
            public const string WorkingFolder = "designapp-claude-code";

            /// <summary>Removed from Claude Code's environment: when set, it would bill the API instead of the subscription.</summary>
            public const string ApiKeyVariable = "ANTHROPIC_API_KEY";

            /// <summary>The longest one call may take before it is stopped.</summary>
            public static readonly TimeSpan Timeout = TimeSpan.FromMinutes(5);

            /// <summary>
            /// Turns allowed: the answer plus the structured-output step. With no tools there is nothing
            /// else for Claude to do.
            /// </summary>
            public const int MaxTurns = 3;

            /// <summary>Settings for the call: no hooks from the user's own Claude Code setup.</summary>
            public const string HookFreeSettings = """{"disableAllHooks":true}""";

            /// <summary>The <c>claude</c> command-line flags and values the call uses.</summary>
            public static class Flags
            {
                /// <summary>Headless: answer and exit.</summary>
                public const string Print = "-p";
                /// <summary>How the message is sent.</summary>
                public const string InputFormat = "--input-format";
                /// <summary>How the result is printed.</summary>
                public const string OutputFormat = "--output-format";
                /// <summary>One JSON message per line.</summary>
                public const string StreamJson = "stream-json";
                /// <summary>Print every message (stream-json output requires it); the last line is the result.</summary>
                public const string Verbose = "--verbose";
                /// <summary>The model.</summary>
                public const string Model = "--model";
                /// <summary>The effort level.</summary>
                public const string Effort = "--effort";
                /// <summary>A file that replaces Claude Code's whole system prompt.</summary>
                public const string SystemPromptFile = "--system-prompt-file";
                /// <summary>The JSON schema the answer must match.</summary>
                public const string JsonSchema = "--json-schema";
                /// <summary>Which tools Claude may use.</summary>
                public const string Tools = "--tools";
                /// <summary>No tools at all.</summary>
                public const string NoTools = "";
                /// <summary>The most turns.</summary>
                public const string MaxTurns = "--max-turns";
                /// <summary>Don't save the session.</summary>
                public const string NoSessionPersistence = "--no-session-persistence";
                /// <summary>Only MCP servers given on the command line (none).</summary>
                public const string StrictMcpConfig = "--strict-mcp-config";
                /// <summary>Extra settings.</summary>
                public const string Settings = "--settings";
            }

            /// <summary>The stream-json user message's field names and values.</summary>
            public static class Wire
            {
                /// <summary>A message's kind.</summary>
                public const string Type = "type";
                /// <summary>A user message.</summary>
                public const string User = "user";
                /// <summary>The message itself.</summary>
                public const string Message = "message";
                /// <summary>Who wrote it.</summary>
                public const string Role = "role";
                /// <summary>Its blocks.</summary>
                public const string Content = "content";
                /// <summary>An image block.</summary>
                public const string Image = "image";
                /// <summary>An image's source.</summary>
                public const string Source = "source";
                /// <summary>Inline image data.</summary>
                public const string Base64 = "base64";
                /// <summary>The image's MIME type.</summary>
                public const string MediaType = "media_type";
                /// <summary>The image bytes.</summary>
                public const string Data = "data";
                /// <summary>A text block, and its text.</summary>
                public const string Text = "text";
            }

            /// <summary>The fields of Claude Code's result line (the last stream-json line, of type <c>result</c>).</summary>
            public static class Fields
            {
                /// <summary>A line's kind.</summary>
                public const string Type = "type";
                /// <summary>The kind of the result line.</summary>
                public const string ResultType = "result";
                /// <summary>Whether the run failed.</summary>
                public const string IsError = "is_error";
                /// <summary>The final text, or the failure.</summary>
                public const string Result = "result";
                /// <summary>The answer that matched the JSON schema.</summary>
                public const string StructuredOutput = "structured_output";
                /// <summary>Tokens per model.</summary>
                public const string ModelUsage = "modelUsage";
                /// <summary>A model's input tokens.</summary>
                public const string InputTokens = "inputTokens";
                /// <summary>A model's output tokens.</summary>
                public const string OutputTokens = "outputTokens";
                /// <summary>A model's tokens read from the prompt cache.</summary>
                public const string CacheReadTokens = "cacheReadInputTokens";
                /// <summary>A model's tokens written to the prompt cache.</summary>
                public const string CacheWriteTokens = "cacheCreationInputTokens";
                /// <summary>Claude Code's own estimate of the run's API price.</summary>
                public const string CostUsd = "total_cost_usd";
            }

            /// <summary>Messages for a failed call (developer-facing; the user sees a short failure).</summary>
            public static class Messages
            {
                /// <summary>Claude Code couldn't be started.</summary>
                /// <param name="path">The command tried.</param>
                /// <param name="reason">Why it failed.</param>
                /// <returns>The text.</returns>
                public static string NotStarted(string path, string reason)
                {
                    return $"Claude Code ('{path}') couldn't be started: {reason}. Install it and sign in with your Claude subscription (run 'claude', then /login).";
                }

                /// <summary>Claude Code ran but gave no usable answer.</summary>
                /// <param name="reason">What it said.</param>
                /// <returns>The text.</returns>
                public static string Failed(string reason)
                {
                    return $"Claude Code gave no usable answer: {reason}";
                }

                /// <summary>Claude Code took longer than <see cref="Timeout"/>.</summary>
                public const string TimedOut = "Claude Code took too long to answer.";
            }
        }

        /// <summary>Claude reading a photo (the API and the Claude Code route share it).</summary>
        public static class Claude
        {
            /// <summary>Sent with the photo: Claude gives boxes most accurately in the image's own pixels.</summary>
            /// <param name="width">The photo's width in pixels.</param>
            /// <param name="height">The photo's height in pixels.</param>
            /// <returns>The text.</returns>
            public static string ImageSize(int width, int height)
            {
                return $"The photo is {width} x {height} pixels. Give every box and point in these pixels, measured from the top-left corner.";
            }
        }

        /// <summary>fal.ai answers.</summary>
        public static class Fal
        {
            /// <summary>Images returned inline start with this.</summary>
            public const string DataUriScheme = "data:";

            /// <summary>The most characters fal.ai takes in one object's description (a longer one is refused with a 422).</summary>
            public const int MaxDescriptionLength = 500;

            /// <summary>How much of a failed answer is logged: enough for the reason, not an echoed image.</summary>
            public const int MaxErrorLength = 1500;
        }

        /// <summary>The room builder's language model: Claude Haiku turns descriptions into objects and plans into prompts.</summary>
        public static class RoomBuilder
        {
            /// <summary>The model: fast and cheap, and these are short text tasks.</summary>
            public const string Model = "claude-haiku-5-5";

            /// <summary>The most tokens one answer may have.</summary>
            public const int MaxTokens = 1024;

            /// <summary>The label a described object gets when Claude gives none.</summary>
            public const string CustomKey = "custom";

            /// <summary>The instructions for turning a description into an object.</summary>
            public const string DescribeSystem =
                "You turn a person's description of a piece of furniture or decor into an object for a simple 3D room planner. " +
                "Give a short name (one to four words, lower case), the closest shape from the list, its real-world width, " +
                "depth and height in centimetres (use the sizes the person gives; otherwise typical sizes), and its main color " +
                "as #RRGGBB (oak is about #B8864B, walnut #6B4A2E, white #F2F0EB, black #2A2A2A). Width is the side facing " +
                "the room, depth goes back towards the wall. Things hung on a wall are Picture when flat (paintings, mirrors, a wall " +
                "TV) or WallBox (upper cabinets, wall shelves, a cooker hood); their depth is how far they stick out from the wall.";

            /// <summary>The message with the person's description.</summary>
            /// <param name="roomType">The room it is for.</param>
            /// <param name="description">The person's words.</param>
            /// <returns>The text.</returns>
            public static string DescribeMessage(string roomType, string description)
            {
                return $"Room: {roomType}. Object: {description}";
            }

            /// <summary>The answer's field names for a described object.</summary>
            public static class Fields
            {
                /// <summary>Its name.</summary>
                public const string Label = "label";
                /// <summary>Its shape.</summary>
                public const string Shape = "shape";
                /// <summary>Its width.</summary>
                public const string Width = "width";
                /// <summary>Its depth.</summary>
                public const string Depth = "depth";
                /// <summary>Its height.</summary>
                public const string Height = "height";
                /// <summary>Its color.</summary>
                public const string Color = "color";
            }

            /// <summary>What the user is told when the language model fails.</summary>
            public static class Messages
            {
                /// <summary>A description that gave no usable object.</summary>
                public const string DescribeFailed = "The AI couldn't make that object. Try describing it differently.";

                /// <summary>A photo that gave no usable plan.</summary>
                public const string PhotoPlanFailed = "The AI couldn't read this photo into a room. Try another photo of the room.";
            }

            /// <summary>Reading the photo of one product into the upload form's details (a short vision task, so Haiku is enough).</summary>
            public static class ProductPhoto
            {
                /// <summary>The model.</summary>
                public const string Model = "claude-haiku-5-5";

                /// <summary>The most tokens the answer may have.</summary>
                public const int MaxTokens = 1024;

                /// <summary>The instructions.</summary>
                public const string System =
                    "You look at a photo of one piece of furniture or decor and fill in a form for a simple 3D room planner. " +
                    "Give a short name (one to four words), the closest category from the list, how it is drawn (Box for most things " +
                    "standing on the floor, Cylinder for round ones such as a pouf, a round table or a floor lamp, WallBox for things " +
                    "hung on a wall), its real-world width, depth and height in centimetres (a photo has no scale: use the typical " +
                    "size of such a thing), its main color as #RRGGBB, and what it looks made of (one or two words, or empty). " +
                    "Width is the side facing the viewer. Answer only with the JSON the schema asks for.";

                /// <summary>The message sent with the photo.</summary>
                public const string Message = "Fill in the form for the product in this photo.";

                /// <summary>The answer's field names.</summary>
                public static class Fields
                {
                    /// <summary>Its name.</summary>
                    public const string Name = "name";
                    /// <summary>Its category.</summary>
                    public const string Category = "category";
                    /// <summary>How it is drawn.</summary>
                    public const string Shape = "shape";
                    /// <summary>Its width.</summary>
                    public const string Width = "width";
                    /// <summary>Its depth.</summary>
                    public const string Depth = "depth";
                    /// <summary>Its height.</summary>
                    public const string Height = "height";
                    /// <summary>Its color.</summary>
                    public const string Color = "color";
                    /// <summary>What it is made of.</summary>
                    public const string Material = "material";
                }

                /// <summary>What the fake suggests for every photo.</summary>
                public static class Fake
                {
                    /// <summary>The name.</summary>
                    public const string Name = "Walnut sideboard";
                    /// <summary>The material.</summary>
                    public const string Material = "walnut";
                    /// <summary>The color.</summary>
                    public const string Color = "#7A5230";
                }
            }

            /// <summary>Reading a room photo into a plan (a vision task, so a stronger model than the short text tasks).</summary>
            public static class Photo
            {
                /// <summary>The model.</summary>
                public const string Model = "claude-sonnet-5-5";

                /// <summary>The most tokens the answer may have (a plan of 20 objects is about 1,000).</summary>
                public const int MaxTokens = 16000;

                /// <summary>The instructions.</summary>
                public const string System =
                    "You read a photo of a room into a floor plan for a room builder, which draws the plan in 3D and has an image " +
                    "model turn that view into a photo. Measure carefully from the photo: use the usual sizes of things (doors are " +
                    "about 210 cm tall, kitchen worktops 90 cm, sofas 85 cm, ceilings 240-280 cm) to judge the room's size and each " +
                    "object's place. Objects must not overlap on the plan. Answer only with the JSON the schema asks for.";

                /// <summary>The plan's conventions, before the catalog.</summary>
                public static readonly string[] Rules =
                [
                    "- The photo looks at the room's BACK wall, from somewhere near the FRONT wall. cameraX and cameraY are where it was " +
                    "taken from, in cm from the LEFT and the BACK wall like the objects' x and y (a photo looking diagonally across the " +
                    "room was taken near a front corner). Nothing stands where the camera is.",
                    "- widthMetres is from the left wall to the right wall, lengthMetres from the back wall to the front wall, heightMetres the " +
                    "ceiling, all in METRES (such as 4.2, never 420). Include the part of the room behind the camera that the photo doesn't " +
                    "show, as a guess. Everything else is in centimetres.",
                    "- Objects standing on the floor: x is their middle in cm from the LEFT wall, y their middle in cm from the BACK wall. " +
                    "rotation is clockwise from above: 0 faces the front wall (the camera), 90 faces the left wall, 180 the back wall, " +
                    "270 the right wall; a bed's headboard and a sofa's back are its back, so a bed with its headboard on the back wall has rotation " +
                    "0, and a sofa with its back to the left wall has rotation 270. width and depth are before turning. wall is None for them.",
                    "- Windows, doors and things hung on a wall (pictures, TVs, mirrors, wall cabinets, shelves, radiators): wall is Back, Right, " +
                    "Front or Left; along is their middle in cm from the wall's left end as seen from inside the room facing it (the back " +
                    "wall's left end is the left corner; the right wall's is its back corner; the left wall's is its front corner); elevation " +
                    "is their bottom above the floor.",
                    "- Use only these catalog objects (key: variant key = label width x depth x height cm, then its materials). Pick the " +
                    "closest key and variant, then set its real size, its color as #RRGGBB, and one of its materials (or empty). Leave out " +
                    "what isn't in the catalog, and small things on furniture.",
                    "- Each thing once: a shower with glass walls or a glass screen is one glass-shower, its tray included (shower is only " +
                    "an open tray).",
                    "- decorations: the small things the photo shows on or in each object (a fruit bowl, a vase with flowers, a plant, " +
                    "cutting boards, a throw), only from that object's decorations in the catalog, at most 5; an empty list when none.",
                    "- Seats at an island or counter are stool (variant backed for one with a back, at counter or bar height), never chair: " +
                    "a dining chair stretched to counter height looks wrong.",
                    "- Kitchens: an island is as long as it is (about 60 cm per stool along its seating side) and 90-120 cm deep. Every run " +
                    "of wall cabinets is an upper-cabinets on its wall, as wide as the run (the glass variant for glass fronts); cabinets " +
                    "from floor to ceiling are tall-cabinets. A decorative hood (plaster, wood-clad or a metal canopy) is range-hood. " +
                    "Pendants are the pendant-light or lantern-pendant variant nearest their shape (a glass globe, a lantern, a woven " +
                    "basket), a burst of arms or a ring is statement-chandelier, with the material they are made of. An island on legs, " +
                    "with a waterfall edge (its top down both ends) or with open shelves is feature-island; Windsor or spindle-back " +
                    "stools, upholstered stools on a slim metal frame or on wooden legs are designer-stool; stools with a curved, " +
                    "barrel or horseshoe back are curved-stool. Marble with broad, bold grey veins is bold-veined marble. A stone slab on the wall " +
                    "behind the worktop (a dramatic marble) is stone-slab; a tiled wall is a wall area in Tiles.",
                ];

                /// <summary>The photo's size, before the rules.</summary>
                /// <param name="width">Its width, in pixels.</param>
                /// <param name="height">Its height, in pixels.</param>
                public static string Size(int width, int height)
                {
                    return $"The photo is {width} x {height} px. Read it into a rectangular room plan:";
                }

                /// <summary>One catalog object, for the list.</summary>
                /// <param name="key">Its key.</param>
                /// <param name="variants">Its variations, each as "key = label w x d x h".</param>
                /// <param name="materials">Its materials, if any.</param>
                /// <param name="decorations">Its decorations, if any.</param>
                public static string CatalogLine(string key, IEnumerable<string> variants, IReadOnlyList<string> materials, IReadOnlyList<string> decorations)
                {
                    var made = materials.Count > 0 ? $" ; materials: {string.Join(", ", materials)}" : "";
                    var dressed = decorations.Count > 0 ? $" ; decorations: {string.Join(", ", decorations)}" : "";

                    return $"  {key}: {string.Join(" | ", variants)}{made}{dressed}";
                }

                /// <summary>The last lines: the room's surfaces, its finish, architecture and fittings.</summary>
                public static readonly string[] Surfaces =
                [
                    "- Also the walls' color and finish, the floor's color and type, and the ceiling light.",
                    "- finish: the ceiling's and the trim's (skirting boards, door and window frames, mouldings) colors as #RRGGBB; the painted " +
                    "walls' sheen; the floor's material, one of its type's below, or empty when unsure; the lamps' light tone; and the time of " +
                    "day the light looks like.",
                    "- architecture: the ceiling (Flat; Beams, with the beams' color; Coffered; or Tray), the mouldings along the walls (Crown at " +
                    "the ceiling, PictureRail, DadoRail; an empty list when there are none), the wainscot (panelling on the lower walls; None " +
                    "when there is none) and the door and window casing (Plain, Simple, Wide or Ornate).",
                    "- fittings, as the kitchen's and bathroom's cabinets, sink, taps and tiles show them: the cabinet fronts, glass doors on the " +
                    "upper cabinets, the handles, the metal finish of the handles and taps, the kitchen sink and tap, the bathroom basin, and how " +
                    "the wall or floor tiles are laid. A room without them, or a detail the photo doesn't show, keeps Slab, no glass, Bar, " +
                    "BrushedSteel, Undermount, Gooseneck, Integrated and Grid.",
                    "- worktop, as a kitchen shows it: the worktop's material and color (a white marble-look quartz is quartz, white), and " +
                    "what covers the wall behind the worktops (Upstand for a low strip, WorktopUp for the same stone up the wall, Tiles, " +
                    "Glass, None) with its color. Tiles on the wall behind the worktops (zellige, subway, square, even when they run up the " +
                    "whole wall) are Tiles with the tiles' color, and the fittings' tiles say how they are laid. A room without a worktop " +
                    "keeps quartz, #F2F0EB, Upstand, #F2F0EB.",
                    "- Only what the photo clearly shows: when unsure, keep the plain choice (Flat, no mouldings, None, Simple, Matte, Warm, Midday).",
                ];

                /// <summary>The floor materials, for the finish's line.</summary>
                /// <param name="materials">Each floor type's materials.</param>
                public static string FloorMaterials(IEnumerable<KeyValuePair<Domain.Constants.FloorType, IReadOnlyList<string>>> materials)
                {
                    return "  Floor materials: " + string.Join("; ", materials.Select(m => $"{m.Key}: {string.Join(", ", m.Value)}"));
                }

                /// <summary>The value for an object on the floor, in an answer's <c>wall</c>.</summary>
                public const string OnFloor = "None";

                /// <summary>The answer's field names.</summary>
                public static class Fields
                {
                    /// <summary>The room type.</summary>
                    public const string RoomType = "roomType";
                    /// <summary>The room's width, in metres (the unit in the name: an unnamed one came back in centimetres).</summary>
                    public const string RoomWidth = "widthMetres";
                    /// <summary>The room's length, in metres.</summary>
                    public const string RoomLength = "lengthMetres";
                    /// <summary>The room's ceiling height, in metres.</summary>
                    public const string RoomHeight = "heightMetres";
                    /// <summary>An object's width, in centimetres.</summary>
                    public const string Width = "width";
                    /// <summary>An object's height, in centimetres.</summary>
                    public const string Height = "height";
                    /// <summary>The walls' color.</summary>
                    public const string WallColor = "wallColor";
                    /// <summary>The walls' finish.</summary>
                    public const string Walls = "walls";
                    /// <summary>The floor's color.</summary>
                    public const string FloorColor = "floorColor";
                    /// <summary>The floor's type.</summary>
                    public const string FloorType = "floorType";
                    /// <summary>The ceiling light.</summary>
                    public const string CeilingLight = "ceilingLight";
                    /// <summary>Where the photo was taken from, across the plan.</summary>
                    public const string CameraX = "cameraX";
                    /// <summary>Where the photo was taken from, down the plan.</summary>
                    public const string CameraY = "cameraY";
                    /// <summary>The objects.</summary>
                    public const string Objects = "objects";
                    /// <summary>An object's catalog key.</summary>
                    public const string Key = "key";
                    /// <summary>An object's variation key.</summary>
                    public const string Variant = "variant";
                    /// <summary>An object's middle across the plan.</summary>
                    public const string X = "x";
                    /// <summary>An object's middle down the plan.</summary>
                    public const string Y = "y";
                    /// <summary>An object's turn.</summary>
                    public const string Rotation = "rotation";
                    /// <summary>An object's depth.</summary>
                    public const string Depth = "depth";
                    /// <summary>An object's color.</summary>
                    public const string Color = "color";
                    /// <summary>An object's material.</summary>
                    public const string Material = "material";
                    /// <summary>The wall an object is on.</summary>
                    public const string Wall = "wall";
                    /// <summary>An object's middle along its wall.</summary>
                    public const string Along = "along";
                    /// <summary>An object's bottom above the floor.</summary>
                    public const string Elevation = "elevation";
                    /// <summary>The room's finish.</summary>
                    public const string Finish = "finish";
                    /// <summary>The ceiling's color.</summary>
                    public const string CeilingColor = "ceilingColor";
                    /// <summary>The trim's color.</summary>
                    public const string TrimColor = "trimColor";
                    /// <summary>The painted walls' sheen.</summary>
                    public const string WallSheen = "wallSheen";
                    /// <summary>The floor's material.</summary>
                    public const string FloorMaterial = "floorMaterial";
                    /// <summary>The lamps' light tone.</summary>
                    public const string LightTone = "lightTone";
                    /// <summary>The time of day.</summary>
                    public const string TimeOfDay = "timeOfDay";
                    /// <summary>The room's architecture.</summary>
                    public const string Architecture = "architecture";
                    /// <summary>The ceiling's shape.</summary>
                    public const string Ceiling = "ceiling";
                    /// <summary>The beams' color.</summary>
                    public const string BeamColor = "beamColor";
                    /// <summary>The mouldings.</summary>
                    public const string Mouldings = "mouldings";
                    /// <summary>The wainscot.</summary>
                    public const string Wainscot = "wainscot";
                    /// <summary>The casing.</summary>
                    public const string Casing = "casing";
                    /// <summary>The fittings.</summary>
                    public const string Fittings = "fittings";
                    /// <summary>The cabinet fronts.</summary>
                    public const string CabinetFronts = "cabinetFronts";
                    /// <summary>Glass doors on the upper cabinets.</summary>
                    public const string GlassUpperCabinets = "glassUpperCabinets";
                    /// <summary>The handles.</summary>
                    public const string Handles = "handles";
                    /// <summary>The metal finish.</summary>
                    public const string Hardware = "hardware";
                    /// <summary>The kitchen's worktop.</summary>
                    public const string Worktop = "worktop";
                    /// <summary>The worktop's material.</summary>
                    public const string WorktopMaterial = "material";
                    /// <summary>The worktop's color.</summary>
                    public const string WorktopColor = "color";
                    /// <summary>What covers the wall behind the worktop.</summary>
                    public const string Backsplash = "backsplash";
                    /// <summary>The backsplash's color.</summary>
                    public const string BacksplashColor = "backsplashColor";
                    /// <summary>An object's decorations.</summary>
                    public const string Decorations = "decorations";
                    /// <summary>The kitchen sink.</summary>
                    public const string KitchenSink = "kitchenSink";
                    /// <summary>The kitchen tap.</summary>
                    public const string KitchenTap = "kitchenTap";
                    /// <summary>The basin.</summary>
                    public const string Basin = "basin";
                    /// <summary>How the tiles are laid.</summary>
                    public const string TilePattern = "tilePattern";
                }
            }
        }

        /// <summary>Limits for a contact sheet of cropped references for the next view.</summary>
        public static class ProductReferences
        {
            /// <summary>Maximum number of source photos represented on one sheet.</summary>
            public const int MaxProducts = 12;
            /// <summary>Width and height of a sheet cell in pixels.</summary>
            public const int CellSize = 256;
            /// <summary>White space around a crop in pixels.</summary>
            public const int Margin = 12;
            /// <summary>Minimum usable width and height in the source photo.</summary>
            public const int MinPixels = 40;
            /// <summary>How close a box can be to an edge before it is treated as clipped.</summary>
            public const double EdgeMargin = 0.008;
            /// <summary>Largest part of a crop that can overlap another product.</summary>
            public const double MaxOverlap = 0.10;
            /// <summary>Quality argument for lossless PNG encoding.</summary>
            public const int PngQuality = 100;
            /// <summary>Largest edge of a product cutout.</summary>
            public const int CutoutMaxEdge = 480;
            /// <summary>Smallest edge that can safely be sampled.</summary>
            public const int CutoutMinEdge = 24;
            /// <summary>Per-row edge sample width as a fraction of the crop's width.</summary>
            public const int CutoutEdgeDivisor = 20;
            /// <summary>Smallest number of pixels sampled at an edge.</summary>
            public const int CutoutMinSamples = 2;
            /// <summary>Largest number of pixels sampled at an edge.</summary>
            public const int CutoutMaxSamples = 6;
            /// <summary>Largest RGB channel difference allowed between the two background samples.</summary>
            public const int CutoutEdgeAgreement = 27;
            /// <summary>Maximum shift in a bright background under a shadow.</summary>
            public const int CutoutShadowLimit = 62;
            /// <summary>Minimum brightness of a channel in a sampled light background.</summary>
            public const int CutoutLightBackground = 150;
            /// <summary>Largest change in the relative channel strengths under a shadow.</summary>
            public const int CutoutChromaTolerance = 10;
            /// <summary>Channel difference below which a pixel matches the background.</summary>
            public const int CutoutBackgroundDistance = 8;
            /// <summary>Channel difference across which the mask fades to an opaque foreground.</summary>
            public const double CutoutFade = 12;
            /// <summary>Smallest accepted foreground share.</summary>
            public const double CutoutMinForeground = 0.24;
            /// <summary>Largest accepted foreground share; below this much improvement keep the source.</summary>
            public const double CutoutMaxForeground = 0.96;
        }

        /// <summary>Turning a built room's 3D view into a realistic photo with fal.ai.</summary>
        public static class Images
        {
            /// <summary>The photo's width, the same as the 3D view the browser draws (<c>BUILDER.guide</c>).</summary>
            public const int Width = 1024;

            /// <summary>The photo's height, the same as the 3D view the browser draws.</summary>
            public const int Height = 768;

            /// <summary>The photo's format.</summary>
            public const string OutputFormat = "jpeg";

            /// <summary>The fewest pixels GPT Flare draws.</summary>
            public const int GptMinPixels = 655_360;

            /// <summary>The most pixels GPT Flare draws.</summary>
            public const int GptMaxPixels = 8_294_400;

            /// <summary>The longest side GPT Flare draws.</summary>
            public const int GptMaxEdge = 3840;

            /// <summary>Both sides of a GPT Flare photo are multiples of this.</summary>
            public const int GptGrid = 16;

            /// <summary>The GPT Flare quality used in the room fidelity comparison.</summary>
            public const string GptQuality = "medium";

            /// <summary>Guide priority for still generation, including when a second image shows another camera angle.</summary>
            public const string GptGuidePriority = "Use the first image as the fixed camera frame. Preserve its crop, perspective, object count, silhouettes, " +
                "proportions, facing and occlusion. Preserve the visible backs, arms and legs of chairs without widening or duplicating them. " +
                "Use any second image only for furniture appearance. Keep the existing lighting direction and bare floor.";

            /// <summary>The reference photo's position in the image list (the 3D view is first, at 0).</summary>
            public const int ReferenceIndex = 1;

            /// <summary>
            /// Whether the model may rewrite the prompt first: off, since the prompt is written to the centimetre from the
            /// plan, and a rewrite could add things to the room.
            /// </summary>
            public const bool PromptExpansion = false;

            /// <summary>The 3D view sent inline starts with this.</summary>
            public const string PngDataUri = "data:image/png;base64,";

            /// <summary>A photo to decorate, sent inline, starts with this.</summary>
            public const string JpegDataUri = "data:image/jpeg;base64,";

            /// <summary>How often the queued job is checked.</summary>
            public static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(2);

            /// <summary>How long a job may take before it is given up.</summary>
            public static readonly TimeSpan MaxWait = TimeSpan.FromMinutes(3);

            /// <summary>The longest one call to the queue may take.</summary>
            public static readonly TimeSpan CallTimeout = TimeSpan.FromSeconds(30);

            /// <summary>The name of the image client's resilience handler.</summary>
            public const string ResilienceName = "fal-images";

            /// <summary>The most failed status checks in a row before the job is given up.</summary>
            public const int MaxStatusErrors = 5;

            /// <summary>The queue's status of a finished job.</summary>
            public const string Completed = "COMPLETED";

            /// <summary>The wire names of the request and the answers.</summary>
            public static class Json
            {
                /// <summary>The instruction.</summary>
                public const string Prompt = "prompt";
                /// <summary>The images to start from: the 3D view, or the photo to decorate.</summary>
                public const string ImageUrls = "image_urls";
                /// <summary>The photo's size.</summary>
                public const string ImageSize = "image_size";
                /// <summary>A size's width.</summary>
                public const string Width = "width";
                /// <summary>A size's height.</summary>
                public const string Height = "height";
                /// <summary>The photo's format.</summary>
                public const string OutputFormat = "output_format";
                /// <summary>The GPT Flare output-quality tier.</summary>
                public const string Quality = "quality";
                /// <summary>Whether the model may rewrite the prompt.</summary>
                public const string PromptExpansion = "enable_prompt_expansion";
                /// <summary>The seed that makes a photo repeatable.</summary>
                public const string Seed = "seed";
                /// <summary>The objects to draw inside given boxes.</summary>
                public const string BoundingBoxes = "bounding_boxes";
                /// <summary>A box's object id.</summary>
                public const string Label = "label";
                /// <summary>A box's object in words.</summary>
                public const string Description = "description";
                /// <summary>A box's place.</summary>
                public const string Box = "box";
                /// <summary>A copied object's reference image: its position in the image list, from 0.</summary>
                public const string SourceImageIndex = "source_image_index";
                /// <summary>Where a copied object is in its reference image.</summary>
                public const string SourceBox = "source_box";
                /// <summary>Where a copied object goes in the photo.</summary>
                public const string TargetBox = "target_box";
                /// <summary>A box's left edge.</summary>
                public const string XMin = "x_min";
                /// <summary>A box's top edge.</summary>
                public const string YMin = "y_min";
                /// <summary>A box's right edge.</summary>
                public const string XMax = "x_max";
                /// <summary>A box's bottom edge.</summary>
                public const string YMax = "y_max";
                /// <summary>Where the job's status is.</summary>
                public const string StatusUrl = "status_url";
                /// <summary>Where the job's result is.</summary>
                public const string ResponseUrl = "response_url";
                /// <summary>The job's status.</summary>
                public const string Status = "status";
                /// <summary>Why the job failed.</summary>
                public const string Error = "error";
                /// <summary>The photos.</summary>
                public const string Images = "images";
                /// <summary>A photo's address.</summary>
                public const string Url = "url";
            }

            /// <summary>What the user is told when the image model fails.</summary>
            public static class Messages
            {
                /// <summary>A photo that couldn't be made.</summary>
                public const string Failed = "The photo couldn't be made right now. Try again in a moment.";
            }
        }
    }
}
