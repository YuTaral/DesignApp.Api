using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.Application;

/// <summary>
/// Every fixed value of the use cases in one place: the limits of photos, the analysis and brush
/// strokes, how long unsaved uploads are kept, storage keys, and the messages shown to users.
/// </summary>
public static class Constants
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
    public static class Builder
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
            /// <summary>The color of the wall behind a furnished bedroom's bed: a muted sage.</summary>
            public const string BedroomAccent = "#8A9A84";
            /// <summary>The color of the wall beside a furnished kids' room's bed: a pale sky blue.</summary>
            public const string KidsAccent = "#BFD5E3";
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
            ("navy", "#2E4057"), ("lavender", "#B8A9C9"), ("plum", "#6E5A7E"),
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

        /// <summary>The wording of the photo prompt (see <c>Helpers/PlanPrompt</c>).</summary>
        public static class Prompt
        {
            /// <summary>
            /// What to make, and that nothing may be added. Said as what the photo holds rather than a list of things not to
            /// add, which FLUX Kontext ignored (it added curtains, a TV and a rug), and with the framing kept (it zoomed out).
            /// </summary>
            /// <param name="room">The room type in words.</param>
            public static string Intro(string room)
            {
                return $"Turn this simple 3D render into a realistic photograph of the same {room} interior, from exactly the same " +
                    "camera position, angle and framing, with level vertical lines; do not zoom out or show more of the room. " +
                    "Turn each plain shape into the real object it stands for, keeping its place, outline, size and exactly the " +
                    "color it has in the render.";
            }

            /// <summary>
            /// A change the user asked for to one of a room's photos: the image model edits that photo, and keeps the rest of
            /// it as it is, so the room stays the one built.
            /// </summary>
            /// <param name="change">The user's words.</param>
            public static string Change(string change)
            {
                return $"Edit this interior photograph: {change}. Keep everything else exactly as it is: the same room, camera " +
                    "position, angle and framing, the same furniture in the same places, and the same colors and light. The " +
                    "result must still look like a real photograph.";
            }

            /// <summary>
            /// The intro with a reference photo: the render is the first image, and the second is the run's first photo of the
            /// same room from another view, whose look every object keeps (the image model refers to images by their order).
            /// </summary>
            /// <param name="room">The room type in words.</param>
            public static string IntroWithReference(string room)
            {
                return $"Turn the first image, a simple 3D render, into a realistic photograph of the same {room} interior, from " +
                    "exactly the same camera position, angle and framing as the first image, with level vertical lines; do not zoom " +
                    "out or show more of the room. The second image is a photograph of this same room taken from another camera " +
                    "position: every object, its materials, colors, patterns and decorations, and the walls, floor and light look " +
                    "exactly as they do in the second image, now seen from the first image's camera. Take only their look from the " +
                    "second image, never its camera or framing. Turn each plain shape into the real object it stands for, keeping " +
                    "its place, outline, size and exactly the color it has in the render.";
            }

            /// <summary>Without decorations: only what is in the render.</summary>
            public const string Undecorated =
                "Everything in the photo is already in the render: keep the rest of the room empty, with bare walls and a bare floor.";

            /// <summary>
            /// Instead of <see cref="Undecorated"/> when an object in view has decorations: those, named with their
            /// objects, are added, and nothing else. FLUX 3 Image Klein draws them in the same step that makes the photo
            /// (FLUX Kontext dropped them; a second editing step drew them too, at twice the cost, and was compared in
            /// November 2026: one step got every decoration, and once pulled the camera back slightly).
            /// </summary>
            public const string WithDecorations =
                "Everything in the photo is already in the render, apart from the decorations named with their objects below, " +
                "each resting on or hanging at the one object it is named with and on no other object: keep the rest of the " +
                "room empty, with bare walls and a bare floor.";

            /// <summary>
            /// The intro of a Realistic photo (<see cref="PhotoLook.Realistic"/>): a real photograph, with the 3D view only
            /// a layout sketch of where things stand. Told to turn a render into a photo, the image model kept the render's
            /// look; described as a photograph with the sketch for the layout alone, it painted real materials and light
            /// (December 2026 test).
            /// </summary>
            /// <param name="room">The room type in words.</param>
            public static string RealisticIntro(string room)
            {
                return $"Photorealistic real-estate interior photograph of a {room}, shot on a full-frame camera with a 24 mm lens, " +
                    "with level vertical lines. The image is only a layout sketch of this photo: keep its camera position, angle " +
                    "and framing. Preserve each object's place, size, outline and visible construction. Give the same " +
                    "surfaces realistic materials, lighting and shadows. Do not zoom out or show more of the room.";
            }

            /// <summary>
            /// The intro of a Realistic run's later photo: the first image is this view's layout sketch, the second the run's
            /// first photo, whose look every object keeps, each copied from its box there into its box here.
            /// </summary>
            /// <param name="room">The room type in words.</param>
            public static string RealisticIntroWithReference(string room)
            {
                return $"Photorealistic real-estate interior photograph of the same {room}, from exactly the camera position, angle " +
                    "and framing of the first image, with level vertical lines; do not zoom out or show more of the room. The first " +
                    "image is a layout sketch of this view: preserve each object's place, size, outline and construction. " +
                    "The second image is a photograph of this same room taken from another camera position: every object, " +
                    "its materials, colors, patterns and decorations, and the walls, floor and light look exactly as they do in the " +
                    "second image, now seen from the first image's camera. Take only their look from the second image, never its " +
                    "camera or framing. Each object is copied from its box in the second image into its box in this view, and only there: " +
                    "where the first image shows bare floor or wall, this view shows bare floor or wall, even if the second image has an " +
                    "object at that place in its own frame. " +
                    "Full-frame camera, 24 mm lens.";
            }

            /// <summary>The most uploaded product images used as appearance references in a photo.</summary>
            public const int MaxUploadReferences = 12;

            /// <summary>Explains the independent product crops supplied to a later Realistic view.</summary>
            public static string RealisticIntroWithProductReferences(string room)
            {
                return RealisticIntro(room) + " Image two is a separate contact sheet of product appearances. " +
                    "Use a matched crop only to preserve the corresponding object's finish and details. " +
                    "Draw each product only in its target box and respect all occlusion in image one. " +
                    "Leave the bare floor and walls of image one empty.";
            }

            /// <summary>Describes a marked product photo as a source of appearance and construction only.</summary>
            public const string UploadedProductReference =
                "Draw each uploaded product as a physical object from image one's camera. Use the matched crop for the product's visible construction, " +
                "materials and finish. Keep open spaces between legs, rails and shelves clear. Treat the crop's floor, wall, shadows and original perspective " +
                "as background. Use the room and camera in image one. Any simplified outline there gives placement and size only.";

            /// <summary>
            /// What a Realistic photo holds, instead of <see cref="Undecorated"/> or <see cref="WithDecorations"/>: the room as
            /// described, with nothing added, said without "the render".
            /// </summary>
            public const string RealisticContents =
                "The room holds only what is described below, with the decorations named with their objects, each resting on or " +
                "hanging at its own object; nothing else is in the room. No people, no text, no logos, no watermark.";

            /// <summary>Said last in a Realistic photo's prompt, instead of <see cref="KeepColors"/>.</summary>
            public const string RealisticKeepColors = "Every object keeps the color and material described for it.";

            /// <summary>Constrains photographic changes when the visible room has a construction preset.</summary>
            public const string KeepConstruction =
                "Keep the designed construction of each object. Preserve separate cushions, gaps, dividers, support legs and hardware where visible. " +
                "Keep the same number and arrangement of parts, and retain every plain wall. Keep any fully visible object inside the frame.";

            /// <summary>Added to <see cref="KeepConstruction"/> when a window or door is in view.</summary>
            public const string KeepOpenings = "Retain every existing opening and add no new windows or doors.";

            /// <summary>Gives the kitchen object preset precedence over room-wide fittings.</summary>
            public const string KitchenConstruction = "Use the specified construction for each kitchen object. Apply room-wide fittings only where a product has no local choice for that feature. Preserve the selected product type, appliance layout, basin count and worktop finish.";

            /// <summary>Keeps the wall units away from the floor.</summary>
            public const string WallMountDetail = "The wall-mounted upper cabinets, cooker hoods and kitchen shelves stay attached to the wall at their shown heights. Keep clear wall space beneath elevated units and keep every shelf on its own wall supports.";

            /// <summary>Keeps slab panels installed against the wall.</summary>
            public const string StoneWallDetail = "Any stone wall or backsplash slab stays installed flush against the wall, with the shown vertical joints or continuous face. Keep the floor clear of leaning slabs.";

            /// <summary>Keeps a floor planter resting on its support.</summary>
            public const string FloorPlanterDetail = "The herb pot rests upright on the visible floor or the support directly under it. Keep gravity and its contact shadow consistent with the guide.";

            /// <summary>Shows contact at both ends of a full-height column.</summary>
            public const string FullHeightColumnDetail = "Every floor-to-ceiling column or pillar touches the floor and the ceiling continuously. Keep the upper contact visible where it is in frame.";

            /// <summary>Keeps flush fixtures visible on the ceiling plane.</summary>
            public const string FlushCeilingContext = "The flush ceiling fixture is mounted directly against the ceiling with no cord, stem or gap. Its shade meets the same continuous ceiling surface around it.";

            /// <summary>Keeps the separate arms of the starburst chandelier.</summary>
            public const string StarburstDrumsDetail = "The starburst chandelier has eight separate radial arms, each ending in its own drum shade. Keep the gaps between the individual drums and their single central support.";

            /// <summary>Keeps wood and upholstery local to the stool seat and back.</summary>
            public const string SquareStoolFrameDetail = "Any stool with the square-frame preset has a dark metal base with a wraparound footrest. Keep its curved seat back where shown, and preserve the seat and back finishes independently of the metal base.";

            /// <summary>Keeps the visible bridge between faucet controls.</summary>
            public const string BridgeTapDetail = "Use exactly one bridge faucet centered at the rear of the sink. It has exactly two deck-mounted valves joined by one short raised horizontal bar and one spout from the middle. Preserve the selected basin count. Do not duplicate the tap or extend its bridge across the sink width.";

            /// <summary>Keeps the ledges and cabinet finish of the workstation sink.</summary>
            public const string WorkstationSinkDetail = "Retain the original cabinet color, worktop finish and basin count. Show the narrow ledge projecting into the sink opening below the worktop on the front and back edges. The ledges form shallow supports, not extra basins.";

            /// <summary>Keeps the island worktop ends in the worktop material.</summary>
            public const string WaterfallIslandDetail = "The island has a continuous waterfall worktop. Each visible short end is a single solid slab of the same worktop material, covering the whole end face from the countertop joint to the floor. Match the top's color and thickness at the joint. The cabinet fronts occupy the long face only.";

            /// <summary>Keeps the woven tilt-out doors in the closed position drawn in the guide.</summary>
            public const string ClosedCaneCabinet = "The two inset woven cane panels are closed and vertical, in the same plane within the painted cabinet frame. Each panel has one small pull and a narrow closed seam.";

            /// <summary>Keeps furniture fragments behind foreground objects at their original positions in the guide.</summary>
            public static string ObscuredFurniture(string names)
            {
                return $"Foreground furniture overlaps {names}. Copy only the fragments visible through gaps in the foreground furniture, in the exact positions and sizes shown in image one. The foreground furniture hides the rest. Keep the adjoining floor empty wherever image one shows it empty.";
            }

            /// <summary>Keeps one continuous handleless door per cabinet bay.</summary>
            public const string TallHandlelessDetail = "Keep the tall handleless cabinet doors full-height where shown, with the finger channel recessed into the door edge itself. Leave each door face smooth with no external handle, applied metal pull or extra drawer seams. Preserve the original built-in appliance fronts.";

            /// <summary>Keeps the selected panel count on a hanging cabinet.</summary>
            public const string UpperHandlelessDetail = "Keep the shown door count on the handleless upper cabinet, each door as a continuous slab with one recessed finger channel. Keep the cabinet elevated and fixed to the wall.";

            /// <summary>Keeps the gallery frames individually beveled.</summary>
            public const string BeveledGalleryDetail = "Keep the six distinct gallery prints in their two rows. Every print has its own dark bevel and is separated from its neighbors by visible wall.";

            /// <summary>Introduces visible construction details that are particularly easy to lose.</summary>
            public const string ConstructionHeading = " Match these designed details exactly: ";

            /// <summary>
            /// For a view with no window or door. It names neither: told "no doorways", the image model painted some in
            /// (December 2026 test).
            /// </summary>
            public const string UninterruptedWalls =
                "Every wall in view is one continuous surface, unbroken from corner to corner and from floor to ceiling. " +
                "Daylight comes only from outside the frame.";

            /// <summary>Preserves the bookcase's solid side when the open front faces away from the camera.</summary>
            public const string AsymmetricBookcaseSide = "Keep the bookcase turned as shown. Its visible side is a single solid panel from top to bottom; the compartments are on the front and stay out of view.";

            /// <summary>Distinguishes sofa channels from seat tufting or a bench cushion.</summary>
            public const string ChannelBackDetail = "On the channel-back sofa, keep the vertical channels on the backrest and each separate smooth seat cushion shown, including all seams between cushions.";

            /// <summary>Distinguishes the diamond rug from a connected lattice.</summary>
            public const string DiamondRugDetail = "The diamond rug has nine separate solid diamonds in three rows of three, with plain gaps between them and two inset borders.";

            /// <summary>Preserves the bookcase's visible shelf and divider arrangement.</summary>
            public const string AsymmetricBookcaseDetail = "The asymmetric bookcase has compartments of different heights, with dividers alternating left and right on successive levels.";

            /// <summary>Preserves the visible gap beneath the pot.</summary>
            public const string RaisedPlanterDetail = "The raised planter sits on four slim legs with a visible open gap between the pot and the floor.";

            /// <summary>Identifies the soundbar as a part of the TV rather than a separate object on the cabinet.</summary>
            public const string SoundbarScreenDetail = "Keep the slim integrated soundbar directly below the screen as the TV frame's bottom bezel. Its ends align with both screen edges; it has no gap and is not a separate speaker.";

            /// <summary>Keeps Roman numerals on the existing clock face.</summary>
            public const string RomanClockDetail = "Keep the Roman hour numerals on the wall clock's dial.";

            /// <summary>Keeps recessed spotlight layouts separate from rail-mounted fittings.</summary>
            public const string SeparateRecessedSpots =
                "Each recessed light is an individual round opening set directly into the continuous ceiling. Keep only the specified count and spacing. There is no track, plate, crossbar, hanging stem or projecting housing. The ceiling stays uninterrupted between the individually fitted round openings, with no rectangular inset or square bezels.";

            /// <summary>Preserves the ceiling connection of a flush fixture.</summary>
            /// <summary>Preserves separate mounting points for a pair of sconces.</summary>
            public const string SconcePairDetail = "Keep the pair as two separate matching wall sconces with one backplate and one shade each, spaced apart.";

            /// <summary>Retains the sliding door's side-by-side panes.</summary>
            public const string SliderDetail = "Keep the sliding glass door's two full-height panes and their vertical meeting stile. There is no horizontal sash rail or additional divider.";

            /// <summary>Retains the one high divider on a transom-style sliding door.</summary>
            public const string SliderTransomDetail = "Keep the sliding door's two side-by-side panels, their central meeting stile, and exactly one high horizontal transom rail.";

            /// <summary>Preserves the fixture count and the three individual suspension cords.</summary>
            public const string ClusterPendantDetail = "The cluster has three individual pendants using the same shade construction, on separate cords of staggered lengths from one ceiling plate.";

            /// <summary>Gives the selected shade precedence over a catalog name containing glass.</summary>
            public const string OpaqueShadeDetail = "The selected shade replaces the catalog glass housing. Keep the opaque shade contour and the shown underside. There is no separate clear outer globe or lantern shell.";

            /// <summary>Preserves the solid opal finish of a globe.</summary>
            public const string OpalShadeDetail = "Use one opaque opal globe with one small collar. The bulb is hidden by the opal surface and there is no clear outer glass shell.";

            /// <summary>Retains the round, ceiling-mounted shape selected for a flush lamp.</summary>
            public const string CircularFlushShadeDetail = "Keep the selected circular shade flush against the ceiling. The viewed outline is round, with the shown diffuser or open underside, and there is no square canopy or hanging stem.";

            /// <summary>Retains the chosen shape and tone when catalog material names include wood.</summary>
            public const string KeepSurfaceColorDetail = "Keep the specified surface color on the visible faces and edges. A light or painted finish must not be changed into brown natural wood.";

            /// <summary>Keeps the visible construction on each door of a corner wardrobe.</summary>
            public const string FlutedWardrobeDetail = "Every full-height door shown has vertical fluting from top to bottom. On a corner wardrobe the fluting continues across both runs, including the inner doors.";

            /// <summary>Retains the pedestal visible under an upholstered swivel chair.</summary>
            public const string SwivelReadingDetail = "The reading chair rests on one visible round pedestal below the upholstery, with clear space under the corners. It has no corner feet or tapered legs.";

            /// <summary>Preserves an individual recessed trimless opening.</summary>
            public const string TrimlessSpotDetail = "Each round recessed lens is surrounded by the ceiling's own finish, with no visible metal trim ring.";

            /// <summary>Distinguishes the single floating shelf from the double variant.</summary>
            public const string SingleFloatingShelfDetail = "The shown floating shelf is a single uninterrupted horizontal slab, with no second shelf or visible brackets.";

            /// <summary>Minimum combined height when a thin floating shelf has two tiers.</summary>
            public const double OpenTierMinHeight = 23;

            /// <summary>Retains the uninterrupted glazed curve above an arched casement.</summary>
            public const string ArchedCasementDetail = "The casement's center mullion continues to the curved frame. There is no horizontal rail below the arch.";

            /// <summary>Retains only the visible horizontal meeting rail of the selected window.</summary>
            public const string ArchedRailDetail = "Keep only the shown horizontal rail. The glazing follows the continuous arch above it, without a second rail at the spring line.";

            /// <summary>Retains the direction of sewn channels.</summary>
            public const string ChannelCushionDetail = "Keep parallel sewn channels running continuously across the cushion. There are no cross-seams or diamond tufting.";

            /// <summary>Retains drawers without splitting them into paired panels.</summary>
            public const string FullWidthDrawers = "Keep two stacked full-width drawers, each with a single uninterrupted front. There is no vertical seam or center divider.";

            /// <summary>Retains the clear gaps around shelves and between tiers.</summary>
            public static string OpenTierDetail(string gap)
            {
                return $"Keep two separate open shelves with about {gap} cm of clear vertical space between them. Match the shown spacing without adding end panels, center dividers or doors.";
            }

            /// <summary>Board thickness as a share of the smaller front dimension of a shelf in the 3D guide.</summary>
            public const double OpenTierBoardShare = 0.11;

            /// <summary>Retains a shelf-free recess as part of the wall.</summary>
            public const string OpenNicheDetail = "The opening is a recess built into the surrounding wall, with an uninterrupted back and open interior. There is no shelf or separate cabinet.";

            /// <summary>Retains the open fabric-lined basket mouth.</summary>
            public const string BasketLiningDetail = "The open basket has a fabric liner folded evenly over the rim. It has no lid or fabric hanging down the outside.";

            /// <summary>Distinguishes a floor lamp's single shade from its shadow.</summary>
            public const string SingleCageDetail = "The floor lamp carries one open cage shade and one bulb. Keep the support beneath it bare and unbroken.";

            /// <summary>Catalog name of the floor-to-ceiling sliding aperture.</summary>
            public const string SlidingGlassDoor = "sliding glass door";

            /// <summary>Catalog name of the paired wall light.</summary>
            public const string WallSconcePair = "pair of wall sconces";

            /// <summary>The generic name for a niche whose preset removes its shelves.</summary>
            public const string ShelfFreeNiche = "wall niche";

            /// <summary>
            /// A color's hex code after its name, " (#8A9A84)", which a Realistic prompt leaves out: the colors' names say
            /// enough, and the codes read as a spec sheet rather than a photograph.
            /// </summary>
            public const string HexCode = @"\s*\(#[0-9A-Fa-f]{6}\)";

            /// <summary>One row of wall cabinets of a fitted kitchen's module in words, with its height and door style when set; empty for none.</summary>
            /// <param name="kind">What hangs there.</param>
            /// <param name="style">How the row is drawn.</param>
            /// <param name="place">Where it hangs, such as "above".</param>
            /// <param name="color">Names a color in words.</param>
            private static string Row(KitchenUpper kind, KitchenWallStyle style, string place, Func<HexColor, string> color)
            {
                var what = kind switch
                {
                    KitchenUpper.Cabinet => "a wall cabinet",
                    KitchenUpper.GlassCabinet => "a glass-front wall cabinet",
                    KitchenUpper.OpenShelves => "open shelves",
                    KitchenUpper.Hood => "a cooker hood",
                    _ => "",
                };
                var doors = style.Front switch
                {
                    CabinetFronts.Shaker => " with shaker doors",
                    CabinetFronts.Fluted => " with fluted doors",
                    CabinetFronts.Slab => " with flat slab doors",
                    _ => "",
                };
                var tint = style.Color is { } hex ? $" in {color(HexColor.Parse(hex))}" : "";
                var high = style.Height > 0 ? $" {style.Height:0} cm high" : "";

                return what.Length == 0 ? "" : $", {what}{high}{doors}{tint} {place}";
            }

            /// <summary>A fitted kitchen's modules, left to right as seen from the front, after its description.</summary>
            /// <param name="layout">Its modules.</param>
            /// <param name="color">Names a color in words.</param>
            public static string Fitted(KitchenLayout layout, Func<HexColor, string> color)
            {
                var modules = layout.Columns.Select(column =>
                {
                    var floor = column.Lower switch
                    {
                        KitchenLower.Cabinet => "a base cabinet",
                        KitchenLower.Drawers => "a drawer unit",
                        KitchenLower.Sink => "a sink unit with a tap",
                        KitchenLower.Hob => "a hob in the worktop over a cupboard",
                        KitchenLower.Oven => "a built-in oven under the worktop",
                        KitchenLower.Dishwasher => "a dishwasher",
                        KitchenLower.UnderFridge => "an under-counter fridge",
                        KitchenLower.OpenShelves => "an open shelving bay",
                        KitchenLower.TallCabinet => "a tall cabinet reaching the top",
                        KitchenLower.Pantry => "a tall pantry cabinet",
                        KitchenLower.TallFridge => "a tall fridge freezer",
                        KitchenLower.OvenTower => "a tall tower with a built-in oven and microwave",
                        _ => "a tall tower with two built-in ovens",
                    };
                    var middle = column.Middle switch
                    {
                        KitchenMiddle.Microwave => ", a microwave on the worktop",
                        KitchenMiddle.CoffeeMachine => ", a coffee machine on the worktop",
                        KitchenMiddle.Rail => ", a rail with hooks on the wall",
                        _ => "",
                    };
                    var row = Row(column.Upper, column.UpperStyle, "above", color);
                    var second = column.Upper2 == KitchenUpper.None ? "" : Row(column.Upper2, column.Upper2Style, "in a second row above that", color);

                    return $"{floor}{middle}{row}{second}";
                });
                var panel = layout.Panel switch
                {
                    KitchenPanel.ToWallCabinets => "; the backsplash covers the wall from the worktop up to the wall cabinets",
                    KitchenPanel.ToTop => "; the backsplash covers the whole wall from the worktop to the top",
                    _ => "",
                };

                return $", a fitted kitchen run made, from left to right, of: {string.Join("; ", modules)}{panel}";
            }

            /// <summary>An object's decorations, after its description.</summary>
            /// <param name="names">Their names, such as "cushions and throw blanket".</param>
            public static string Decorated(string names)
            {
                return $", decorated with {names}";
            }

            /// <summary>A window's curtains or blinds, after its description.</summary>
            /// <param name="kind">Which they are.</param>
            /// <param name="fabric">What they are made of, such as "linen", followed by a space; empty for none named.</param>
            /// <param name="color">Their color in words.</param>
            /// <param name="length">How far curtains hang, such as "floor-length".</param>
            /// <param name="style">The curtain heading and attachment.</param>
            public static string Covered(CoveringKind kind, string fabric, string color, string length, CurtainStyle style)
            {
                var heading = style switch
                {
                    CurtainStyle.Eyelet => " with metal eyelets on an exposed rod",
                    CurtainStyle.PinchPleat => " with grouped pinch pleats below the rod",
                    CurtainStyle.Wave => " with wide even waves hanging from a slim track",
                    CurtainStyle.TabTop => " with visible fabric loops over the rod",
                    CurtainStyle.PencilPleat => " with tightly gathered pencil pleats",
                    _ => "",
                };

                return kind switch
                {
                    CoveringKind.Sheers => $", dressed with {length} sheer {fabric}curtains in {color}{heading} hanging over the glass",
                    CoveringKind.Curtains => $", dressed with {length} {fabric}curtains in {color}{heading} drawn open to both sides",
                    CoveringKind.SheersAndCurtains => $", dressed with sheer white curtains over the glass under {length} {fabric}curtains in {color}{heading} drawn open to both sides",
                    CoveringKind.RollerBlind => $", with {A(fabric + "roller")} {fabric}roller blind in {color} pulled half way down",
                    CoveringKind.RomanBlind => $", with {A(fabric + "Roman")} {fabric}Roman blind in {color} folded half way up",
                    CoveringKind.VenetianBlind => $", with {fabric}venetian blinds in {color}, their slats tilted open",
                    _ => $", with {fabric}vertical blinds in {color} drawn open to one side",
                };
            }

            /// <summary>A kitchen unit's worktop and the backsplash behind it, after its description.</summary>
            /// <param name="material">What the worktop is made of, such as "quartz".</param>
            /// <param name="color">Its color in words.</param>
            /// <param name="backsplash">What covers the wall behind it.</param>
            /// <param name="backsplashColor">The tiles' or glass's color in words.</param>
            /// <param name="backsplashTiles">An independent tile layout, or the room default.</param>
            public static string Topped(string material, string color, BacksplashKind backsplash, string backsplashColor, TilePattern? backsplashTiles)
            {
                var behind = backsplash switch
                {
                    BacksplashKind.Upstand => $" and a low {material} upstand along the wall",
                    BacksplashKind.WorktopUp => $", the same {material} running up the wall behind it to the wall cabinets",
                    BacksplashKind.Tiles => $" and a backsplash of tiles in {backsplashColor} up to the wall cabinets",
                    BacksplashKind.Glass => $" and a glass backsplash in {backsplashColor} up to the wall cabinets",
                    _ => "",
                };

                var layout = backsplash is BacksplashKind.Tiles && backsplashTiles is { } pattern
                    ? $", where the backsplash tiles {TileLayout(pattern)}"
                    : "";

                return $", with {A(material)} {material} worktop in {color}{behind}{layout}";
            }

            /// <summary>"an" before a word that starts with a vowel, else "a".</summary>
            /// <param name="next">The word that follows.</param>
            private static string A(string next)
            {
                return next.Length > 0 && "aeiou".Contains(char.ToLowerInvariant(next[0]), StringComparison.Ordinal) ? "an" : "a";
            }

            /// <summary>How far curtains hang, in words.</summary>
            /// <param name="length">The length.</param>
            public static string LengthWords(CurtainLength length)
            {
                return length is CurtainLength.Floor ? "floor-length" : "sill-length";
            }

            /// <summary>The room's size as the photo sees it.</summary>
            /// <param name="across">From the left wall to the right wall, in cm.</param>
            /// <param name="deep">From the camera to the far wall, in cm.</param>
            /// <param name="height">From the floor to the ceiling, in cm.</param>
            public static string Room(string across, string deep, string height)
            {
                return $"The room is {across} cm wide from the left wall to the right wall, {deep} cm deep from the camera to the far wall, " +
                    $"and {height} cm from floor to ceiling.";
            }

            /// <summary>The walls (with those in their own finish, if any), the ceiling and its light, the trim, and the floor.</summary>
            /// <param name="walls">The walls' finish and color, such as "painted sage green (#8A9A84)" (see <see cref="FinishWords"/>).</param>
            /// <param name="ownWalls">
            /// The walls in their own finish, such as "the far wall, which is exposed brick in terracotta (#B5654A)", joined
            /// by <see cref="OwnWallsJoin"/>; empty for none.
            /// </param>
            /// <param name="ceiling">The ceiling's color.</param>
            /// <param name="trim">The trim's color (the skirting boards').</param>
            /// <param name="floor">The floor's material.</param>
            /// <param name="floorColor">The floor's color.</param>
            public static string Surfaces(string walls, string ownWalls, string ceiling, string trim, string floor, string floorColor)
            {
                var except = ownWalls.Length == 0 ? "" : $", except {ownWalls}";

                return $"The walls are {walls}{except}. The ceiling is {ceiling}, the skirting boards are {trim}, " +
                    $"and the floor is {floor} in {floorColor}.";
            }

            /// <summary>The ceiling's shape in a sentence, with the beams' color; empty for a flat ceiling.</summary>
            /// <param name="style">How the ceiling is shaped.</param>
            /// <param name="beams">The beams' color.</param>
            public static string CeilingShape(CeilingStyle style, string beams)
            {
                return style switch
                {
                    CeilingStyle.Beams => $"The ceiling has exposed wooden beams across it in {beams}.",
                    CeilingStyle.Coffered => "The ceiling is coffered: a grid of recessed square panels.",
                    CeilingStyle.Tray => "The ceiling is a tray ceiling: its middle is raised above a lower border around the walls.",
                    _ => "",
                };
            }

            /// <summary>The walls' trim in a sentence: its parts (see <see cref="MouldingWords"/>...) and color.</summary>
            /// <param name="parts">The parts, such as "crown moulding where they meet the ceiling", at least one.</param>
            /// <param name="trim">The trim's color.</param>
            public static string Trim(IReadOnlyList<string> parts, string trim)
            {
                var all = parts.Count == 1 ? parts[0] : $"{string.Join(", ", parts.Take(parts.Count - 1))} and {parts[^1]}";

                return $"The walls have {all}, all in {trim}.";
            }

            /// <summary>A moulding in words, as a part of <see cref="Trim"/>.</summary>
            /// <param name="moulding">The moulding.</param>
            public static string MouldingWords(Moulding moulding)
            {
                return moulding switch
                {
                    Moulding.PictureRail => "a picture rail just below the ceiling",
                    Moulding.DadoRail => "a dado rail at hip height",
                    _ => "crown moulding where they meet the ceiling",
                };
            }

            /// <summary>Wainscoting in words, as a part of <see cref="Trim"/>.</summary>
            /// <param name="wainscot">The wainscoting (not none).</param>
            /// <param name="height">How high it reaches, such as "90 cm".</param>
            public static string WainscotWords(Wainscot wainscot, string height)
            {
                var kind = wainscot switch
                {
                    Wainscot.Beadboard => "beadboard",
                    Wainscot.ShakerPanels => "shaker-panel",
                    _ => "raised-panel",
                };

                return $"{kind} wainscoting up to {height}";
            }

            /// <summary>Casings in words, as a part of <see cref="Trim"/>; empty for plain reveals.</summary>
            /// <param name="casing">The casings.</param>
            public static string CasingWords(Casing casing)
            {
                return casing switch
                {
                    Casing.Simple => "simple casings around the doors and windows",
                    Casing.Wide => "wide flat casings around the doors and windows",
                    Casing.Ornate => "ornate stepped casings with head caps around the doors and windows",
                    _ => "",
                };
            }

            /// <summary>The cabinets in a sentence: their fronts and handles, whether the upper ones are glass-fronted, and the hardware.</summary>
            /// <param name="fronts">The fronts.</param>
            /// <param name="handles">The handles.</param>
            /// <param name="glassUppers">Whether the upper cabinets have glass doors.</param>
            /// <param name="hardware">The metal finish of the handles, taps and fittings.</param>
            public static string Cabinets(CabinetFronts fronts, HandleStyle handles, bool glassUppers, Hardware hardware)
            {
                var doors = fronts switch
                {
                    CabinetFronts.Shaker => "shaker",
                    CabinetFronts.Fluted => "fluted",
                    _ => "flat slab",
                };
                var pulls = handles switch
                {
                    HandleStyle.Knob => "round knobs",
                    HandleStyle.CupPull => "cup pulls",
                    HandleStyle.EdgePull => "thin edge pulls along their top",
                    HandleStyle.Handleless => "no handles (push-to-open)",
                    _ => "slim bar handles",
                };
                var metal = hardware switch
                {
                    Hardware.BrushedBrass => "brushed brass",
                    Hardware.MatteBlack => "matte black",
                    Hardware.Chrome => "polished chrome",
                    _ => "brushed stainless steel",
                };
                var glass = glassUppers ? ", the upper ones glass-fronted" : "";
                var metals = handles is HandleStyle.Handleless ? "taps and fittings are" : "handles, taps and fittings are";

                return $"The cabinets have {doors} fronts with {pulls}{glass}; {metals} {metal}.";
            }

            /// <summary>The kitchen sink and its tap in a sentence.</summary>
            /// <param name="sink">The sink.</param>
            /// <param name="tap">The tap.</param>
            public static string Sink(KitchenSink sink, KitchenTap tap)
            {
                var bowl = sink switch
                {
                    KitchenSink.Farmhouse => "a deep farmhouse sink with an apron front",
                    KitchenSink.Inset => "an inset sink with its rim on the worktop",
                    _ => "an undermount sink",
                };
                var spout = tap switch
                {
                    KitchenTap.Bridge => "a traditional bridge tap",
                    KitchenTap.PullDown => "a pull-down spray tap",
                    _ => "a tall gooseneck tap",
                };

                return $"The kitchen sink is {bowl} with {spout}.";
            }

            /// <summary>The vanity's basin in a sentence.</summary>
            /// <param name="basin">The basin.</param>
            public static string Basin(Basin basin)
            {
                return basin switch
                {
                    Domain.Constants.Basin.Vessel => "The vanity has a vessel basin, a bowl sitting on its top.",
                    Domain.Constants.Basin.Undermount => "The vanity has an undermount basin under its top.",
                    _ => "The vanity has a basin moulded into its top.",
                };
            }

            /// <summary>How the tiles are laid, in a sentence naming where they are, so the image model lays each surface's tiles so.</summary>
            /// <param name="pattern">The pattern.</param>
            /// <param name="places">Where the tiles are, such as "floor" and "backsplash" (see <see cref="TilePlaces"/>), at least one.</param>
            public static string TilesLaid(TilePattern pattern, IReadOnlyList<string> places)
            {
                var where = places.Count == 1 ? places[0] : $"{string.Join(", ", places.Take(places.Count - 1))} and {places[^1]}";
                return $"The {where} tiles {TileLayout(pattern)}.";
            }

            private static string TileLayout(TilePattern pattern)
            {
                return pattern switch
                {
                    TilePattern.Subway => "are subway tiles laid in a brick bond",
                    TilePattern.Herringbone => "are laid in a herringbone pattern: rectangular tiles set at right angles in a zig-zag",
                    TilePattern.VerticalStack => "are long narrow tiles stacked vertically in straight columns",
                    TilePattern.LargeFormat => "are large-format tiles, about 60 × 120 cm, with thin joints",
                    TilePattern.Hexagon => "are hexagonal tiles fitted into a honeycomb",
                    TilePattern.Diamond => "are square tiles turned diagonally into diamonds",
                    TilePattern.Octagon => "are octagonal tiles with small square inserts between them",
                    _ => "are square tiles laid in a straight grid",
                };
            }

            /// <summary>The names of the surfaces that can be tiled, said before "tiles": the floor, the walls and the backsplash.</summary>
            public static readonly (string Floor, string Walls, string Backsplash) TilePlaces = ("floor", "wall", "backsplash");

            /// <summary>A wall finish in words, said before its color: "painted", "exposed brick in"...</summary>
            /// <param name="finish">The finish.</param>
            public static string FinishWords(WallFinish finish)
            {
                return finish switch
                {
                    WallFinish.Wallpaper => "covered in patterned wallpaper in",
                    WallFinish.Plaster => "finished in softly mottled limewash plaster in",
                    WallFinish.Brick => "exposed brick in",
                    WallFinish.WoodPanelling => "clad in wooden wall panelling in",
                    WallFinish.Tiles => "tiled in",
                    WallFinish.Concrete => "bare concrete in",
                    _ => "painted",
                };
            }

            /// <summary>A wall in its own finish: which one, and its finish and color.</summary>
            /// <param name="wall">The wall as the photo sees it, such as "the far wall" (see <see cref="WallNames"/>).</param>
            /// <param name="look">Its finish and color, as <see cref="FinishWords"/> and a color.</param>
            public static string OwnWall(string wall, string look)
            {
                return $"{wall}, which is {look}";
            }

            /// <summary>What joins the walls in their own finishes: "except the far wall, which is..., and the left wall, which is...".</summary>
            public const string OwnWallsJoin = ", and ";

            /// <summary>The walls the photo sees, by name: the far wall, the left or right wall, or (rooms that aren't rectangles) a wall facing the camera.</summary>
            public static readonly (string Far, string Left, string Right, string Facing) WallNames =
                ("the far wall", "the left wall", "the right wall", "a wall facing the camera");

            /// <summary>The points of the compass clockwise from north, as a plan's sides run clockwise from its back.</summary>
            public static readonly string[] Compass = ["north", "east", "south", "west"];

            /// <summary>
            /// Where the sun is at a time of day, as a point of <see cref="Compass"/> (as in the northern half of the
            /// world): the east in the morning, the south at midday, the west at golden hour; <c>null</c> in the evening.
            /// </summary>
            /// <param name="time">The time of day.</param>
            public static int? SunFrom(TimeOfDay time)
            {
                return time switch
                {
                    TimeOfDay.Morning => 1,
                    TimeOfDay.Midday => 2,
                    TimeOfDay.GoldenHour => 3,
                    _ => null,
                };
            }

            /// <summary>
            /// The daylight through the windows: which ways they face, and whether the sun shines straight in through some of
            /// them (laying patches of sunlight) or is round the other side (soft, indirect light).
            /// </summary>
            /// <param name="facing">Which ways the windows face, such as "south and west".</param>
            /// <param name="time">The time of day (not the evening).</param>
            /// <param name="sunThrough">The way the windows the sun shines through face; <c>null</c> when none do.</param>
            public static string Daylight(string facing, TimeOfDay time, string? sunThrough)
            {
                var sun = time switch
                {
                    TimeOfDay.Morning => "low morning",
                    TimeOfDay.GoldenHour => "low, golden evening",
                    _ => "high midday",
                };
                var light = sunThrough is null
                    ? "The sun is round the other side of the house, so the daylight through them is soft and indirect."
                    : $"The {sun} sun shines straight in through the {sunThrough}-facing windows, laying bright patches of sunlight on the floor.";

                return $"The windows face {facing}. {light}";
            }

            /// <summary>The color of the lights' light in words.</summary>
            /// <param name="tone">The tone.</param>
            public static string ToneWords(LightTone tone)
            {
                return tone switch
                {
                    LightTone.Neutral => "neutral white (about 4000 K)",
                    LightTone.Cool => "cool, daylight white (about 5500 K)",
                    _ => "warm white (about 2700 K)",
                };
            }

            /// <summary>The light the lamps and ceiling lights that are on give.</summary>
            /// <param name="tone">Its color in words (see <see cref="ToneWords"/>).</param>
            public static string Lit(string tone)
            {
                return $"The lights that are switched on give {tone} light.";
            }

            /// <summary>Whether a lamp or light is on, after its description.</summary>
            /// <param name="on">Whether it is on.</param>
            public static string Switched(bool on)
            {
                return on ? ", switched on and glowing" : ", switched off";
            }

            /// <summary>The heading before the ceiling lights the photo sees.</summary>
            public const string CeilingHeading = "On the ceiling: ";

            /// <summary>A light on the ceiling: where its middle is, how big, and how far down it reaches.</summary>
            /// <param name="name">It in words, with its color.</param>
            /// <param name="fromLeft">Its middle's distance from the left wall.</param>
            /// <param name="fromFar">Its middle's distance from the far wall.</param>
            /// <param name="across">Its size left to right.</param>
            /// <param name="deep">Its size front to back.</param>
            /// <param name="drop">How far down from the ceiling it reaches.</param>
            public static string Ceiling(string name, string fromLeft, string fromFar, string across, string deep, string drop)
            {
                return $"{name}: middle {fromLeft} cm from the left wall and {fromFar} cm from the far wall, {across} × {deep} cm, " +
                    $"reaching {drop} cm down from the ceiling";
            }

            /// <summary>How many recessed spotlights there are, after their name; nothing for a single one.</summary>
            /// <param name="across">How many left to right.</param>
            /// <param name="deep">How many front to back.</param>
            public static string SpotCount(int across, int deep)
            {
                return (across * deep) switch
                {
                    1 => "",
                    _ when across == 1 || deep == 1 => $" ({across * deep} in a row)",
                    _ => $" ({across * deep} in a {across} × {deep} grid)",
                };
            }

            /// <summary>How many spot heads a track light has, after its name.</summary>
            /// <param name="heads">How many.</param>
            public static string TrackHeads(int heads)
            {
                return $" with {heads} spot head{(heads == 1 ? "" : "s")}";
            }

            /// <summary>The photo's light and mood at a time of day.</summary>
            /// <param name="time">The time of day.</param>
            public static string Mood(TimeOfDay time)
            {
                return time switch
                {
                    TimeOfDay.Morning => "Soft, cool morning daylight comes in through the windows.",
                    TimeOfDay.GoldenHour => "Warm, low golden-hour sunlight streams in through the windows, casting long soft shadows.",
                    TimeOfDay.Evening => "It is evening: dark outside the windows, the room lit only by its lamps and lights that are switched on.",
                    _ => "Bright, even daylight fills the room.",
                };
            }

            /// <summary>
            /// The style the photo is made in, as words for the image model: the details that make it (handles, legs,
            /// fronts, trims, hardware, upholstery), never colors (a style that named "light oak" turned a dark brown table
            /// light). Said only as materials and textures, most styles barely showed: every object kept its plain look.
            /// </summary>
            /// <param name="style">The style.</param>
            /// <returns>The sentence, or empty for no style.</returns>
            public static string Style(PhotoStyle style)
            {
                var words = style switch
                {
                    PhotoStyle.Modern => "modern: flat handleless fronts, sleek lacquered surfaces, thin metal legs and frames, crisp edges",
                    PhotoStyle.Scandinavian => "Scandinavian: rounded edges, solid wood legs and knobs, wool and linen upholstery, simple shapes",
                    PhotoStyle.Boho => "boho: rattan and cane panels, woven textures, macramé and fringes, turned wood",
                    PhotoStyle.Industrial => "industrial: steel frames and legs, exposed rivets and bolts, metal mesh, leather, reclaimed wood tops",
                    PhotoStyle.Japandi => "Japandi: low profiles, slatted wooden panels, paper and linen, rounded wooden handles, calm minimal details",
                    PhotoStyle.MidCentury => "mid-century modern: tapered splayed wooden legs, rounded corners, recessed finger-pull handles, tufted upholstery",
                    PhotoStyle.Farmhouse => "farmhouse: shaker panel fronts, cup pull handles, wrought iron hardware, distressed wood, turned legs",
                    PhotoStyle.Coastal => "coastal: rope and rattan details, louvred fronts, weathered wood, linen slipcovers",
                    PhotoStyle.Minimalist => "minimalist: perfectly flat handleless fronts, hidden legs, seamless surfaces, nothing extra",
                    PhotoStyle.Traditional => "traditional: raised-panel fronts, carved trims and mouldings, turned legs, ornate knobs, tufted upholstery",
                    PhotoStyle.ArtDeco => "Art Deco: fluted and ribbed panels, geometric inlays, polished metal handles and trims, curved velvet upholstery",
                    _ => "",
                };

                return words.Length == 0
                    ? ""
                    : $"Style every object as {words}. Give each object the handles, legs, fronts, trims and textures of this style, " +
                      "so the style is clearly visible, while it keeps its place, outline and size. Each object's own color comes " +
                      "first: where the style's usual materials or finishes would change it, the object keeps its color and takes " +
                      "only the style's shapes and details. Appliances are not styled.";
            }

            /// <summary>
            /// The words in an object's name that make it an appliance, which the style leaves alone (a style made a fridge
            /// rattan, louvred or riveted).
            /// </summary>
            public static readonly string[] ApplianceWords =
                ["fridge", "freezer", "cooker", "oven", "hob", "dishwasher", "washing machine", "dryer", "microwave", "extractor"];

            /// <summary>
            /// The materials an object's name may say it is made of: every material of the catalog (a test keeps them in
            /// step) and a few more a described or photographed object's name uses. A name saying another than the object's
            /// material loses it in the prompt ("black mesh office chair" in cognac leather).
            /// </summary>
            public static readonly string[] NameMaterials =
            [
                "linen", "cotton", "velvet", "bouclé", "wool", "leather", "faux leather", "mohair", "chenille", "cognac leather", "linen upholstered",
                "velvet upholstered", "oak", "walnut", "painted wood", "metal", "white oak", "smoked oak", "rattan", "bouclé upholstered", "ash", "pine",
                "maple", "teak", "cherry", "marble", "travertine", "glass", "Carrara marble", "Calacatta marble", "bold-veined marble", "Nero Marquina marble", "terrazzo",
                "granite", "blackened steel", "matt lacquer", "oak veneer", "walnut veneer", "gloss lacquer", "fluted oak", "high-pressure laminate",
                "upholstered fabric", "cane", "mesh", "fabric", "brass", "chrome", "linen shade", "ceramic", "brushed brass", "opal glass", "paper shade",
                "jute", "sisal", "shaggy wool", "viscose", "hand-knotted wool", "vintage wool", "faux fur", "chunky knit", "wicker", "seagrass",
                "cotton rope", "terracotta pot", "ceramic pot", "concrete planter", "woven basket", "stainless steel", "brushed steel", "enamel",
                "matt finish", "matt ceramic", "acrylic", "stone resin", "concrete", "powder-coated metal", "polished brass", "copper", "uPVC",
                "aluminium", "glass panel", "white marble", "natural stone", "brick", "limestone", "zellige tiles", "painted plaster", "tadelakt",
                "wood", "wooden", "steel", "iron", "plastic", "suede", "slate", "soapstone", "reclaimed pine", "polished concrete", "microcement",
                "raw concrete", "terracotta",
            ];

            /// <summary>
            /// Materials that, in a name, are a part's rather than the object's (a glass shower screen in a chrome frame, a
            /// pendant's opal glass or linen shade): a name saying them keeps them.
            /// </summary>
            public static readonly string[] PartMaterials = ["glass", "opal glass", "glass panel", "linen shade", "paper shade"];

            /// <summary>
            /// The color and tone words a name may put before its material ("black mesh", "dark oak"), dropped with it: the
            /// prompt puts the object's own color in front.
            /// </summary>
            public static readonly string[] NameColorWords =
            [
                "black", "white", "off-white", "grey", "gray", "charcoal", "cream", "ivory", "beige", "brown", "tan", "camel", "red", "rust", "orange",
                "yellow", "mustard", "green", "olive", "sage", "blue", "navy", "teal", "pink", "blush", "purple", "dark", "light", "pale",
            ];

            /// <summary>Where a name's head (the object itself) ends and its parts begin: "with", "and" or a comma.</summary>
            public const string NameHeadEnd = @"\s(?:with|and)\s|,";

            /// <summary>
            /// Right after the style: the appliances in view by name, which stay plain. A general rule ("appliances are not
            /// styled") left a fridge riveted in the industrial style; naming the room's own appliances is clearer.
            /// </summary>
            /// <param name="names">The appliances, such as "the fridge and the cooker".</param>
            /// <param name="count">How many there are.</param>
            public static string PlainAppliances(string names, int count)
            {
                return count == 1 ? $"Whatever the style, {names} stays a plain, modern appliance." : $"Whatever the style, {names} stay plain, modern appliances.";
            }

            /// <summary>
            /// Right after the style: each object in view with the color it keeps. A general rule ("each object's own color
            /// comes first") still let the style turn a white cabinet into metal or a light grey wardrobe into wood.
            /// </summary>
            /// <param name="list">Each object with its color, such as "the tall cabinet stays white, the island stays slate blue".</param>
            public static string KeptColors(string list)
            {
                return $"Whatever the style, {list}.";
            }

            /// <summary>
            /// A picture (a painting, mirror or wall TV) with its color, which is its frame's: "painting in a black (#2F2C2A)
            /// frame". Named "black painting", the image model painted the canvas black.
            /// </summary>
            /// <param name="label">Its name.</param>
            /// <param name="color">Its color.</param>
            public static string Framed(string label, string color)
            {
                return $"{label} in a {color} frame";
            }

            /// <summary>The part of a picture whose color it is, for <see cref="KeepsColor"/>: "painting's frame".</summary>
            /// <param name="label">The picture's name.</param>
            public static string FrameOf(string label)
            {
                return $"{label}'s frame";
            }

            /// <summary>One object keeping its color, for <see cref="KeptColors"/>.</summary>
            /// <param name="label">The object's name.</param>
            /// <param name="color">Its color in words.</param>
            public static string KeepsColor(string label, string color)
            {
                return $"the {label} stays {color}";
            }

            /// <summary>After an appliance's description: it stays a plain, modern appliance whatever the style.</summary>
            public const string Appliance = ", a plain modern appliance in this color, not styled";

            /// <summary>
            /// The user's own extra instructions (such as the light), right after the style: said at the end of the
            /// prompt, "warm evening light" was ignored.
            /// </summary>
            /// <param name="instructions">Their words.</param>
            public static string Extra(string instructions)
            {
                return $"The photo must also show: {instructions}.";
            }

            /// <summary>
            /// Said last, after the objects: every color stays as listed (a white bookcase came out in wood). It names no
            /// material: a version that said "even where the style suggests wood" turned a white wardrobe and a beige
            /// headboard into wood.
            /// </summary>
            public const string KeepColors =
                "Every object keeps exactly the color listed for it and shown in the render.";

            /// <summary>Where the camera is.</summary>
            public const string Camera = "The camera stands at the middle of the near wall at eye height, looking straight at the far wall.";

            /// <summary>Where the camera is when it stands at the spot the photo the plan was read from was taken.</summary>
            /// <param name="fromLeft">How far from the left wall, in cm.</param>
            /// <param name="fromFar">How far from the far wall, in cm.</param>
            public static string SpotCamera(string fromLeft, string fromFar)
            {
                return $"The camera stands {fromLeft} cm from the left wall and {fromFar} cm from the far wall at eye height, looking towards the middle of the far wall.";
            }

            /// <summary>
            /// Where the camera is when it stands in a near corner, and which wall shows on which side of the photo. The
            /// walls keep the names they have seen from the middle of the near wall, which every distance uses.
            /// </summary>
            /// <param name="left">Whether it stands in the near left corner (else the near right one).</param>
            public static string CornerCamera(bool left)
            {
                var (stands, looks, onLeft, onRight) = left
                    ? ("left", "right", "far wall", "right wall")
                    : ("right", "left", "left wall", "far wall");

                return $"The camera stands in the near {stands} corner at eye height, looking diagonally across the room towards " +
                    $"the far {looks} corner, so the {onLeft} fills the left of the photo and the {onRight} its right. The left, " +
                    "right, near and far walls below are named as seen from the middle of the near wall, not by the photo's sides.";
            }

            /// <summary>Before the objects on the floor.</summary>
            public const string ObjectsHeading =
                "In the photo (distances in cm to each object's middle; sizes in cm left to right × front to back × high): ";

            /// <summary>An object on the floor, its color first (the image model kept colors better so).</summary>
            /// <param name="label">Its name.</param>
            /// <param name="color">Its color.</param>
            /// <param name="fromLeft">Its middle's distance from the left wall.</param>
            /// <param name="fromFar">Its middle's distance from the far wall.</param>
            /// <param name="size">Its size.</param>
            public static string Standing(string label, string color, string fromLeft, string fromFar, string size)
            {
                return $"{color} {label}: middle {fromLeft} cm from the left wall and {fromFar} cm from the far wall, {size}";
            }

            /// <summary>An object or opening the camera sees only part of.</summary>
            /// <param name="edges">The photo's edges it crosses, such as "left" and "bottom".</param>
            public static string CutBy(IReadOnlyList<string> edges)
            {
                return $", partly cut off by the {string.Join(" and ", edges)} edge{(edges.Count > 1 ? "s" : "")} of the photo";
            }

            /// <summary>The photo's left edge.</summary>
            public const string LeftEdge = "left";
            /// <summary>The photo's right edge.</summary>
            public const string RightEdge = "right";
            /// <summary>The photo's bottom edge.</summary>
            public const string BottomEdge = "bottom";
            /// <summary>The photo's top edge.</summary>
            public const string TopEdge = "top";

            /// <summary>An object's size.</summary>
            /// <param name="across">Left to right.</param>
            /// <param name="deep">Front to back.</param>
            /// <param name="height">How high.</param>
            public static string Size(string across, string deep, string height)
            {
                return $"{across} × {deep} × {height} cm";
            }

            /// <summary>An L-shaped object's outline: its back run and its corner leg.</summary>
            /// <param name="run">How deep the back run is.</param>
            /// <param name="leg">How wide the corner leg is.</param>
            /// <param name="fromLeft">The leg's middle's distance from the left wall.</param>
            /// <param name="fromFar">The leg's middle's distance from the far wall.</param>
            public static string LShaped(string run, string leg, string fromLeft, string fromFar)
            {
                return $", L-shaped (its back run, across its whole width, is {run} cm deep; its corner leg is {leg} cm wide, its middle " +
                    $"{fromLeft} cm from the left wall and {fromFar} cm from the far wall)";
            }

            /// <summary>A P-shaped object's outline: an L whose leg widens into a chaise at its front end.</summary>
            /// <param name="run">How deep the back run is.</param>
            /// <param name="leg">How wide the corner leg is.</param>
            /// <param name="legLeft">The leg's middle's distance from the left wall.</param>
            /// <param name="legFar">The leg's middle's distance from the far wall.</param>
            /// <param name="chaiseWidth">How wide the chaise is.</param>
            /// <param name="chaiseDepth">How deep the chaise is.</param>
            /// <param name="chaiseLeft">The chaise's middle's distance from the left wall.</param>
            /// <param name="chaiseFar">The chaise's middle's distance from the far wall.</param>
            public static string PShaped(string run, string leg, string legLeft, string legFar, string chaiseWidth, string chaiseDepth, string chaiseLeft, string chaiseFar)
            {
                return $", P-shaped (its back run, across its whole width, is {run} cm deep; its corner leg is {leg} cm wide, its middle {legLeft} cm " +
                    $"from the left wall and {legFar} cm from the far wall; at its front end the leg widens into a chaise {chaiseWidth} × {chaiseDepth} cm, " +
                    $"its middle {chaiseLeft} cm from the left wall and {chaiseFar} cm from the far wall)";
            }

            /// <summary>A round object's outline.</summary>
            public const string RoundForm = ", round seen from above";

            /// <summary>An oval object's outline.</summary>
            public const string OvalForm = ", oval seen from above";

            /// <summary>A selected table shape overrides any shape suggested by its catalog name.</summary>
            public const string TableNameShape = @"\b(?:rectangular|square|circular|round|oval|hexagonal|octagonal)\s+";

            /// <summary>Names the selected tabletop outline in the photo prompt.</summary>
            /// <param name="shape">The shape in words.</param>
            public static string TableTop(string shape)
            {
                return $", with {A(shape)} {shape} tabletop";
            }

            /// <summary>A flat object's size (a rug).</summary>
            /// <param name="across">Left to right.</param>
            /// <param name="deep">Front to back.</param>
            public static string FlatSize(string across, string deep)
            {
                return $"{across} × {deep} cm, flat on the floor";
            }

            /// <summary>An object whose front faces the camera.</summary>
            public const string FacingCamera = "facing the camera";
            /// <summary>Said of an object in a box when the photo sees it from its side.</summary>
            public const string SeenSideOn = "seen side-on";
            /// <summary>Said of a thing in a box hung on a side wall, which the photo sees at an angle.</summary>
            public const string SeenAtAngle = "seen at an angle";
            /// <summary>Said of a kids' table in a box when the view sees its two chairs at its sides.</summary>
            public const string ChairsLeftAndRight = "one small chair at its left and one at its right, no chair in front of it or behind it";
            /// <summary>
            /// Said of a kids' table in a box when the view sees one chair before it and one beyond it. Without this, a later
            /// view copied the chairs at the table's sides from the first photo as well, and drew four.
            /// </summary>
            public const string ChairsNearAndFar = "one small chair in front of it and one behind it, no chair at its left or right";
            /// <summary>The endings of the catalog names of the kids' tables that come with two chairs.</summary>
            public static readonly IReadOnlyList<string> KidsTablesWithChairs = ["table with two small chairs", "table with chairs"];
            /// <summary>Said of a thing in a box hung on the far wall.</summary>
            public const string FacingOnFarWall = "on the far wall, facing the camera";

            /// <summary>
            /// An object's size and how the photo sees it, in its box's description: the box gives where it is, these its
            /// real size and angle, so the image model doesn't fill a box seen at an angle with an object facing it.
            /// </summary>
            /// <param name="width">Its width.</param>
            /// <param name="depth">Its depth, for something standing on the floor; <c>null</c> for a thing on a wall.</param>
            /// <param name="seen">How the photo sees it, such as "facing left, seen side-on"; empty for nothing to say.</param>
            public static string InBox(string width, string? depth, string seen)
            {
                var size = depth is null ? $"{width} cm wide" : $"{width} by {depth} cm";

                return seen.Length == 0 ? $", {size}" : $", {size}, {seen}";
            }
            /// <summary>An object whose front faces the far wall.</summary>
            public const string FacingAway = "facing the far wall";
            /// <summary>An object whose front faces right.</summary>
            public const string FacingRight = "facing right";
            /// <summary>An object whose front faces left.</summary>
            public const string FacingLeft = "facing left";
            /// <summary>An object whose front faces the near wall (a corner view, where "the camera" is to one side).</summary>
            public const string FacingNearWall = "facing the near wall";
            /// <summary>An object whose front faces the right wall (a corner view).</summary>
            public const string FacingRightWall = "facing the right wall";
            /// <summary>An object whose front faces the left wall (a corner view).</summary>
            public const string FacingLeftWall = "facing the left wall";

            /// <summary>Before the windows and doors.</summary>
            public const string OpeningsHeading = "Windows and doors, and no others: ";

            /// <summary>Where a window or door on the far wall is.</summary>
            /// <param name="fromLeft">Its middle's distance from the left wall.</param>
            public static string OnFarWall(string fromLeft)
            {
                return $"on the far wall, its middle {fromLeft} cm from the left wall";
            }

            /// <summary>Where a window or door on a side wall is.</summary>
            /// <param name="left">Whether it is the left wall.</param>
            /// <param name="fromFar">Its middle's distance from the far wall.</param>
            public static string OnSideWall(bool left, string fromFar)
            {
                return $"on the {(left ? "left" : "right")} wall, its middle {fromFar} cm from the far wall";
            }

            /// <summary>A window or door.</summary>
            /// <param name="label">Its name.</param>
            /// <param name="color">Its color.</param>
            /// <param name="where">Which wall, and where along it.</param>
            /// <param name="width">Its width.</param>
            /// <param name="height">Its height.</param>
            /// <param name="bottom">Its bottom's height above the floor.</param>
            public static string Opening(string label, string color, string where, string width, string height, string bottom)
            {
                return $"{color} {label}, {where}, {width} cm wide and {height} cm high, its bottom {bottom} cm above the floor";
            }

            /// <summary>The list of things hung on the walls in view.</summary>
            public const string MountedHeading = "Hung on the walls, and nothing else: ";

            /// <summary>A thing hung on a wall: a painting, a mirror, a wall TV, an upper cabinet, a shelf or a hood.</summary>
            /// <param name="name">It in words, with its color (see <see cref="Framed"/> for pictures).</param>
            /// <param name="where">Which wall, and where along it.</param>
            /// <param name="width">Its width.</param>
            /// <param name="height">Its height.</param>
            /// <param name="bottom">Its bottom's height above the floor.</param>
            /// <param name="depth">How far it sticks out from the wall.</param>
            public static string Mounted(string name, string where, string width, string height, string bottom, string depth)
            {
                return $"{name}, {where}, {width} cm wide and {height} cm high, its bottom {bottom} cm above the floor, sticking out {depth} cm";
            }

            /// <summary>Where a window, door or hung thing is on a wall facing the camera, in front of the far wall (rooms that aren't rectangles).</summary>
            /// <param name="fromFar">The wall's distance in front of the far wall.</param>
            /// <param name="fromLeft">Its middle's distance from the left wall.</param>
            public static string OnStepWall(string fromFar, string fromLeft)
            {
                return $"on the wall facing the camera {fromFar} cm in front of the far wall, its middle {fromLeft} cm from the left wall";
            }

            /// <summary>Where a window, door or hung thing is on a side wall of a room that isn't a rectangle.</summary>
            /// <param name="left">Whether the wall is on the photo's left.</param>
            /// <param name="wallFromLeft">The wall's distance from the left wall.</param>
            /// <param name="fromFar">Its middle's distance from the far wall.</param>
            public static string OnSideWallAt(bool left, string wallFromLeft, string fromFar)
            {
                return $"on the {(left ? "left-hand" : "right-hand")} wall {wallFromLeft} cm from the left wall, its middle {fromFar} cm from the far wall";
            }

            /// <summary>The walls of a room that isn't a rectangle, besides the far wall, as the photo sees them.</summary>
            /// <param name="walls">Each wall in words.</param>
            public static string Shape(string walls)
            {
                return $"The room is not a plain rectangle; besides the far wall, the walls in view are: {walls}.";
            }

            /// <summary>A wall facing the camera in front of the far wall.</summary>
            /// <param name="fromFar">Its distance in front of the far wall.</param>
            /// <param name="from">Where it starts, from the left wall.</param>
            /// <param name="to">Where it ends, from the left wall.</param>
            public static string StepWall(string fromFar, string from, string to)
            {
                return $"a wall facing the camera {fromFar} cm in front of the far wall, from {from} to {to} cm from the left wall";
            }

            /// <summary>A side wall of a room that isn't a rectangle.</summary>
            /// <param name="left">Whether it faces right (it is on the photo's left side of the floor).</param>
            /// <param name="fromLeft">Its distance from the left wall.</param>
            /// <param name="from">Where it starts, from the far wall.</param>
            /// <param name="to">Where it ends, from the far wall.</param>
            public static string SideWall(bool left, string fromLeft, string from, string to)
            {
                return $"a {(left ? "left-hand" : "right-hand")} wall {fromLeft} cm from the left wall, from {from} to {to} cm from the far wall";
            }

            /// <summary>An area of the floor in its own material and color.</summary>
            /// <param name="floor">Its material in words (see <see cref="FloorWords"/>).</param>
            /// <param name="color">Its color in words.</param>
            /// <param name="across">How wide it is, as the photo sees it, in cm.</param>
            /// <param name="deep">How deep it is, in cm.</param>
            /// <param name="fromLeft">Its middle's distance from the left wall, in cm.</param>
            /// <param name="fromFar">Its middle's distance from the far wall, in cm.</param>
            public static string FloorZone(string floor, string color, string across, string deep, string fromLeft, string fromFar)
            {
                return $"Part of the floor is {floor} in {color}: an area {across} cm wide and {deep} cm deep, its middle {fromLeft} cm " +
                    $"from the left wall and {fromFar} cm from the far wall, flush with the rest of the floor.";
            }

            /// <summary>An area of a wall in its own finish and color.</summary>
            /// <param name="where">Where its middle is, such as "on the far wall, its middle 120 cm from the left wall".</param>
            /// <param name="look">Its finish and color, such as "exposed brick in terracotta (#B5654A)".</param>
            /// <param name="width">Its width, in cm.</param>
            /// <param name="bottom">How high its bottom is, in cm.</param>
            /// <param name="top">How high its top is, in cm.</param>
            public static string WallZone(string where, string look, string width, string bottom, string top)
            {
                return $"Part of a wall, {where}, is {look}: an area {width} cm wide from {bottom} cm to {top} cm above the floor, flat on the wall.";
            }

            /// <summary>The words for a thing a wall of the room partly hides from the camera.</summary>
            public const string PartlyHidden = ", partly hidden behind a corner of the room";

            /// <summary>A floor material in words.</summary>
            /// <param name="type">The floor type.</param>
            /// <param name="material">What it is made of within its type (see <see cref="Domain.Constants.Plans.FloorMaterials"/>); empty for any.</param>
            public static string FloorWords(FloorType type, string material = "")
            {
                if (material.Length == 0)
                {
                    return type switch
                    {
                        FloorType.Parquet => "herringbone wooden parquet",
                        FloorType.Tiles => "ceramic floor tiles",
                        FloorType.Stone => "large stone slabs",
                        FloorType.Concrete => "polished concrete",
                        FloorType.Carpet => "wall-to-wall carpet",
                        FloorType.Vinyl => "vinyl plank flooring",
                        _ => "wooden plank flooring",
                    };
                }

                return type switch
                {
                    FloorType.Parquet => $"herringbone {material} parquet",
                    FloorType.Tiles => $"{material} floor tiles",
                    FloorType.Stone => $"large {material} slabs",
                    FloorType.Concrete => material,
                    FloorType.Carpet => $"{material} wall-to-wall carpet",
                    FloorType.Vinyl => $"{material} vinyl plank flooring",
                    _ => $"{material} wooden plank flooring",
                };
            }

            /// <summary>An object's sheen as a word said before its material: "matte", "satin-finish", "high-gloss".</summary>
            /// <param name="sheen">The sheen.</param>
            public static string SheenWords(Sheen sheen)
            {
                return sheen switch
                {
                    Sheen.Satin => "satin-finish",
                    Sheen.Gloss => "high-gloss",
                    _ => "matte",
                };
            }

            /// <summary>
            /// Painted walls in their color with the paint's sheen, as the walls' own words ("painted in high-gloss lacquered
            /// sage green"), so the image model doesn't miss it; plain "painted" for matte paint, as the walls always said.
            /// </summary>
            /// <param name="sheen">The paint's sheen.</param>
            /// <param name="color">The color, as words and its code.</param>
            public static string Painted(PaintSheen sheen, string color)
            {
                return sheen switch
                {
                    PaintSheen.Eggshell => $"painted in soft eggshell-finish {color}",
                    PaintSheen.Satin => $"painted in satin-finish {color} with a gentle sheen",
                    PaintSheen.Gloss => $"painted in high-gloss lacquered {color} that reflects the light",
                    _ => $"painted {color}",
                };
            }
        }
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

        /// <summary>The width of a view cut from the photo.</summary>
        public const int ViewWidth = 1024;

        /// <summary>The height of a view cut from the photo.</summary>
        public const int ViewHeight = 768;

        /// <summary>The tilt of the first view, the room's photo: a little down, as a photographer holds the camera.</summary>
        public const double FrontPitch = -8;

        /// <summary>The lens of the first view, across its height, in degrees.</summary>
        public const double FrontFov = 60;

        /// <summary>The narrowest lens a saved view may have, across its height.</summary>
        public const double MinFov = 35;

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

        /// <summary>A photo's look (exact or realistic) that doesn't exist.</summary>
        public const string UnknownPhotoLook = "Choose the exact layout or a realistic photo.";

        /// <summary>A 3D view for a photo that is missing or too large.</summary>
        public const string GuideImage = "The 3D view of the room didn't arrive. Try again.";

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
