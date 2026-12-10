namespace DesignApp.Infrastructure;

/// <summary>
/// Every fixed value of the adapters in one place: configuration keys and defaults, the AI
/// services' wire names and tuning, image processing, the database mapping, background jobs and
/// the messages shown to users.
/// </summary>
public static class Constants
{
    /// <summary>Sending email.</summary>
    public static class Email
    {
        /// <summary>The usual port of mail submission.</summary>
        public const int DefaultPort = 587;

        /// <summary>The sender when none is configured.</summary>
        public const string DefaultFrom = "DesignApp <no-reply@designapp.local>";

        /// <summary>Domains reserved for examples and tests, where no mail can arrive.</summary>
        public static readonly string[] MadeUpDomains = ["example.com", "example.org", "example.net", "test", "example", "invalid"];

        /// <summary>Why sending fails without a server.</summary>
        public const string NotSetUp = "Email isn't set up: set Email:Host.";

        /// <summary>How long the mail server may take for one step.</summary>
        public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(15);
    }

    /// <summary>Google sign-in.</summary>
    public static class Google
    {
        /// <summary>The addresses Google runs itself.</summary>
        public const string MailDomain = "@gmail.com";

        /// <summary>Where Google says which app an access token was made for; the token follows.</summary>
        public const string TokenInfoUrl = "https://oauth2.googleapis.com/tokeninfo?access_token=";

        /// <summary>Where Google says who an access token belongs to.</summary>
        public const string UserInfoUrl = "https://openidconnect.googleapis.com/v1/userinfo";

        /// <summary>How the token is sent.</summary>
        public const string AuthScheme = "Bearer";
    }

    /// <summary>Configuration sections and keys.</summary>
    public static class Config
    {
        /// <summary>The section of the <c>AiOptions</c> settings.</summary>
        public const string AiSection = "Ai";

        /// <summary>The section of the <c>StorageOptions</c> settings.</summary>
        public const string StorageSection = "Storage";

        /// <summary>The section of the <c>EmailOptions</c> settings.</summary>
        public const string EmailSection = "Email";

        /// <summary>The section of the <c>GoogleOptions</c> settings.</summary>
        public const string GoogleSection = "Google";

        /// <summary>Whether pending migrations run when the API starts.</summary>
        public const string MigrateOnStartup = "Database:MigrateOnStartup";

        /// <summary>The Postgres database (and connection string) name; the AppHost must use the same.</summary>
        public const string DatabaseName = "designapp";

        /// <summary>A placeholder connection string for the EF Core tools, which never connect.</summary>
        public const string DesignTimeConnection = "Host=localhost;Database=designapp";

        /// <summary>Shown at startup when the storage keys are missing.</summary>
        public const string StorageKeysRequired = "Storage:AccessKey and Storage:SecretKey are required.";

        /// <summary>Shown at startup when the real AI's keys are missing outside Development.</summary>
        public const string AiKeysRequired =
            "Ai:FalKey and either Ai:AnthropicApiKey or (in Development) Ai:UseClaudeSubscription are required unless Ai:UseFakes is true.";

        /// <summary>Shown at startup when the Claude subscription is switched on outside Development.</summary>
        public const string ClaudeSubscriptionDevelopmentOnly =
            "Ai:UseClaudeSubscription is for local development only; production uses Ai:AnthropicApiKey.";

        /// <summary>Shown when a real-AI run is asked for but the keys aren't set.</summary>
        public const string RealAiNotSetUp =
            "The real AI isn't set up: Ai:FalKey and either Ai:AnthropicApiKey or (in Development) Ai:UseClaudeSubscription are needed.";
    }

    /// <summary>The AI services: Claude reads photos and writes the builder's prompts, FLUX on fal.ai makes the photos.</summary>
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
            /// <summary>
            /// The room builder's image model on fal.ai's queue: FLUX 3 Image Klein's editing, $0.009 a 1K photo, about
            /// 5 s. In a side-by-side test of the 3D view and of adding decorations (November 2026) it kept the camera,
            /// sizes and colors best of FLUX Kontext dev, Seedream 5.5, MAI-Image-2.5, Muse Image and H3-Image, and was the
            /// cheapest. Another model that takes the same request (a list of images, a size) can go in this column.
            /// </summary>
            public const string ImageEndpoint = "https://queue.fal.run/blackforestlabs/flux-3/klein/edit-image";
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

        /// <summary>Turning a built room's 3D view into a realistic photo with an image model on fal.ai (FLUX 3 Image Klein).</summary>
        public static class Images
        {
            /// <summary>The photo's width, the same as the 3D view the browser draws (<c>BUILDER.guide</c>).</summary>
            public const int Width = 1024;

            /// <summary>The photo's height, the same as the 3D view the browser draws.</summary>
            public const int Height = 768;

            /// <summary>The photo's format.</summary>
            public const string OutputFormat = "jpeg";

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

    /// <summary>The room builder's catalog of common objects, embedded in this assembly.</summary>
    public static class Builder
    {
        /// <summary>The catalog's resource name.</summary>
        public const string CatalogResource = "DesignApp.Builder/catalog.json";
    }

    /// <summary>The paint palettes, embedded in this assembly as <c>Palettes/&lt;id&gt;.json</c>.</summary>
    public static class Palettes
    {
        /// <summary>Starts the resource name of every palette file (set as LogicalName in the project file).</summary>
        public const string ResourcePrefix = "DesignApp.Palettes/";
    }

    /// <summary>The built-in library's files, embedded in this assembly under <c>Library/&lt;design&gt;/</c>.</summary>
    public static class Library
    {
        /// <summary>Starts the resource name of every library file (set as LogicalName in the project file).</summary>
        public const string ResourcePrefix = "DesignApp.Library/";

        /// <summary>A design's details and room list, in its folder.</summary>
        public const string DesignFile = "design.json";

        /// <summary>A layout's photo: <c>&lt;room&gt;/&lt;layout&gt;.jpg</c>.</summary>
        public const string PhotoSuffix = ".jpg";

        /// <summary>The width of a layout's thumbnail, in pixels: sharp in a tile on a high-density screen.</summary>
        public const int ThumbnailWidth = 640;

        /// <summary>The JPEG quality of a thumbnail or a cover (0-100).</summary>
        public const int ThumbnailQuality = 80;

        /// <summary>A design's cover shows this many rooms per row.</summary>
        public const int CoverColumns = 3;

        /// <summary>A design's cover shows this many rows of rooms.</summary>
        public const int CoverRows = 2;

        /// <summary>The width of one room in a cover, in pixels.</summary>
        public const int CoverCellWidth = 400;

        /// <summary>The height of one room in a cover, in pixels (the photos' 4:3).</summary>
        public const int CoverCellHeight = 300;

        /// <summary>The gap between the rooms of a cover, in pixels.</summary>
        public const int CoverGap = 4;
    }

    /// <summary>
    /// Tuning of the color correction of photos made from a built room (<see cref="Photos.SkiaPhotoColors"/>), found on
    /// seven real photos: it brought their regions from a median CIEDE2000 of 15 from the 3D view to about 1.
    /// </summary>
    public static class ColorCorrection
    {
        /// <summary>
        /// How far in from a region's edge its typical color is measured, in pixels: at the edge the photo and the 3D
        /// view may not line up.
        /// </summary>
        public const int EdgeMargin = 4;

        /// <summary>The fewest pixels a region's inside needs for its color to be corrected.</summary>
        public const int MinInsidePixels = 400;

        /// <summary>How softly a region's shift fades across its edge: the spread of its blur, in pixels.</summary>
        public const double Feather = 3.0;

        /// <summary>How far the blur reaches, in spreads.</summary>
        public const double FeatherReach = 3.0;

        /// <summary>
        /// The Lab distance from a region's typical color at which a pixel is shifted only to 37% (e^-1): what the AI
        /// added on an object, such as a throw on an armchair or books on a table, keeps its own color.
        /// </summary>
        public const double Likeness = 28.0;

        /// <summary>
        /// How much lightness counts, against hue and colorfulness, in telling which planned color a pixel of a surface
        /// shows: the 3D view's shading darkens a wall, which says little about its paint.
        /// </summary>
        public const double SurfaceLightnessWeight = 0.25;

        /// <summary>
        /// The size of the Lab grid's cells, in Lab units, in which a region's most common color is found: the cell its
        /// pixels fill most.
        /// </summary>
        public const double ColorCell = 8.0;

        /// <summary>
        /// How far from the fullest cell's middle a pixel still belongs to the region's main part, in Lab units: a white
        /// cooker's body, not its black oven window.
        /// </summary>
        public const double MainPartReach = 14.0;

        /// <summary>The smallest shift worth making, in Lab units: below it the region is left as it is.</summary>
        public const double MinShift = 0.5;

        /// <summary>A blurred weight below this doesn't count.</summary>
        public const double MinWeight = 0.001;

        /// <summary>
        /// The most pixels the correction works on: a larger photo (a 360-degree one, 4096 by 2048) is measured on a copy
        /// scaled down to this, and the shifts found are scaled up and added to the photo. The pixel sizes above are
        /// tuned for photos this size, and the full 360-degree photo took about 20 seconds.
        /// </summary>
        public const int MaxPixels = 2048 * 1024;

        /// <summary>Where a scaled-up shift's zero is, in its 8-bit channels: shifts from -128 to 127 fit.</summary>
        public const int ShiftZero = 128;
    }

    /// <summary>The database mapping.</summary>
    public static class Persistence
    {
        /// <summary>The longest owner id (an Identity user id or a guest id).</summary>
        public const int OwnerIdLength = 128;

        /// <summary>The longest storage key.</summary>
        public const int StorageKeyLength = 300;

        /// <summary>The longest status or scope name stored as text.</summary>
        public const int EnumNameLength = 20;

        /// <summary>The longest AI mode name stored as text.</summary>
        public const int AiModeLength = 10;

        /// <summary>The longest library layout name, such as <c>minimalist/kitchen/2</c>.</summary>
        public const int LibraryRoomLength = 100;

        /// <summary>The column type for objects and edits kept with their row.</summary>
        public const string Json = "jsonb";

        /// <summary>The shadow property mapped to Postgres's xmin row version.</summary>
        public const string Version = "Version";

        /// <summary>How often a save is tried when other writers keep changing the same rooms.</summary>
        public const int MaxSaveAttempts = 3;

        /// <summary>The id of the only AI settings row.</summary>
        public const int AiSettingsRowId = 1;

        /// <summary>The check that keeps the AI settings to that one row.</summary>
        public const string AiSettingsSingleRow = "ck_ai_settings_single_row";

        /// <summary>The longest stored URL.</summary>
        public const int UrlLength = 300;

        /// <summary>Table names, snake_case like the rest (Identity would name them "AspNetUsers").</summary>
        public static class Tables
        {
            /// <summary>Accounts.</summary>
            public const string Users = "users";
            /// <summary>Roles.</summary>
            public const string Roles = "roles";
            /// <summary>Users' claims.</summary>
            public const string UserClaims = "user_claims";
            /// <summary>External logins.</summary>
            public const string UserLogins = "user_logins";
            /// <summary>Users' roles.</summary>
            public const string UserRoles = "user_roles";
            /// <summary>Users' tokens.</summary>
            public const string UserTokens = "user_tokens";
            /// <summary>Roles' claims.</summary>
            public const string RoleClaims = "role_claims";
            /// <summary>A design's rooms.</summary>
            public const string DesignRooms = "design_rooms";

            /// <summary>The products users shared.</summary>
            public const string UploadedProducts = "uploaded_products";

            /// <summary>The one-row AI settings table.</summary>
            public const string AiSettings = "ai_settings";
        }
    }

    /// <summary>File storage defaults.</summary>
    public static class Storage
    {
        /// <summary>The S3 region; RustFS accepts any.</summary>
        public const string DefaultRegion = "us-east-1";

        /// <summary>The bucket.</summary>
        public const string DefaultBucket = "designapp";
    }

    /// <summary>Background jobs.</summary>
    public static class Workers
    {
        /// <summary>How often the unsaved-upload cleanup runs.</summary>
        public static readonly TimeSpan CleanupInterval = TimeSpan.FromHours(1);

        /// <summary>How long after startup the first cleanup waits, so the API is up first.</summary>
        public static readonly TimeSpan CleanupFirstRunDelay = TimeSpan.FromMinutes(1);
    }

    /// <summary>The messages the adapters show to users.</summary>
    public static class Messages
    {
        /// <summary>Claude says the photo isn't of a room.</summary>
        public const string NotARoom = "This doesn't look like a photo of a room. Upload a photo of a room's interior.";

        /// <summary>A file that isn't a readable photo.</summary>
        public const string UnsupportedPhoto = "This file isn't a photo we can read. Use a JPEG, PNG or WebP image.";

        /// <summary>An empty upload.</summary>
        public const string EmptyFile = "The file is empty.";

        /// <summary>A photo with too many pixels.</summary>
        public static readonly string TooManyPixels =
            $"This photo has too many pixels. Use one under {Application.Constants.Photos.MaxSourceMegapixels} megapixels.";

        /// <summary>A photo that is too small.</summary>
        /// <param name="minShortEdge">The fewest pixels the shorter side needs.</param>
        public static string PhotoTooSmall(int minShortEdge)
        {
            return $"This photo is too small. Use one at least {minShortEdge} pixels on each side.";
        }

        /// <summary>A photo that can't be decoded.</summary>
        public const string DamagedPhoto = "This photo is damaged and can't be read.";

        /// <summary>A stored AI setting that can't be used (logged when a run fails).</summary>
        /// <param name="field">The setting.</param>
        /// <param name="rule">The rule it breaks.</param>
        /// <returns>The message.</returns>
        public static string InvalidAiSetting(string field, string rule)
        {
            return $"The ai_settings value {field} {rule}.";
        }
    }
}
