namespace DesignApp.Api;

/// <summary>
/// The API layer's fixed values: routes, cookies, headers, limits and the texts it sends. Values of
/// the inner layers live in their own <c>Constants</c> classes.
/// </summary>
public static partial class Constants
{
    /// <summary>Endpoint paths and the URLs the responses link to.</summary>
    public static class Routes
    {
        /// <summary>The prefix of every endpoint.</summary>
        public const string Api = "/api";

        /// <summary>The status endpoint, under <see cref="Api"/>.</summary>
        public const string Status = "/status";

        /// <summary>The account group, under <see cref="Api"/>.</summary>
        public const string Account = "/account";

        /// <summary>The designs group, under <see cref="Api"/>.</summary>
        public const string Designs = "/designs";

        /// <summary>The floors group.</summary>
        public const string Floors = "/floors";

        /// <summary>A floor's rooms.</summary>
        public const string FloorRooms = "/{id:guid}/rooms";

        /// <summary>The rooms group, under <see cref="Api"/>.</summary>
        public const string Rooms = "/rooms";

        /// <summary>The AI availability endpoint, under <see cref="Api"/>.</summary>
        public const string Ai = "/ai";

        /// <summary>The root of a group.</summary>
        public const string Root = "/";

        /// <summary>Sign up, under <see cref="Account"/>.</summary>
        public const string SignUp = "/sign-up";

        /// <summary>Sign in, under <see cref="Account"/>.</summary>
        public const string SignIn = "/sign-in";

        /// <summary>Sign out, under <see cref="Account"/>.</summary>
        public const string SignOut = "/sign-out";

        /// <summary>The other ways to sign in, under <see cref="Account"/>.</summary>
        public const string AccountOptions = "/options";

        /// <summary>Sign in with Google, under <see cref="Account"/>.</summary>
        public const string GoogleSignIn = "/google";

        /// <summary>Asking for a password reset email, under <see cref="Account"/>.</summary>
        public const string ForgotPassword = "/forgot-password";

        /// <summary>Choosing a new password, under <see cref="Account"/>.</summary>
        public const string ResetPassword = "/reset-password";

        /// <summary>One item of a group, by its id.</summary>
        public const string ById = "/{id:guid}";

        /// <summary>The rooms of one design.</summary>
        public const string DesignRooms = "/{id:guid}/rooms";

        /// <summary>One room of one design.</summary>
        public const string DesignRoom = "/{id:guid}/rooms/{roomId:guid}";

        /// <summary>A room's photo.</summary>
        public const string RoomPhoto = "/{id:guid}/photo";

        /// <summary>A room's photos to choose from.</summary>
        public const string RoomTakes = "/{id:guid}/takes";

        /// <summary>One of a room's photos to choose from.</summary>
        public const string RoomTakePhoto = "/{id:guid}/takes/{takeId:guid}/photo";

        /// <summary>A change the AI makes to one of a room's photos.</summary>
        public const string RoomTakeChange = "/{id:guid}/takes/{takeId:guid}/change";
        /// <summary>A redesign of a room's photo.</summary>
        public const string RoomRedesign = "/{id:guid}/redesign";

        /// <summary>Writes or changes a photo's description.</summary>
        public const string RoomTakeNote = "/{id:guid}/takes/{takeId:guid}/note";

        /// <summary>Making one of a room's photos the room's photo.</summary>
        public const string RoomTakeChoice = "/{id:guid}/takes/{takeId:guid}/choose";

        /// <summary>One of a room's photos, to delete.</summary>
        public const string RoomTake = "/{id:guid}/takes/{takeId:guid}";

        /// <summary>Saving a room of a plan's photos into the plan's design.</summary>
        public const string RoomPlanDesign = "/{id:guid}/plan-design";

        /// <summary>Reads a room's photo into a new plan (relative to <see cref="Rooms"/>).</summary>
        public const string RoomPlan = "/{id:guid}/plan";

        /// <summary>The paint palettes, under <see cref="Api"/>.</summary>
        public const string Palettes = "/palettes";

        /// <summary>The room builder's common objects of a room type, under <see cref="Api"/>.</summary>
        public const string BuilderCatalog = "/builder/catalog/{roomType}";

        /// <summary>The rooms users build, under <see cref="Api"/>.</summary>
        public const string Plans = "/plans";

        /// <summary>The rooms holding a built room's photos.</summary>
        public const string PlanRooms = "/{id:guid}/rooms";

        /// <summary>Turning a description into an object for a built room.</summary>
        public const string PlanDescribe = "/{id:guid}/describe";

        /// <summary>Making a photo of a built room.</summary>
        public const string PlanGenerate = "/{id:guid}/generate";
        /// <summary>A plan's 360-degree photo, made as a new room.</summary>
        public const string PlanPanorama = "/{id:guid}/panorama";
        /// <summary>A room's 360-degree photo.</summary>
        public const string RoomPanorama = "/{id:guid}/panorama";
        /// <summary>A view of a room's 360-degree photo, saved as one of its photos.</summary>
        public const string RoomPanoramaViews = "/{id:guid}/panorama/views";

        /// <summary>The products users share from their photos, under <see cref="Api"/>.</summary>
        public const string Products = "/products";

        /// <summary>A product's cropped image.</summary>
        public const string ProductImage = "/{id:guid}/image";

        /// <summary>The AI's suggestion of a product's details from its photo.</summary>
        public const string ProductSuggest = "/suggest";

        /// <summary>The photo a product was marked on.</summary>
        public const string ProductSource = "/{id:guid}/source";

        /// <summary>The built-in library of ready-made designs.</summary>
        public const string Library = "/library";

        /// <summary>The blog: which posts a user has read.</summary>
        public const string Blog = "/blog";

        /// <summary>The list of the posts a user has read.</summary>
        public const string BlogReads = "/reads";

        /// <summary>One post's read mark, by its slug.</summary>
        public const string BlogRead = "/reads/{slug}";

        /// <summary>The likes and dislikes of the posts.</summary>
        public const string BlogVotes = "/votes";

        /// <summary>One post's vote, by its slug.</summary>
        public const string BlogVote = "/votes/{slug}";

        /// <summary>The public gallery of what users shared.</summary>
        public const string Gallery = "/gallery";

        /// <summary>One public design in the gallery.</summary>
        public const string GalleryDesign = "/designs/{id:guid}";

        /// <summary>One room with public photos in the gallery.</summary>
        public const string GalleryRoom = "/rooms/{id:guid}";

        /// <summary>Liking or disliking a public design.</summary>
        public const string GalleryDesignVote = "/designs/{id:guid}/vote";

        /// <summary>Liking or disliking a public room.</summary>
        public const string GalleryRoomVote = "/rooms/{id:guid}/vote";

        /// <summary>A visible room's own photo.</summary>
        public const string GalleryRoomPhoto = "/rooms/{id:guid}/photo";

        /// <summary>One of a visible room's photos.</summary>
        public const string GalleryTakePhoto = "/rooms/{id:guid}/takes/{takeId:guid}/photo";

        /// <summary>Making a design or a room public or private.</summary>
        public const string Public = "/{id:guid}/public";

        /// <summary>The URL of a gallery room's own photo.</summary>
        /// <param name="id">The room's id.</param>
        /// <param name="set">The room's photo set, which changes when its photo does.</param>
        public static string GalleryRoomPhotoUrl(Guid id, Guid? set)
        {
            return WithSet($"{Api}{Gallery}/rooms/{id}/photo", set);
        }

        /// <summary>The URL of one of a gallery room's photos.</summary>
        /// <param name="roomId">The room's id.</param>
        /// <param name="takeId">The photo's id.</param>
        public static string GalleryTakePhotoUrl(Guid roomId, Guid takeId)
        {
            return $"{Api}{Gallery}/rooms/{roomId}/takes/{takeId}/photo";
        }

        /// <summary>The photo of a library room's layout.</summary>
        public const string LibraryLayoutPhoto = "/{designId}/{roomId}/{layoutId}/photo";

        /// <summary>A design's cover: its first rooms in a grid, for lists.</summary>
        public const string LibraryDesignCover = "/{designId}/cover";

        /// <summary>A small copy of a layout's photo, for lists.</summary>
        public const string LibraryLayoutThumbnail = "/{designId}/{roomId}/{layoutId}/thumbnail";

        /// <summary>Reading one layout of a library room into a room plan of the visitor.</summary>
        public const string LibraryLayoutPlan = "/{designId}/{roomId}/{layoutId}/plan";

        /// <summary>The URL of the photo of a library room's layout.</summary>
        /// <param name="designId">The library design's id.</param>
        /// <param name="roomId">The room's id inside it.</param>
        /// <param name="layoutId">The layout's id inside the room.</param>
        /// <returns>The path of the photo.</returns>
        public static string LibraryLayoutPhotoUrl(string designId, string roomId, string layoutId)
        {
            return $"{Api}{Library}/{designId}/{roomId}/{layoutId}/photo";
        }

        /// <summary>The URL of a design's cover.</summary>
        /// <param name="designId">The library design's id.</param>
        /// <returns>The path of the cover.</returns>
        public static string LibraryDesignCoverUrl(string designId)
        {
            return $"{Api}{Library}/{designId}/cover";
        }

        /// <summary>The URL of a layout's thumbnail.</summary>
        /// <param name="designId">The library design's id.</param>
        /// <param name="roomId">The room's id inside it.</param>
        /// <param name="layoutId">The layout's id inside the room.</param>
        /// <returns>The path of the thumbnail.</returns>
        public static string LibraryLayoutThumbnailUrl(string designId, string roomId, string layoutId)
        {
            return $"{Api}{Library}/{designId}/{roomId}/{layoutId}/thumbnail";
        }

        /// <summary>The URL of a product's image.</summary>
        /// <param name="id">The product's id.</param>
        /// <returns>The path of the image.</returns>
        /// <param name="version">When the product was last changed: the address changes with it, so a new crop is not served from a browser's cache.</param>
        public static string ProductImageUrl(Guid id, DateTimeOffset version)
        {
            return $"{Api}{Products}/{id}/image?v={version.ToUnixTimeMilliseconds()}";
        }

        /// <summary>The URL of the photo a product was marked on.</summary>
        /// <param name="id">The product's id.</param>
        /// <param name="version">When the product was last changed (see <see cref="ProductImageUrl"/>).</param>
        /// <param name="kept">Whether the photo was kept; a product shared before that has only its crop.</param>
        /// <returns>The path of the photo, or of the crop when the photo was not kept.</returns>
        public static string ProductSourceUrl(Guid id, DateTimeOffset version, bool kept)
        {
            return kept ? $"{Api}{Products}/{id}/source?v={version.ToUnixTimeMilliseconds()}" : ProductImageUrl(id, version);
        }

        /// <summary>The URL of a design.</summary>
        /// <param name="id">The design's id.</param>
        /// <returns>The path of the design.</returns>
        public static string DesignUrl(Guid id)
        {
            return $"{Api}{Designs}/{id}";
        }

        /// <summary>The URL of a floor.</summary>
        /// <param name="id">The floor's id.</param>
        /// <returns>The path of the floor.</returns>
        public static string FloorUrl(Guid id)
        {
            return $"{Api}{Floors}/{id}";
        }

        /// <summary>The URL of a room.</summary>
        /// <param name="id">The room's id.</param>
        /// <returns>The path of the room.</returns>
        public static string RoomUrl(Guid id)
        {
            return $"{Api}{Rooms}/{id}";
        }

        /// <summary>The URL of a built room.</summary>
        /// <param name="id">The plan's id.</param>
        /// <returns>The path of the plan.</returns>
        public static string PlanUrl(Guid id)
        {
            return $"{Api}{Plans}/{id}";
        }

        /// <summary>
        /// The URL of a room's photo. A room with photos to choose from names its photo set in it: choosing a photo
        /// gives the room a new photo under the same path, which browsers keep for good.
        /// </summary>
        /// <param name="id">The room's id.</param>
        /// <param name="set">The room's photo set (<c>Room.PhotoSetId</c>), if it has photos to choose from.</param>
        /// <returns>The path of the photo.</returns>
        public static string RoomPhotoUrl(Guid id, Guid? set = null)
        {
            return WithSet($"{RoomUrl(id)}/photo", set);
        }

        /// <summary>The URL of a room's 360-degree photo.</summary>
        /// <param name="id">The room's id.</param>
        public static string RoomPanoramaUrl(Guid id)
        {
            return $"{RoomUrl(id)}/panorama";
        }

        /// <summary>The URL of one of a room's photos to choose from.</summary>
        /// <param name="roomId">The room's id.</param>
        /// <param name="takeId">The photo's id.</param>
        /// <returns>The path of the photo.</returns>
        public static string TakePhotoUrl(Guid roomId, Guid takeId)
        {
            return $"{RoomUrl(roomId)}/takes/{takeId}/photo";
        }

        /// <summary>A path with the room's photo set named in it, when it has one (see <see cref="RoomPhotoUrl"/>).</summary>
        /// <param name="path">The path.</param>
        /// <param name="set">The photo set, if any.</param>
        private static string WithSet(string path, Guid? set)
        {
            return set is Guid id ? $"{path}?{PhotoSetQuery}={id}" : path;
        }

        /// <summary>The query parameter that names a room's photo set in its file paths.</summary>
        public const string PhotoSetQuery = "set";

    }

    /// <summary>The cookies the API sets.</summary>
    public static class Cookies
    {
        /// <summary>The sign-in cookie.</summary>
        public const string Session = "designapp.session";

        /// <summary>How long the sign-in cookie lasts without use.</summary>
        public static readonly TimeSpan SessionLifetime = TimeSpan.FromDays(30);

        /// <summary>The cookie that holds a guest's id.</summary>
        public const string Guest = "designapp.guest";

        /// <summary>How long the guest cookie lasts.</summary>
        public static readonly TimeSpan GuestLifetime = TimeSpan.FromDays(365);

        /// <summary>The request item that holds a guest id issued during this request.</summary>
        public const string GuestIssuedItem = "designapp.guest.issued";

        /// <summary>The path both cookies apply to.</summary>
        public const string Path = "/";
    }

    /// <summary>Account rules.</summary>
    public static class Accounts
    {
        /// <summary>The shortest password allowed.</summary>
        public const int MinPasswordLength = 8;

        /// <summary>Wrong passwords in a row that lock an account.</summary>
        public const int MaxFailedAttempts = 5;

        /// <summary>How long a locked account stays locked.</summary>
        public static readonly TimeSpan LockoutTime = TimeSpan.FromMinutes(5);

        /// <summary>How long an emailed password reset link works.</summary>
        public static readonly TimeSpan ResetLinkLifetime = TimeSpan.FromHours(1);

        /// <summary>How long after a reset email before the same account gets another.</summary>
        public static readonly TimeSpan ResetEmailCooldown = TimeSpan.FromMinutes(1);

        /// <summary>The web app's page for choosing a new password.</summary>
        public const string ResetPage = "/reset-password";

        /// <summary>The name Google sign-ins are stored under.</summary>
        public const string Google = "Google";

        /// <summary>The Identity error codes the API words itself.</summary>
        public static class ErrorCodes
        {
            /// <summary>The user name is taken.</summary>
            public const string DuplicateUserName = "DuplicateUserName";

            /// <summary>The email is taken.</summary>
            public const string DuplicateEmail = "DuplicateEmail";

            /// <summary>The email isn't valid.</summary>
            public const string InvalidEmail = "InvalidEmail";

            /// <summary>The user name isn't valid.</summary>
            public const string InvalidUserName = "InvalidUserName";

            /// <summary>The password is too short.</summary>
            public const string PasswordTooShort = "PasswordTooShort";

            /// <summary>A reset link that is wrong, used or too old.</summary>
            public const string InvalidToken = "InvalidToken";
        }
    }

    /// <summary>Rate limits per IP address.</summary>
    public static class RateLimits
    {
        /// <summary>The setting that turns the limits off (false in development, so test runs aren't rejected).</summary>
        public const string EnabledKey = "RateLimits:Enabled";

        /// <summary>The policy for photo uploads.</summary>
        public const string UploadsPolicy = "uploads";

        /// <summary>The policy for sign-up and sign-in.</summary>
        public const string AccountsPolicy = "accounts";

        /// <summary>The policy for password reset emails.</summary>
        public const string EmailsPolicy = "emails";

        /// <summary>The setting for reset emails per hour per address.</summary>
        public const string EmailsPerHourKey = "RateLimits:EmailsPerHour";

        /// <summary>Reset emails per hour per address when not configured.</summary>
        public const int DefaultEmailsPerHour = 5;

        /// <summary>The window of the email limit.</summary>
        public static readonly TimeSpan EmailsWindow = TimeSpan.FromHours(1);

        /// <summary>The policy for every call that is a paid AI call with the real AI (photos, 360° views, object removal, descriptions).</summary>
        public const string PaidAiPolicy = "paid-ai";

        /// <summary>The configuration key for paid AI calls per hour per address.</summary>
        public const string PaidAiPerHourKey = "RateLimits:PaidAiPerHour";

        /// <summary>Paid AI calls per hour per address when not configured.</summary>
        public const int DefaultPaidAiPerHour = 30;

        /// <summary>The paid AI calls' window.</summary>
        public static readonly TimeSpan PaidAiWindow = TimeSpan.FromHours(1);

        /// <summary>The setting for uploads per hour.</summary>
        public const string UploadsPerHourKey = "RateLimits:UploadsPerHour";

        /// <summary>Uploads per hour when the setting is missing.</summary>
        public const int DefaultUploadsPerHour = 30;

        /// <summary>The window of the uploads limit.</summary>
        public static readonly TimeSpan UploadsWindow = TimeSpan.FromHours(1);

        /// <summary>The setting for account attempts per 10 minutes.</summary>
        public const string AccountAttemptsKey = "RateLimits:AccountAttemptsPer10Minutes";

        /// <summary>Account attempts per window when the setting is missing.</summary>
        public const int DefaultAccountAttempts = 20;

        /// <summary>The window of the account limit.</summary>
        public static readonly TimeSpan AccountsWindow = TimeSpan.FromMinutes(10);

        /// <summary>The partition of requests without a known address.</summary>
        public const string UnknownAddress = "unknown";
    }

    /// <summary>HTTP details.</summary>
    public static class Http
    {
        /// <summary>Media type for a transparent product preview.</summary>
        public const string Png = "image/png";
        /// <summary>The status of a request the client abandoned (nginx's convention).</summary>
        public const int ClientClosedRequest = 499;

        /// <summary>Room for the multipart framing around an upload's photo.</summary>
        public const long UploadFramingBytes = 1024 * 1024;

        /// <summary>The cache header of files that never change.</summary>
        public const string ImmutableCache = "private, max-age=31536000, immutable";

        /// <summary>The cache header of library photos and palettes: the same for everyone, and changed only by a new release.</summary>
        public const string LibraryCache = "public, max-age=86400";

        /// <summary>
        /// The cache header of the room builder's catalog: checked with the server every time (it is small), so a new
        /// release's objects show at once instead of a day later.
        /// </summary>
        public const string CatalogCache = "no-cache";

        /// <summary>The content type of a library export.</summary>
        public const string Zip = "application/zip";

        /// <summary>The form field of each of an automatic 360-degree photo's views.</summary>
        public const string PanoramaFacesField = "faces";

        /// <summary>The Origin header.</summary>
        public const string Origin = "Origin";

        /// <summary>The Location header.</summary>
        public const string Location = "Location";

        /// <summary>The CORS policy for the web app.</summary>
        public const string WebCorsPolicy = "web";

        /// <summary>The setting for the web app's address, used in emailed links.</summary>
        public const string WebPublicUrlKey = "Web:PublicUrl";

        /// <summary>The setting that lists the web app's origins.</summary>
        public const string WebOriginsKey = "Cors:WebOrigins";
    }

    /// <summary>OpenAPI and endpoint grouping.</summary>
    public static class OpenApi
    {
        /// <summary>The API's name.</summary>
        public const string Title = "DesignApp API";

        /// <summary>The account endpoints' tag.</summary>
        public const string AccountTag = "Account";

        /// <summary>The floor endpoints' tag.</summary>
        public const string FloorsTag = "Floors";

        /// <summary>The design endpoints' tag.</summary>
        public const string DesignsTag = "Designs";

        /// <summary>The room endpoints' tag.</summary>
        public const string RoomsTag = "Rooms";

        /// <summary>The palette endpoint's tag.</summary>
        public const string PalettesTag = "Palettes";

        /// <summary>The room builder endpoints' tag.</summary>
        public const string PlansTag = "Room builder";

        /// <summary>The shared products' tag.</summary>
        public const string ProductsTag = "Products";

        /// <summary>The library endpoints' tag.</summary>
        public const string LibraryTag = "Library";

        /// <summary>The blog endpoints' tag.</summary>
        public const string BlogTag = "Blog";

        /// <summary>The gallery endpoints' tag.</summary>
        public const string GalleryTag = "Gallery";

    }

    /// <summary>Titles of problem responses.</summary>
    public static class Titles
    {
        /// <summary>A request the domain or the framework rejected.</summary>
        public const string InvalidRequest = "Invalid request";

        /// <summary>A floor couldn't be made or changed.</summary>
        public const string FloorRefused = "Can't change the floor";

        /// <summary>A product couldn't be shared.</summary>
        public const string ProductFailed = "Can't share the product";

        /// <summary>An object couldn't be made from a description.</summary>
        public const string DescribeFailed = "Can't make the object";

        /// <summary>The title when a photo couldn't be read into a plan.</summary>
        public const string PhotoPlanFailed = "Can't build the room from this photo";
        /// <summary>A room built for a design that isn't the user's, or is full.</summary>
        public const string PlanDesignRefused = "Can't add a room to this design";

        /// <summary>A photo of a built room couldn't be made.</summary>
        public const string GenerateFailed = "Can't make the photo";
        /// <summary>Title of a 360-degree view that can't be saved.</summary>
        public const string PanoramaViewFailed = "Can't save this view";

        /// <summary>A photo couldn't be changed.</summary>
        public const string ChangeFailed = "Can't change the photo";
        /// <summary>A redesign that couldn't be made.</summary>
        public const string RedesignFailed = "Can't redesign the photo";

        /// <summary>Two changes to the same thing arrived at the same time.</summary>
        public const string Conflict = "Changed at the same time";

        /// <summary>A photo couldn't be made the room's.</summary>
        public const string ChooseFailed = "Can't use this photo";

        /// <summary>A photo couldn't be deleted.</summary>
        public const string DeleteTakeFailed = "Can't delete the photo";

        /// <summary>A room couldn't be saved into its plan's design.</summary>
        public const string PlanDesignFailed = "Can't save to the design";

        /// <summary>Sign-up failed.</summary>
        public const string SignUpFailed = "Couldn't sign up";

        /// <summary>Sign-in failed.</summary>
        public const string SignInFailed = "Couldn't sign in";

        /// <summary>A password reset failed.</summary>
        public const string ResetFailed = "Couldn't reset the password";

        /// <summary>An unknown AI was chosen.</summary>
        public const string InvalidAi = "Invalid AI";

        /// <summary>The chosen AI isn't allowed here.</summary>
        public const string AiNotAvailable = "AI not available";

        /// <summary>The photo is over the size limit.</summary>
        public const string PhotoTooLarge = "Photo too large";

        /// <summary>The photo couldn't be used.</summary>
        public const string InvalidPhoto = "Invalid photo";

    }

    /// <summary>Texts the API sends to people.</summary>
    public static class Messages
    {
        /// <summary>A change that met another change to the same thing made at the same time (another tab, say).</summary>
        public const string ChangedMeanwhile = "This was changed somewhere else at the same time. Reload the page and try again.";

        /// <summary>Sent when the API is started without the AppHost.</summary>
        public const string NeedsAppHost =
            "DesignApp.Api can't run on its own: it needs the database and storage that DesignApp.AppHost starts. " +
            "Run DesignApp.AppHost instead (in Visual Studio: right-click DesignApp.AppHost > Set as Startup Project, then F5).";

        /// <summary>The email or the password is wrong.</summary>
        public const string WrongCredentials = "Wrong email or password.";

        /// <summary>The account is locked.</summary>
        public const string LockedOut = "Too many wrong passwords. Try again in a few minutes.";

        /// <summary>No email was given.</summary>
        public const string EnterEmail = "Enter your email.";

        /// <summary>No password was given.</summary>
        public const string EnterPassword = "Enter your password.";

        /// <summary>The email is taken.</summary>
        public const string EmailTaken = "An account with this email already exists. Sign in instead.";

        /// <summary>The email isn't valid.</summary>
        public const string InvalidEmail = "Enter a valid email address.";

        /// <summary>The password is too short.</summary>
        public static readonly string PasswordTooShort = $"Use a password of at least {Accounts.MinPasswordLength} characters.";

        /// <summary>A reset link that is wrong, used or too old.</summary>
        public const string ResetLinkInvalid = "This link doesn't work anymore. Ask for a new one.";

        /// <summary>Google's token couldn't be accepted.</summary>
        public const string GoogleFailed = "Google sign-in didn't work. Try again.";

        /// <summary>The email has an account and Google can't vouch for who has the mailbox.</summary>
        public const string GoogleUsePassword = "This email already has an account. Sign in with its password, or use \"Forgot password?\".";

        /// <summary>The subject of the password reset email.</summary>
        public const string ResetSubject = "Reset your DesignApp password";

        /// <summary>The reset email's heading.</summary>
        public const string ResetHeading = "Reset your password";

        /// <summary>The reset email's greeting.</summary>
        public const string ResetGreeting = "Hello,";

        /// <summary>The reset email's button.</summary>
        public const string ResetButton = "Choose a new password";

        /// <summary>What to do when the button doesn't work.</summary>
        public const string ResetCopyLink = "If the button doesn't work, copy this link into your browser:";

        /// <summary>For someone who didn't ask.</summary>
        public const string ResetNotYou = "Didn't ask for this? You can safely ignore this email. Your password won't change.";

        /// <summary>The reset email's signature.</summary>
        public const string ResetSignature = "The DesignApp team";

        /// <summary>The reset email's footer.</summary>
        public const string ResetFooter = "DesignApp, the AI room styler. This is an automated message.";

        /// <summary>How long the reset link works.</summary>
        public static readonly string ResetExpiry = $"For your security, this link works once and expires in {Accounts.ResetLinkLifetime.TotalMinutes} minutes.";

        /// <summary>Why the email was sent.</summary>
        /// <param name="email">The account's email.</param>
        /// <returns>The sentence.</returns>
        public static string ResetReason(string email)
        {
            return $"We received a request to reset the password of the DesignApp account for {email}.";
        }

        /// <summary>The real AI was chosen but has no keys.</summary>
        public const string RealAiNotSetUp = "The real AI isn't set up yet: add the Anthropic and fal.ai keys to the API's user secrets.";

        /// <summary>The hub was asked for a room the caller can't see.</summary>
        public const string RoomNotFound = "We couldn't find that room.";

        /// <summary>The photo is over the size limit.</summary>
        public static readonly string PhotoTooLarge = $"Photos can be up to {Application.Constants.Photos.MaxUploadMegabytes} MB.";

        /// <summary>An unknown AI was chosen.</summary>
        /// <param name="ai">What was sent.</param>
        /// <returns>The message.</returns>
        public static string UnknownAi(string ai)
        {
            return $"Unknown AI \"{ai}\". Use Fake or Real.";
        }

        /// <summary>The server uses one AI only.</summary>
        /// <param name="only">The AI it uses.</param>
        /// <returns>The message.</returns>
        public static string OnlyAi(string only)
        {
            return $"This server only uses the {only.ToLowerInvariant()} AI.";
        }

    }
}
