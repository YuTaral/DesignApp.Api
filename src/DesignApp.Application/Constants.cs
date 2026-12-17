using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.Application;

/// <summary>
/// Every fixed value of the use cases in one place: the limits of photos, the analysis and brush
/// strokes, how long unsaved uploads are kept, storage keys, and the messages shown to users.
/// </summary>
public static partial class Constants
{
    /// <summary>Limits for the AI reading a room photo into a plan.</summary>
    public static class Analysis
    {
        /// <summary>
        /// The AI works on a copy of the photo scaled to this long edge. More pixels cost more and are
        /// slower to send without reading the room any better.
        /// </summary>
        public const int MaxLongEdge = 2048;
    }

    /// <summary>Limits of the room builder.</summary>
    public static partial class Builder
    {
        /// <summary>The longest description of an object the AI turns into one.</summary>
        public const int MaxDescriptionLength = 300;

        /// <summary>The largest 3D view the browser may send for a photo.</summary>
        public const int MaxGuideBytes = 10 * 1024 * 1024;

        /// <summary>The largest object masks the browser may send with a photo's 3D view.</summary>
        public const int MaxMasksBytes = 10 * 1024 * 1024;

        /// <summary>The shapes whose color in a photo is left as the image model made it: windows and doors aren't furniture.</summary>
        public static readonly IReadOnlySet<ItemShape> UncorrectedShapes = new HashSet<ItemShape> { ItemShape.Window, ItemShape.Door };

        /// <summary>
        /// The room's surfaces in the object masks the browser draws for a photo (<c>MASK_ID</c> in DesignApp.Web's
        /// <c>scene-3d.ts</c>, which must match); an object's id is 1 + its position in the plan, and 0 is nothing.
        /// </summary>
        public static class MaskIds
        {
            /// <summary>The floor, with its areas in other materials.</summary>
            public const int Floor = 250;

            /// <summary>The walls, with their areas in other finishes.</summary>
            public const int Wall = 251;

            /// <summary>The ceiling.</summary>
            public const int Ceiling = 252;
        }

        /// <summary>The longest extra instructions the user may add for the photo.</summary>
        public const int MaxInstructionsLength = 500;

        /// <summary>The start of an object's id in the layout sent to the image model ("object1", "object2"...).</summary>
        public const string BoxLabel = "object";

        /// <summary>
        /// The 3D view's camera, as the browser draws it (<c>scene-3d.ts</c> and <c>BUILDER.scene</c> in DesignApp.Web,
        /// which must match): the photo prompt describes only what this camera sees. Lengths in centimetres.
        /// </summary>
        public static class Camera
        {
            /// <summary>The camera's height above the floor.</summary>
            public const double EyeHeight = 145;
            /// <summary>The least room left between the camera and the ceiling.</summary>
            public const double CeilingGap = 30;
            /// <summary>How far in front of the near wall the camera stands.</summary>
            public const double Inset = 5;
            /// <summary>
            /// How near the camera an object can stand and still be in the photo: one nearer (a sideboard against the wall
            /// the camera stands by) is left out, as a photographer would stand clear of it, rather than filling the picture.
            /// The browser leaves it out of the 3D view the same way (BUILDER.scene.cameraClearance).
            /// </summary>
            public const double Clearance = 30;
            /// <summary>The least distance to the far wall used to fit the lens.</summary>
            public const double MinFitDistance = 50;
            /// <summary>
            /// Where the lens is fitted: the room's whole width shows from this share of the way to the far wall, so the
            /// side walls and what stands by them are in the picture (fitting only the far wall left them out).
            /// </summary>
            public const double FitDepthShare = 0.5;
            /// <summary>The most the level middle camera backs away, as a share of its initial distance.</summary>
            public const double MiddlePullback = 0.35;
            /// <summary>The share of the open wall that the projected picture may use.</summary>
            public const double OpeningFit = 0.9;
            /// <summary>The narrowest horizontal view, in degrees.</summary>
            public const double MinFov = 80;
            /// <summary>The widest horizontal view, in degrees (a real-estate photographer's widest lens).</summary>
            public const double MaxFov = 100;
            /// <summary>How much taller the frame the picture is cut from is (its lower part is shown).</summary>
            public const double LensShift = 0.28;
            /// <summary>The picture's width over its height.</summary>
            public const double Aspect = 4.0 / 3.0;
            /// <summary>How many points are checked along each side of an object, to tell whether the camera sees it.</summary>
            public const int Samples = 5;
            /// <summary>
            /// The least share of a floor object's points the picture must show for the prompt to name it. Named for a corner
            /// of its box alone, which its rounded shape didn't reach, a toilet beside the camera was painted across the room.
            /// </summary>
            public const double LeastShown = 0.1;
            /// <summary>
            /// The horizontal view from a near corner, in degrees: turned by <see cref="CornerTurn"/>, it reaches from the
            /// side wall the camera stands by to the near wall, so the whole room ahead is in the picture.
            /// </summary>
            public const double CornerFov = 90;
            /// <summary>How far a corner camera is turned from looking straight at the wall in view, in degrees (towards the room).</summary>
            public const double CornerTurn = 45;
            /// <summary>The fitted corner view's turn in degrees, also its horizontal half-angle.</summary>
            public const double FittedCornerTurn = 36;
            /// <summary>The maximum travel behind the open rear wall as a share of the initial distance.</summary>
            public const double CornerPullback = 0.2;
        }

        /// <summary>
        /// The design rules a new room's starting layout follows (see <c>Helpers/StarterLayout</c>), in centimetres unless
        /// said otherwise.
        /// </summary>
        public static class Layout
        {
            /// <summary>How near its wall, in cm, a cabinet, sofa or bed read from a photo is pushed against it.</summary>
            public const double SnapReach = 40;
            /// <summary>How far, in cm, an object read from a photo is moved to clear what it overlaps before it is left out.</summary>
            public const double NudgeReach = 120;
            /// <summary>The side, in cm, of the floor kept clear where the camera of a photo read into a plan stands.</summary>
            public const double CameraClearance = 80;
            /// <summary>The worktop a new kitchen's units start with: white quartz.</summary>
            public const string WorktopMaterial = "quartz";
            /// <summary>What a kitchen worktop can be made of (the web's WORKTOP.materials).</summary>
            public static readonly string[] WorktopMaterials =
                ["quartz", "Carrara marble", "Calacatta marble", "bold-veined marble", "granite", "soapstone", "terrazzo", "oak", "walnut", "laminate", "concrete", "stainless steel"];
            /// <summary>The catalog's ceiling light for each kind of light read from a photo.</summary>
            public static readonly IReadOnlyDictionary<CeilingLight, string> CeilingLightKeys = new Dictionary<CeilingLight, string>
            {
                [CeilingLight.Pendant] = "pendant-light",
                [CeilingLight.Spotlights] = "spotlights",
                [CeilingLight.Chandelier] = "chandelier",
                [CeilingLight.FlushLight] = "ceiling-lamp",
                [CeilingLight.TrackLights] = "track-light",
            };
            /// <summary>The word in a kitchen island's name, which a new kitchen hangs its pendants over.</summary>
            public const string IslandWord = "island";
            /// <summary>How far in from the walls, in cm, a new kitchen's or bathroom's spotlights start.</summary>
            public const double SpotInset = 70;
            /// <summary>How low, in cm above the floor, a ceiling light read from a photo or in a new room may reach at most.</summary>
            public const double LightClearance = 180;
            /// <summary>The color a new kitchen's worktop and upstand start in.</summary>
            public const string WorktopColor = "#F2F0EB";
            /// <summary>The color a new room's curtains and blinds start in: a warm white.</summary>
            public const string CoveringColor = "#F4F1EA";
            /// <summary>The fabric a new room's sheer curtains start in.</summary>
            public const string SheerFabric = "linen";
            /// <summary>The fabric a new kitchen's or bathroom's roller blind starts in.</summary>
            public const string BlindFabric = "fabric";
            /// <summary>The least room left between something hung on a wall and the ceiling, in centimetres.</summary>
            public const double CeilingGap = 10;
            /// <summary>The color of the wall behind a furnished bedroom's bed: soft chalk white.</summary>
            public const string BedroomAccent = "#E7E5E1";
            /// <summary>The color of the wall beside a furnished kids' room's bed: a muted blue-grey.</summary>
            public const string KidsAccent = "#91A6B4";
            /// <summary>A walk-in closet's walkway between its wardrobes, narrower than a room's.</summary>
            public const double ClosetAisle = 80;
            /// <summary>A window's height above the floor in a living room, bedroom, dining room, office or kids' room.</summary>
            public const double Sill = 90;
            /// <summary>A window's height above the floor over a worktop or bath: a kitchen, bathroom or laundry.</summary>
            public const double WetSill = 110;
            /// <summary>The usual daylight rule: window glass of a tenth of the floor area.</summary>
            public const double GlassShare = 0.10;
            /// <summary>A bathroom's glass share, smaller for privacy.</summary>
            public const double BathroomGlassShare = 0.06;
            /// <summary>A window's usual height.</summary>
            public const double WindowHeight = 140;
            /// <summary>The wall kept above a window, up to the ceiling.</summary>
            public const double WindowHead = 30;
            /// <summary>The widest single window.</summary>
            public const double MaxWindowWidth = 160;
            /// <summary>The narrowest window.</summary>
            public const double MinWindowWidth = 60;
            /// <summary>The wall kept between windows and at the corners.</summary>
            public const double WindowGap = 40;
            /// <summary>How far the door is from the front corner.</summary>
            public const double DoorMargin = 15;
            /// <summary>A main walkway's width.</summary>
            public const double Walkway = 90;
            /// <summary>The space kept at the ends of a sofa or a run of furniture.</summary>
            public const double SideGap = 30;
            /// <summary>From a sofa's front to its coffee table.</summary>
            public const double SofaToTable = 45;
            /// <summary>The space beside a bed.</summary>
            public const double BedSide = 60;
            /// <summary>A kitchen aisle between the worktop and the island.</summary>
            public const double KitchenAisle = 110;
            /// <summary>Clearance from the island edge to the nearest stool edge, in centimetres.</summary>
            public const double StoolGap = 5;
            /// <summary>Automatic bedroom footprints, in centimetres.</summary>
            public const double BedLength = 200;
            /// <summary>Double bed width in centimetres.</summary>
            public const double DoubleWidth = 160;
            /// <summary>Compact bed width in centimetres.</summary>
            public const double CompactWidth = 120;
            /// <summary>Single bed width in centimetres.</summary>
            public const double SingleWidth = 90;
            /// <summary>Width of the perpendicular sofa in a two-sofa lounge.</summary>
            public const double ReturnSofaWidth = 185;
            /// <summary>The space behind a dining chair, to pull it out and walk past.</summary>
            public const double BehindChair = 45;
            /// <summary>The table edge each seat takes.</summary>
            public const double PlaceWidth = 60;
            /// <summary>The shortest run of cabinets worth placing.</summary>
            public const double MinRun = 40;
            /// <summary>The smallest rug side worth placing.</summary>
            public const double MinRug = 60;
            /// <summary>How far an object is moved at a time when its place along a wall is taken.</summary>
            public const double Step = 10;
            /// <summary>How near a wall an object must be to count as standing against it.</summary>
            public const double WallTouch = 5;
        }

        /// <summary>
        /// Named colors the photo prompt calls a color by (the nearest one, with its code): image models follow words far
        /// better than codes.
        /// </summary>
        public static readonly (string Name, string Hex)[] ColorNames =
        [
            ("white", "#FFFFFF"), ("off-white", "#F4F1EA"), ("cream", "#EFE6CF"), ("beige", "#D8C3A5"), ("sand", "#C9B48F"),
            ("light grey", "#C8C8C8"), ("grey", "#8A8A8A"), ("warm grey", "#8A8580"), ("charcoal", "#3A3A3A"), ("black", "#1E1E1E"),
            ("light oak", "#C9A27E"), ("oak", "#B8864B"), ("walnut", "#6B4A2E"), ("dark brown", "#4A3424"), ("tan", "#B89B7A"),
            ("terracotta", "#B5543C"), ("brick red", "#8C3B2E"), ("red", "#C0392B"), ("pink", "#E8B4B8"), ("blush", "#E9CFC7"),
            ("mustard", "#D9A93A"), ("yellow", "#F2D46B"), ("sage green", "#A8B89A"), ("olive", "#7D8B6A"), ("forest green", "#4F6B3A"),
            ("green", "#5B9A5B"), ("teal", "#3E7C7B"), ("light blue", "#9DB4C0"), ("blue", "#4A78A8"), ("slate blue", "#4A6274"),
            ("navy", "#2E4057"), ("lavender", "#B8A9C9"), ("plum", "#6E5A7E"), ("burgundy", "#6B2E2E"), ("dark green", "#3F4F3F"),
            ("dusty pink", "#D9B8B0"),
        ];

        /// <summary>
        /// A room type's name in the prompt (after "a"), where its enum name in words doesn't say it well; the others are
        /// their enum names in words ("living room").
        /// </summary>
        public static readonly IReadOnlyDictionary<RoomType, string> RoomWords = new Dictionary<RoomType, string>
        {
            [RoomType.Laundry] = "laundry room",
            [RoomType.WalkInCloset] = "walk-in closet",
        };

        /// <summary>A new design's name for a room type, where its words (see <see cref="RoomWords"/>) are too long for one.</summary>
        public static readonly IReadOnlyDictionary<RoomType, string> DesignNames = new Dictionary<RoomType, string>
        {
        };
    }

    /// <summary>
    /// A room's 360-degree photo: one equirectangular picture from one spot, whose views are cut out of it, so every
    /// view of the room shows exactly the same objects and decorations.
    /// </summary>
    public static class Panoramas
    {
        /// <summary>The photo's width, twice its height: 4K, sharp enough for 1024-pixel views.</summary>
        public const int Width = 4096;

        /// <summary>The photo's height.</summary>
        public const int Height = 2048;

        /// <summary>The largest 360-degree view the browser may send (a 4096 x 2048 PNG).</summary>
        public const int MaxGuideBytes = 32 * 1024 * 1024;

        /// <summary>
        /// The lens of each of the automatic 360-degree photo's views across its height, in degrees. The views are tall, so
        /// they reach up the walls and down the floor; across, each sees about 98 degrees, so neighbours overlap a little
        /// and are blended where they meet.
        /// </summary>
        public const double FaceFov = 120;

        /// <summary>The width of each of those views, in pixels.</summary>
        public const int FaceWidth = 1024;

        /// <summary>Their height, in pixels.</summary>
        public const int FaceHeight = 1536;

        /// <summary>The largest view file the browser may send for them.</summary>
        public const int MaxFaceBytes = 8 * 1024 * 1024;

        /// <summary>How many of those views the image model makes at once.</summary>
        public const int FaceConcurrency = 3;

        /// <summary>
        /// The automatic 360-degree photo's views, all level, in the browser's <c>CUBE_FACES</c> order: right, left, behind
        /// and ahead. Each is an ordinary photo; they are joined into the 360-degree photo, and the bits of ceiling and floor
        /// none of them reaches are filled from the colors at their edges (the image model drew the room from above when
        /// asked to look straight up or down).
        /// </summary>
        public static readonly IReadOnlyList<Objects.PanoramaView> Faces =
            [new(90, 0, FaceFov), new(-90, 0, FaceFov), new(180, 0, FaceFov), new(0, 0, FaceFov)];

        /// <summary>The width of a view cut from the photo.</summary>
        public const int ViewWidth = 1024;

        /// <summary>The height of a view cut from the photo.</summary>
        public const int ViewHeight = 768;

        /// <summary>The tilt of the first view, the room's photo: a little down, as a photographer holds the camera.</summary>
        public const double FrontPitch = -8;

        /// <summary>The lens of the first view, across its height, in degrees.</summary>
        public const double FrontFov = 60;

        /// <summary>The narrowest lens a saved view may have, across its height.</summary>
        public const double MinFov = 23;

        /// <summary>The widest lens a saved view may have.</summary>
        public const double MaxFov = 90;

        /// <summary>The furthest a saved view may turn either way from the photo's middle, before its own width.</summary>
        public const double MaxYaw = 180;

        /// <summary>How many degrees a view's edge keeps from the seam behind, where the photo's ends meet.</summary>
        public const double SeamMargin = 4;

        /// <summary>The furthest a saved view may tilt up or down (a wide lens tilts less; see PanoramaView.MaxTilt).</summary>
        public const double MaxPitch = 80;

        /// <summary>Straight up (and down), in degrees of tilt: where every point of the 360-degree photo's seam meets.</summary>
        public const double StraightUp = 90;

        /// <summary>
        /// How far past its limits a saved view may still be, in degrees: the browser works out the same limits, with
        /// its own rounding, and a view right at them must be accepted.
        /// </summary>
        public const double Rounding = 0.01;

        /// <summary>The note of the first view.</summary>
        public const string FrontNote = "360° view, straight ahead";

        /// <summary>The note of a saved view: which way it looks from the photo's middle.</summary>
        /// <param name="yaw">The turn, in degrees; right is positive.</param>
        public static string ViewNote(double yaw)
        {
            var turn = (int)Math.Round(yaw);

            return turn == 0 ? FrontNote : $"360° view, {Math.Abs(turn)}° {(turn > 0 ? "right" : "left")}";
        }

        /// <summary>The wording of the 360-degree photo's prompt (see <c>Helpers/PanoramaPrompt</c>).</summary>
        public static class Prompt
        {
            /// <summary>What to make: the same projection, every wall and object where the render has it.</summary>
            /// <param name="room">The room type in words.</param>
            public static string Intro(string room)
            {
                return $"Turn this 360-degree equirectangular panorama, a simple 3D render of a {room} seen from where a person " +
                    "stands in the room at eye height, into a realistic 360-degree equirectangular panoramic photograph of the same " +
                    "interior. Keep the equirectangular projection exactly as in the render: the full 360-degree horizontal sweep " +
                    "and 180-degree vertical sweep, the ceiling stretched across the top and the floor across the bottom, every wall " +
                    "and corner exactly where it is in the render. Turn each plain shape into the real object it stands for, keeping " +
                    "its place, outline, size and exactly the color it has in the render.";
            }

            /// <summary>
            /// A Realistic 360-degree photo's intro (see <see cref="PhotoLook.Realistic"/>): a real panoramic photograph,
            /// with the render only a layout sketch of where every wall and object stands.
            /// </summary>
            /// <param name="room">The room type in words.</param>
            public static string RealisticIntro(string room)
            {
                return $"A photorealistic 360-degree equirectangular panoramic photograph of a {room}, taken from where a person " +
                    "stands in the room at eye height. The image is only a layout sketch of this panorama: keep its projection, " +
                    "the full 360-degree horizontal and 180-degree vertical sweep, and every wall, window, door and object exactly " +
                    "where it is in it, but none of its look; every material, surface, light and shadow looks like a real " +
                    "photograph, with seamless left and right edges.";
            }

            /// <summary>
            /// A Realistic 360-degree photo's intro with the run's first photo: the second image is that photo, whose look
            /// every object keeps, each copied from its box there into its box in the panorama.
            /// </summary>
            /// <param name="room">The room type in words.</param>
            public static string RealisticIntroWithReference(string room)
            {
                return $"A photorealistic 360-degree equirectangular panoramic photograph of the same {room}, taken from where a " +
                    "person stands in the room at eye height. The first image is only a layout sketch of this panorama: keep its " +
                    "projection, the full 360-degree horizontal and 180-degree vertical sweep, and every wall, window, door and " +
                    "object exactly where it is in it, but none of its look. The second image is a photograph of this same room " +
                    "from one view: every object, its materials, colors, patterns and decorations, and the walls, floor and light " +
                    "look exactly as they do in the second image, each copied from its box there into its box in the panorama. " +
                    "Take only their look from the second image, never its camera or framing. Seamless left and right edges.";
            }

            /// <summary>
            /// The start of each of the automatic 360-degree photo's views' prompts (<see cref="Faces"/>): it is one of four
            /// joined photos, so it must keep image 1's frame and show only what image 1 shows (the model drew the whole
            /// furnished room in every direction when it was left to compose each view).
            /// </summary>
            public const string Face = "This photo is one of four level views from the same spot that are joined into a 360-degree photo, " +
                "so it must line up exactly with image 1. Use image 1 as the fixed camera frame: keep its crop, very wide lens, level " +
                "horizon, perspective and every wall edge, opening and object at its exact place and size. Show only what image 1 shows: " +
                "walls, floor and corners that are bare in image 1 stay bare, and add no furniture, rugs, plants, art or lamps of your own.";

            /// <summary>
            /// For a view that copies its look from another photo of the room: take only the look, never what it shows.
            /// </summary>
            public const string FaceLook = "Image 2 is a photo of the same room looking another way. Take only the look from it: the " +
                "materials, colors, finishes, light and style of the objects image 1 shows. Never copy its furniture, layout or camera.";

            /// <summary>The room's size.</summary>
            /// <param name="width">Its width, in cm.</param>
            /// <param name="length">Its length, in cm.</param>
            /// <param name="height">Its height, in cm.</param>
            public static string Room(string width, string length, string height)
            {
                return $"The room is {width} cm by {length} cm, and {height} cm from floor to ceiling.";
            }

            /// <summary>
            /// A wall in its own finish, named by where it is in the panorama (it has no near or far wall): its middle faces
            /// the back wall, its ends meet at the front wall.
            /// </summary>
            /// <param name="side">The side of the room the wall is on.</param>
            public static string OwnWall(PlanWall side)
            {
                return side switch
                {
                    PlanWall.Back => "the wall in the middle of the panorama",
                    PlanWall.Right => "the wall to the right of the middle",
                    PlanWall.Front => "the wall at both ends of the panorama",
                    _ => "the wall to the left of the middle",
                };
            }

            /// <summary>That nothing is added, and every color is kept.</summary>
            public const string Contents =
                "Every object keeps exactly the color it has in the render and the color named for it below. Everything in the " +
                "photo is already in the render, apart from the decorations named with their objects below, each resting on or " +
                "hanging at its own object: keep the rest of the room bare.";

            /// <summary>The objects, each with its color, size and decorations.</summary>
            /// <param name="objects">The objects, numbered.</param>
            public static string Objects(string objects)
            {
                return $"The objects: {objects}.";
            }

            /// <summary>The areas of the floor and walls in their own materials, drawn as such in the render.</summary>
            /// <param name="areas">The areas.</param>
            public static string Areas(string areas)
            {
                return $"Parts of the floor and walls have their own material, exactly where the render shows them, flat and flush with the rest: {areas}.";
            }

            /// <summary>An area of the floor.</summary>
            /// <param name="floor">Its material in words.</param>
            /// <param name="color">Its color in words.</param>
            /// <param name="width">Its width, in cm.</param>
            /// <param name="depth">Its depth, in cm.</param>
            public static string FloorArea(string floor, string color, string width, string depth)
            {
                return $"an area of the floor, {width} by {depth} cm, in {floor} in {color}";
            }

            /// <summary>An area of a wall.</summary>
            /// <param name="look">Its finish and color, such as "exposed brick in terracotta (#B5654A)".</param>
            /// <param name="width">Its width, in cm.</param>
            /// <param name="height">Its height, in cm.</param>
            public static string WallArea(string look, string width, string height)
            {
                return $"an area of a wall, {width} cm wide and {height} cm high, {look}";
            }

            /// <summary>One object's width, after its description.</summary>
            /// <param name="width">Its width, in cm.</param>
            public static string Wide(string width)
            {
                return $", {width} cm wide";
            }
        }
    }

    /// <summary>The size of a redesigned room photo.</summary>
    public static class Redesign
    {
        /// <summary>The longest side of a redesigned photo, in pixels.</summary>
        public const int LongSide = 1280;
        /// <summary>The shortest side asked of the image model, in pixels.</summary>
        public const int MinSide = 256;
        /// <summary>The image model takes sides that are a multiple of this.</summary>
        public const int Grid = 16;
    }

    /// <summary>Limits that every uploaded photo must meet, and how it is stored.</summary>
    public static class Photos
    {
        /// <summary>One mebibyte, for limits given in MB.</summary>
        public const long Megabyte = 1024 * 1024;

        /// <summary>The largest upload in MB. Matches the frontend's limit; large enough for any phone photo.</summary>
        public const int MaxUploadMegabytes = 15;

        /// <summary>The largest upload in bytes.</summary>
        public const long MaxUploadBytes = MaxUploadMegabytes * Megabyte;

        /// <summary>Below this the AI cannot find objects reliably.</summary>
        public const int MinShortEdge = 256;

        /// <summary>Larger photos are scaled down: more pixels cost more to analyze without improving results.</summary>
        public const int MaxLongEdge = 4096;

        /// <summary>The most megapixels an upload may have; refused before decoding, so a small file can't exhaust memory.</summary>
        public const int MaxSourceMegapixels = 100;

        /// <summary>The most pixels an upload may have.</summary>
        public const long MaxSourcePixels = MaxSourceMegapixels * 1_000_000L;

        /// <summary>JPEG quality (0-100) for stored photos: visually lossless at a reasonable size.</summary>
        public const int JpegQuality = 90;
    }

    /// <summary>MIME types of the files the app stores and serves.</summary>
    public static class ContentTypes
    {
        /// <summary>Photos: processed photos are always JPEG.</summary>
        public const string Jpeg = "image/jpeg";

        /// <summary>Label maps.</summary>
        public const string Png = "image/png";
    }

    /// <summary>How rooms are stored and kept.</summary>
    public static class Rooms
    {
        /// <summary>How long an upload is kept without being saved to a design: long enough to edit it, reload, or sign in.</summary>
        public static readonly TimeSpan UnsavedLifetime = TimeSpan.FromHours(24);

        /// <summary>How many expired rooms one cleanup pass deletes, so a big backlog is cleared in steps.</summary>
        public const int CleanupBatchSize = 100;

        /// <summary>Storage key of a room's photo. One folder per room keeps its files together.</summary>
        /// <param name="roomId">The room's id.</param>
        public static string PhotoKey(Guid roomId)
        {
            return $"rooms/{roomId}/photo.jpg";
        }

        /// <summary>Storage key of a room's 360-degree photo, in the room's folder.</summary>
        /// <param name="roomId">The room's id.</param>
        public static string PanoramaKey(Guid roomId)
        {
            return $"rooms/{roomId}/panorama.jpg";
        }

        /// <summary>Storage key of one of a room's photos to choose from, in the room's folder.</summary>
        /// <param name="roomId">The room's id.</param>
        /// <param name="takeId">The photo's id.</param>
        public static string TakeKey(Guid roomId, Guid takeId)
        {
            return $"rooms/{roomId}/takes/{takeId}.jpg";
        }

    }

    /// <summary>Products users upload from photos to share.</summary>
    public static class Products
    {
        /// <summary>The fewest pixels the shorter side of a product's cropped image may have (a lamp in a wide photo is small).</summary>
        public const int MinImageEdge = 24;

        /// <summary>How many products a list holds when the caller doesn't say.</summary>
        public const int PageSize = 40;

        /// <summary>The most products one list may hold.</summary>
        public const int MaxPageSize = 100;

        /// <summary>The most products one request may ask for by id.</summary>
        public const int MaxIds = 100;

        /// <summary>Storage key of a product's cropped image.</summary>
        /// <param name="productId">The product's id.</param>
        public static string ImageKey(Guid productId)
        {
            return $"products/{productId}.jpg";
        }

        /// <summary>Storage key of the photo a product was marked on.</summary>
        /// <param name="productId">The product's id.</param>
        public static string SourceKey(Guid productId)
        {
            return $"products/{productId}-source.jpg";
        }
    }

    /// <summary>The built-in library of ready-made designs.</summary>
    public static class Library
    {
        /// <summary>How a room made from a library photo names the layout it came from, such as <c>minimalist/kitchen/2</c>.</summary>
        /// <param name="designId">The library design's id.</param>
        /// <param name="roomId">The library room's id.</param>
        /// <param name="layoutId">The layout's id.</param>
        public static string RoomName(string designId, string roomId, string layoutId)
        {
            return $"{designId}/{roomId}/{layoutId}";
        }
    }

    /// <summary>The blog's read marks.</summary>
    public static class Blog
    {
        /// <summary>The longest post slug stored.</summary>
        public const int SlugMaxLength = 100;

        /// <summary>The shape of a slug: lower-case words and numbers joined by single dashes.</summary>
        public const string SlugPattern = "^[a-z0-9]+(-[a-z0-9]+)*$";

        /// <summary>How many posts one user can mark; more is not stored, so the table cannot be filled from one account.</summary>
        public const int MaxReadsPerUser = 1000;

        /// <summary>How many posts one user can vote on; more new votes are not stored.</summary>
        public const int MaxVotesPerUser = 1000;
    }

    /// <summary>The public gallery of designs and rooms their makers shared.</summary>
    public static class Gallery
    {
        /// <summary>How many entries a page of the gallery holds.</summary>
        public const int PageSize = 20;

        /// <summary>The highest page asked for; a larger number is cut to it, so the skipped entries never overflow.</summary>
        public const int MaxPage = 100000;

        /// <summary>The longest search text used, in characters; more is cut off.</summary>
        public const int MaxSearchLength = 100;

        /// <summary>What a room's entry is called when it has no plan name to use.</summary>
        public const string RoomTitle = "Room photos";

        /// <summary>What a photo with no plan is called inside a public design, followed by its place (<c>Room 2</c>).</summary>
        public const string DesignRoomTitle = "Room";
    }

    /// <summary>Owner ids of visitors who haven't signed in.</summary>
    public static class Guests
    {
        /// <summary>Starts every guest id, keeping them apart from account ids.</summary>
        public const string Prefix = "guest:";

        /// <summary>How a guest's UUID is written: 32 hex digits, no dashes.</summary>
        public const string TokenFormat = "N";
    }

    /// <summary>The messages the use cases show to users.</summary>
    public static class Messages
    {
        /// <summary>A file the room needs isn't in storage (it was stored when the room was made or changed).</summary>
        /// <param name="key">Path of the file in storage.</param>
        public static string MissingFile(string key)
        {
            return $"The file {key} is missing from storage.";
        }

        /// <summary>A room's photo isn't in storage.</summary>
        /// <param name="roomId">The room.</param>
        public static string MissingPhoto(Guid roomId)
        {
            return $"The photo of room {roomId} is missing from storage.";
        }

        /// <summary>Asking the AI for suggestions without an account.</summary>
        public const string ProductSuggestSignIn = "Sign in to let the AI suggest details.";

        /// <summary>A product photo the AI couldn't read.</summary>
        public const string ProductSuggestFailed = "The AI couldn't read this product. Fill the details in yourself.";

        /// <summary>Uploading a product without an account: what is shared is shared under a name.</summary>
        public const string ProductSignIn = "Sign in to upload products: everyone can use them.";

        /// <summary>A user who already has the most products.</summary>
        public static readonly string ProductLimit = $"You can upload up to {Domain.Constants.Products.MaxPerOwner} products. Remove one first.";

        /// <summary>A description of an object that is empty or too long.</summary>
        public static readonly string ObjectDescription = $"Describe the object in up to {Builder.MaxDescriptionLength} characters.";

        /// <summary>Extra instructions for the photo that are too long.</summary>
        public static readonly string PhotoInstructions = $"Keep the extra instructions for the photo to {Builder.MaxInstructionsLength} characters.";

        /// <summary>Object boxes that aren't on the plan's objects or inside the picture.</summary>
        public const string PhotoBoxes = "Each object box must name one of the room's objects and lie inside the picture.";

        /// <summary>Object masks that are too large.</summary>
        public static readonly string PhotoMasks = $"The object masks must be a PNG of at most {Builder.MaxMasksBytes / (1024 * 1024)} MB.";

        /// <summary>A photo asked for from a wall the room doesn't have, or a camera spot that isn't one of the choices.</summary>
        public const string PhotoShot = "Choose one of the room's walls and where the photo is taken from.";

        /// <summary>A photo seed below zero.</summary>
        public const string PhotoSeed = "A photo's seed is a whole number from 0 up.";

        /// <summary>A photo style that isn't one of the choices.</summary>
        public const string UnknownPhotoStyle = "Choose one of the styles.";

        /// <summary>Automatic design needs both choices before any generation work.</summary>
        public const string AutomaticChoices = "Choose a design style and color palette for automatic design.";

        /// <summary>Malformed furniture colors in a generation request.</summary>
        public const string InvalidPhotoPalette = "Choose a palette with four valid colors.";

        /// <summary>A photo's look (exact or realistic) that doesn't exist.</summary>
        public const string UnknownPhotoLook = "Unknown photo generation mode.";

        /// <summary>A 3D view for a photo that is missing or too large.</summary>
        public const string GuideImage = "The 3D view of the room didn't arrive. Try again.";

        /// <summary>A redesign request that asks for no change at all.</summary>
        public const string RedesignNothing = "Choose a style, a palette or a part to change, or describe the change.";
        /// <summary>A redesign request with an unknown room type, style or part.</summary>
        public const string RedesignChoices = "Choose the room type and valid options for the redesign.";
        /// <summary>A change to a photo without words, or with too many.</summary>
        public static readonly string ChangeWords = $"Describe the change in 1 to {Builder.MaxInstructionsLength} characters.";

        /// <summary>A note for a photo that is too long.</summary>
        public static readonly string PhotoNote = $"A photo's note is at most {Domain.Constants.Rooms.MaxTakeNoteLength} characters.";

        /// <summary>A photo added to a room that holds another plan's photos (or none).</summary>
        public const string NotThisPlansRoom = "That room doesn't hold this room plan's photos.";

        /// <summary>New photos meant to replace a room that is gone (replaced already, or deleted).</summary>
        public const string ReplacedRoomMissing = "The room these photos were to replace is gone. Open the room builder again from the design to choose.";

        /// <summary>A 360-degree view that isn't a PNG twice as wide as it is tall, or is too big.</summary>
        public static readonly string PanoramaGuide = $"The 360° view must be a PNG twice as wide as it is tall, at most {Panoramas.MaxGuideBytes / (1024 * 1024)} MB.";

        /// <summary>A 360-degree camera standing outside the room's walls.</summary>
        public const string PanoramaSpot = "The 360° camera must stand inside the room's walls.";

        /// <summary>An automatic 360-degree photo's views that aren't six square PNGs, or are too big.</summary>
        public static readonly string PanoramaFaces = $"An automatic 360° photo needs {Panoramas.Faces.Count} PNG views of {Panoramas.FaceWidth} × {Panoramas.FaceHeight} pixels, each at most {Panoramas.MaxFaceBytes / (1024 * 1024)} MB.";

        /// <summary>A 360-degree photo whose first view would face the seam behind.</summary>
        public static readonly string PanoramaStart = $"The 360° view must start at most {Domain.Constants.Rooms.MaxPanoramaStartYaw:0}° from its middle.";

        /// <summary>A 360-degree photo the image model sent that can't be read.</summary>
        public const string PanoramaPicture = "The 360° photo the AI made couldn't be read. Try again.";

        /// <summary>A view of a room that has no 360-degree photo.</summary>
        public const string NoPanorama = "This room has no 360° photo.";

        /// <summary>A view turned, tilted or zoomed beyond what can be saved.</summary>
        public static readonly string PanoramaView =
            $"A saved view must keep clear of the seam behind and of straight up and down, and have a lens of {Panoramas.MinFov:0}° to {Panoramas.MaxFov:0}°.";

        /// <summary>A room saved to its plan's design that wasn't made from a plan, or whose plan is gone.</summary>
        public const string NotFromPlan = "This room wasn't made from a room plan that still exists.";

        /// <summary>A room built for a design that isn't one of the user's (or is gone).</summary>
        public const string PlanDesignMissing = "That design wasn't found: it may have been deleted. Open it from My designs and try again.";

        /// <summary>A room built for a design that already holds as many rooms as a design can.</summary>
        /// <param name="design">The design's name.</param>
        public static string PlanDesignAlreadyFull(string design)
        {
            return $"\"{design}\" is full. {Domain.Constants.Messages.DesignFull}";
        }

        /// <summary>The plan's design has no room left for the photos' room.</summary>
        /// <param name="design">The design's name.</param>
        public static string PlanDesignFull(string design)
        {
            return $"\"{design}\" is full, so these photos weren't added to it. {Domain.Constants.Messages.DesignFull}";
        }

        /// <summary>A photo asked for a built room without objects.</summary>
        public const string EmptyPlan = "Put at least one object in the room first.";

        /// <summary>Deleting a room's only photo.</summary>
        public const string LastTake = "A room keeps at least one photo. To remove it, remove the room from its design.";

        /// <summary>A room that is in a design already (a room belongs to one design).</summary>
        public const string RoomInADesign = "This room is already in a design.";
    }

}
