namespace DesignApp.Infrastructure;

/// <summary>
/// Every fixed value of the adapters in one place: configuration keys and defaults, the AI
/// services' wire names and tuning, image processing, the database mapping, background jobs and
/// the messages shown to users.
/// </summary>
public static partial class Constants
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
        /// <summary>The Postgres extension behind the text search indexes.</summary>
        public const string TrigramExtension = "pg_trgm";

        /// <summary>The index method of a trigram index.</summary>
        public const string TrigramMethod = "gin";

        /// <summary>The operator class of a trigram index, which serves <c>ILIKE '%text%'</c>.</summary>
        public const string TrigramOperators = "gin_trgm_ops";

        /// <summary>The longest photo palette: four colors, comma-separated.</summary>
        public const int PaletteLength = 4 * (Domain.Constants.Colors.Length + 1) - 1;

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

            /// <summary>Floors of rooms.</summary>
            public const string Floors = "floors";

            /// <summary>Where each room is on its floor.</summary>
            public const string FloorRooms = "floor_rooms";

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
