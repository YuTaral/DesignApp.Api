namespace DesignApp.Domain;

/// <summary>
/// Every fixed value of the domain in one place: the rules' limits and the messages shown when a
/// rule is broken. Other layers read the limits from here too, so they never drift apart.
/// </summary>
public static partial class Constants
{
    /// <summary>Limits of a design.</summary>
    public static class Designs
    {
        /// <summary>The longest allowed design name, after trimming.</summary>
        public const int MaxNameLength = 80;

        /// <summary>The longest allowed description, after trimming.</summary>
        public const int MaxDescriptionLength = 300;

        /// <summary>The most rooms one design can hold.</summary>
        public const int MaxRooms = 20;
    }

    /// <summary>Limits of a floor of rooms.</summary>
    public static class Floors
    {
        /// <summary>The longest allowed floor name, after trimming.</summary>
        public const int MaxNameLength = 80;

        /// <summary>The most rooms one floor can hold.</summary>
        public const int MaxRooms = 30;

        /// <summary>The most floors one design can have.</summary>
        public const int MaxPerDesign = 20;

        /// <summary>The gap left between neighbouring rooms, their shared wall, in centimetres.</summary>
        public const double WallGap = 14;

        /// <summary>How far from the floor's origin a room may be, in centimetres.</summary>
        public const double MaxPosition = 100_000;
    }

    /// <summary>Limits of the system log, whose entries are cut to fit rather than refused.</summary>
    public static class SystemLogs
    {
        /// <summary>The longest source (the exception's type name).</summary>
        public const int MaxSourceLength = 200;

        /// <summary>The longest message.</summary>
        public const int MaxMessageLength = 1000;

        /// <summary>The longest details text (the exception with its stack trace).</summary>
        public const int MaxDetailsLength = 8000;

        /// <summary>The longest request path.</summary>
        public const int MaxPathLength = 300;

        /// <summary>The longest account id.</summary>
        public const int MaxUserIdLength = 128;

        /// <summary>The longest HTTP method name, trace id and similar short text.</summary>
        public const int MaxShortLength = 64;

        /// <summary>How many days an entry is kept before the cleanup deletes it.</summary>
        public const int RetentionDays = 30;
    }

    /// <summary>Limits of a room photo and its photos to choose from.</summary>
    public static class Rooms
    {
        /// <summary>The longest note of a photo to choose from: its view's name, or the change the user asked the AI for.</summary>
        public const int MaxTakeNoteLength = 500;

        /// <summary>
        /// The furthest a 360-degree photo's start may turn from its middle, in degrees: its first view (80 degrees wide)
        /// stays clear of the seam behind.
        /// </summary>
        public const double MaxPanoramaStartYaw = 120;
    }

    /// <summary>Colors and paint references.</summary>
    public static class Colors
    {
        /// <summary>The first character of every color.</summary>
        public const char Prefix = '#';

        /// <summary>The length of a "#RRGGBB" color.</summary>
        public const int Length = 7;

        /// <summary>The color used when one can't be read: a neutral gray.</summary>
        public const string Fallback = "#808080";

        /// <summary>Separates a paint reference's palette from the paint (<c>ral-classic/9010</c>).</summary>
        public const char PaintSeparator = '/';
    }

    /// <summary>Limits of a room the user builds from scratch: its walls and the objects placed in it.</summary>
    public static class Plans
    {
        /// <summary>The longest plan name, after trimming.</summary>
        public const int MaxNameLength = 80;

        /// <summary>The shortest wall, in metres.</summary>
        public const double MinWallMetres = 1;

        /// <summary>The longest wall, in metres.</summary>
        public const double MaxWallMetres = 30;

        /// <summary>The lowest ceiling, in metres.</summary>
        public const double MinHeightMetres = 2;

        /// <summary>The highest ceiling, in metres.</summary>
        public const double MaxHeightMetres = 6;

        /// <summary>The most objects one room may hold.</summary>
        public const int MaxItems = 60;

        /// <summary>The longest object name.</summary>
        public const int MaxLabelLength = 60;

        /// <summary>The smallest object side, in centimetres.</summary>
        public const double MinItemCentimetres = 1;

        /// <summary>The largest object side, in centimetres.</summary>
        public const double MaxItemCentimetres = 3000;

        /// <summary>Objects turn in quarter turns, in degrees.</summary>
        public const int RotationStep = 90;

        /// <summary>How deep an L-shaped object's runs are, as a share of its smaller side.</summary>
        public const double LegShare = 0.5;

        /// <summary>How wide a P-shaped object's chaise is, as a multiple of how deep its runs are (at most its width).</summary>
        public const double ChaiseShare = 1.7;

        /// <summary>How deep a P-shaped object's runs are, as a share of its smaller side (thinner than an L's, so its leg has length).</summary>
        public const double PLegShare = 0.4;

        /// <summary>The smallest part of an L- or P-shaped object (its run, leg or chaise), in centimetres.</summary>
        public const double MinPartCentimetres = 20;

        /// <summary>Maximum length of one product-specific photo instruction.</summary>
        public const int MaxPhotoInstructions = 200;

        /// <summary>The most decorations one object may have.</summary>
        public const int MaxDecorations = 8;

        /// <summary>The longest name of one decoration.</summary>
        public const int MaxDecorationLength = 60;

        /// <summary>The longest name of an object's material, such as "velvet".</summary>
        public const int MaxMaterialLength = 40;

        /// <summary>A built room's walls' color when none is known: a warm off-white.</summary>
        public const string DefaultWallColor = "#E8E2D6";

        /// <summary>A built room's floor color when none is known: a light oak.</summary>
        public const string DefaultFloorColor = "#B89B7A";

        /// <summary>A built room's ceiling color until the user picks one: a soft white.</summary>
        public const string CeilingColor = "#FAFAF7";

        /// <summary>A built room's trim color (skirting, mouldings, casings) until the user picks one: a warm white.</summary>
        public const string TrimColor = "#F4F1EA";

        /// <summary>A built room's exposed beams' color until the user picks one: an oak.</summary>
        public const string BeamColor = "#8B6A4A";

        /// <summary>How high wainscoting and the dado rail on top of it reach, in centimetres.</summary>
        public const double WainscotHeight = 90;

        /// <summary>How far below the ceiling a picture rail runs, in centimetres.</summary>
        public const double PictureRailDrop = 30;

        /// <summary>How high a window's bottom usually is above the floor, in centimetres.</summary>
        public const double WindowSill = 90;

        /// <summary>
        /// The words naming something that gives light, in an object's name or a decoration: a wall sconce, a table lamp,
        /// under-cabinet lights.
        /// </summary>
        public const string LightWords = @"\b(lamps?|lights?|sconces?|chandeliers?|lanterns?)\b";

        /// <summary>
        /// The words naming fitted cabinetry in an object's name: kitchen units and cabinets, an island, a vanity; not a mirror
        /// cabinet, whose front is its mirror.
        /// </summary>
        public const string CabinetWords = @"^(?!.*\bmirror).*\b(cabinets?|units?|vanity|vanities|island|dishwasher|oven tower|drawers)\b";

        /// <summary>
        /// What a floor of each type can be made of (its species, stone or kind), as the prompt names it; a floor's material
        /// is one of its type's, or empty for any.
        /// </summary>
        public static readonly IReadOnlyDictionary<FloorType, IReadOnlyList<string>> FloorMaterials = new Dictionary<FloorType, IReadOnlyList<string>>
        {
            [FloorType.Wood] = ["oak", "white oak", "walnut", "ash", "maple", "teak", "reclaimed pine"],
            [FloorType.Parquet] = ["oak", "smoked oak", "walnut"],
            [FloorType.Tiles] = ["porcelain", "ceramic", "zellige", "terracotta", "encaustic cement"],
            [FloorType.Stone] = ["Carrara marble", "Calacatta marble", "travertine", "limestone", "slate", "terrazzo", "granite"],
            [FloorType.Concrete] = ["polished concrete", "microcement", "raw concrete"],
            [FloorType.Carpet] = ["wool", "sisal", "jute", "nylon"],
            [FloorType.Vinyl] = ["wood-look", "stone-look"],
        };

        /// <summary>Whether a floor material is one of its type's, or empty (any).</summary>
        /// <param name="type">The floor type.</param>
        /// <param name="material">The material.</param>
        public static bool IsFloorMaterial(FloorType type, string material)
        {
            return material.Length == 0 || (FloorMaterials.TryGetValue(type, out var known) && known.Contains(material));
        }

        /// <summary>The word naming a kitchen sink unit in an object's name.</summary>
        public const string SinkWords = @"\bsink\b";

        /// <summary>The words naming a ceramic apron-front sink, whatever sink the room is fitted with.</summary>
        public const string ApronSinkWords = @"\b(butler|belfast) sink\b";

        /// <summary>The words naming a bathroom vanity (with its basin) in an object's name.</summary>
        public const string VanityWords = @"\b(vanity|vanities)\b";

        /// <summary>How far apart recessed spotlights are in a row or grid, in centimetres (a spotlights object spans them).</summary>
        public const double SpotSpacing = 120;

        /// <summary>How far apart the spot heads on a track light are, in centimetres.</summary>
        public const double TrackHeadSpacing = 50;

        /// <summary>How high a new object hung on a wall usually starts above the floor, in centimetres.</summary>
        public const double MountedElevation = 140;

        /// <summary>The most an object hung on a wall may stick out into the room, in centimetres.</summary>
        public const double MaxMountedDepth = 70;

        /// <summary>The most modules (columns) a fitted kitchen may have along its run.</summary>
        public const int MaxKitchenColumns = 16;

        /// <summary>The narrowest a fitted kitchen's module may be, in centimetres.</summary>
        public const double MinKitchenColumnCentimetres = 15;

        /// <summary>The widest a fitted kitchen's module may be, in centimetres.</summary>
        public const double MaxKitchenColumnCentimetres = 200;

        /// <summary>How far a fitted kitchen's modules may differ from its width, in centimetres (rounding).</summary>
        public const double KitchenWidthToleranceCentimetres = 1;

        /// <summary>The lowest a row of wall cabinets may be set to, in centimetres.</summary>
        public const double MinKitchenWallRowCentimetres = 20;

        /// <summary>The highest a row of wall cabinets may be set to, in centimetres.</summary>
        public const double MaxKitchenWallRowCentimetres = 120;

        /// <summary>How far a window or door may reach past its wall's ends or the ceiling (rounding), in centimetres.</summary>
        public const double WallTolerance = 1;

        /// <summary>The most corners a room's outline may have.</summary>
        public const int MaxCorners = 20;

        /// <summary>The shortest wall of a room's outline, in centimetres.</summary>
        public const double MinWallSegmentCentimetres = 20;
    }

    /// <summary>
    /// The object styles' file (see <see cref="Objects.ObjectStyles"/>), and the styles the code treats specially. Every
    /// other style is data only: it lives in <c>Data/object-styles.json</c>, not here.
    /// </summary>
    public static class Styles
    {
        /// <summary>The embedded file's resource name.</summary>
        public const string Resource = "DesignApp.Domain/object-styles.json";

        /// <summary>The file's group of design styles.</summary>
        public const string DesignGroup = "designStyles";

        /// <summary>The file's group of piece styles.</summary>
        public const string PieceGroup = "pieceStyles";

        /// <summary>The file's group of construction styles.</summary>
        public const string ConstructionGroup = "constructionStyles";

        /// <summary>A style's words, when it also has words by label.</summary>
        public const string WordsField = "words";

        /// <summary>A style's own words on some objects, by their label.</summary>
        public const string ByLabelField = "byLabel";

        /// <summary>The file isn't in the assembly.</summary>
        public const string Missing = "The object styles file is missing from DesignApp.Domain.";

        /// <summary>A style listed twice.</summary>
        /// <param name="name">The style.</param>
        public static string Twice(string name)
        {
            return $"The object style '{name}' is listed twice in object-styles.json.";
        }

        /// <summary>The <c>AsymmetricBookcase</c> style.</summary>
        public const string AsymmetricBookcase = nameof(AsymmetricBookcase);

        /// <summary>The <c>BeveledFrame</c> style.</summary>
        public const string BeveledFrame = nameof(BeveledFrame);

        /// <summary>The <c>BoxFrameStool</c> style.</summary>
        public const string BoxFrameStool = nameof(BoxFrameStool);

        /// <summary>The <c>BridgeSink</c> style.</summary>
        public const string BridgeSink = nameof(BridgeSink);

        /// <summary>The <c>CageShade</c> style.</summary>
        public const string CageShade = nameof(CageShade);

        /// <summary>The <c>CaneTilt</c> style.</summary>
        public const string CaneTilt = nameof(CaneTilt);

        /// <summary>The <c>CasementWindow</c> style.</summary>
        public const string CasementWindow = nameof(CasementWindow);

        /// <summary>The <c>ChannelBack</c> style.</summary>
        public const string ChannelBack = nameof(ChannelBack);

        /// <summary>The <c>ChanneledCushion</c> style.</summary>
        public const string ChanneledCushion = nameof(ChanneledCushion);

        /// <summary>The <c>ConeShade</c> style.</summary>
        public const string ConeShade = nameof(ConeShade);

        /// <summary>The <c>DiamondRug</c> style.</summary>
        public const string DiamondRug = nameof(DiamondRug);

        /// <summary>The <c>DrawerMedia</c> style.</summary>
        public const string DrawerMedia = nameof(DrawerMedia);

        /// <summary>The <c>DrumShade</c> style.</summary>
        public const string DrumShade = nameof(DrumShade);

        /// <summary>The <c>FloatingShelf</c> style.</summary>
        public const string FloatingShelf = nameof(FloatingShelf);

        /// <summary>The <c>FlutedWardrobe</c> style.</summary>
        public const string FlutedWardrobe = nameof(FlutedWardrobe);

        /// <summary>The <c>GlobeShade</c> style.</summary>
        public const string GlobeShade = nameof(GlobeShade);

        /// <summary>The <c>HandlelessFront</c> style.</summary>
        public const string HandlelessFront = nameof(HandlelessFront);

        /// <summary>The <c>LinedBasket</c> style.</summary>
        public const string LinedBasket = nameof(LinedBasket);

        /// <summary>The <c>LinedNiche</c> style.</summary>
        public const string LinedNiche = nameof(LinedNiche);

        /// <summary>The <c>PedestalDesk</c> style.</summary>
        public const string PedestalDesk = nameof(PedestalDesk);

        /// <summary>The <c>PlainNiche</c> style.</summary>
        public const string PlainNiche = nameof(PlainNiche);

        /// <summary>The <c>PleatedShade</c> style.</summary>
        public const string PleatedShade = nameof(PleatedShade);

        /// <summary>The <c>RaisedPlanter</c> style.</summary>
        public const string RaisedPlanter = nameof(RaisedPlanter);

        /// <summary>The <c>RomanClock</c> style.</summary>
        public const string RomanClock = nameof(RomanClock);

        /// <summary>The <c>SashWindow</c> style.</summary>
        public const string SashWindow = nameof(SashWindow);

        /// <summary>The <c>ShakerDoor</c> style.</summary>
        public const string ShakerDoor = nameof(ShakerDoor);

        /// <summary>The <c>SlabWardrobe</c> style.</summary>
        public const string SlabWardrobe = nameof(SlabWardrobe);

        /// <summary>The <c>SoundbarScreen</c> style.</summary>
        public const string SoundbarScreen = nameof(SoundbarScreen);

        /// <summary>The <c>TierShelf</c> style.</summary>
        public const string TierShelf = nameof(TierShelf);

        /// <summary>The <c>TransomWindow</c> style.</summary>
        public const string TransomWindow = nameof(TransomWindow);

        /// <summary>The <c>TrimlessSpot</c> style.</summary>
        public const string TrimlessSpot = nameof(TrimlessSpot);

        /// <summary>The <c>WaterfallIsland</c> style.</summary>
        public const string WaterfallIsland = nameof(WaterfallIsland);

        /// <summary>The <c>WorkstationSink</c> style.</summary>
        public const string WorkstationSink = nameof(WorkstationSink);
    }

    /// <summary>Limits of a product users upload from a photo to share.</summary>
    public static class Products
    {
        /// <summary>The longest product name.</summary>
        public const int MaxNameLength = 60;

        /// <summary>The longest name of what a product is made of.</summary>
        public const int MaxMaterialLength = 40;

        /// <summary>The longest notes of a product.</summary>
        public const int MaxNotesLength = 300;

        /// <summary>The smallest a product's side may be, in centimetres.</summary>
        public const double MinSize = 2;

        /// <summary>The biggest a product's side may be, in centimetres.</summary>
        public const double MaxSize = 400;

        /// <summary>The most products one user may upload.</summary>
        public const int MaxPerOwner = 100;
    }

    /// <summary>The messages shown when a domain rule is broken.</summary>
    public static class Messages
    {
        /// <summary>A design name that is empty or too long.</summary>
        public static readonly string NameLength = $"Design name must be 1 to {Designs.MaxNameLength} characters.";

        /// <summary>A description that is too long.</summary>
        public static readonly string DescriptionLength = $"The description can be at most {Designs.MaxDescriptionLength} characters.";

        /// <summary>A room of another user.</summary>
        public const string NotYourRoom = "Designs can only hold your own rooms.";

        /// <summary>A room added twice to one design.</summary>
        public const string RoomAlreadyInThisDesign = "This room is already in the design.";

        /// <summary>A room added to a design that is full.</summary>
        public static readonly string DesignFull = $"A design can hold at most {Designs.MaxRooms} rooms.";

        /// <summary>A room that isn't in the design.</summary>
        public const string RoomNotInDesign = "This room isn't in the design.";

        /// <summary>Removing the last room of a design.</summary>
        public const string LastRoom = "A design needs at least one room. Delete the design instead.";

        /// <summary>A floor name that is empty or too long.</summary>
        public static readonly string FloorName = $"Floor name must be 1 to {Floors.MaxNameLength} characters.";

        /// <summary>A floor with too many rooms.</summary>
        public static readonly string FloorFull = $"A floor can hold at most {Floors.MaxRooms} rooms.";

        /// <summary>One room listed twice on a floor.</summary>
        public const string RoomTwiceOnFloor = "This room is already on the floor.";

        /// <summary>A room placed out of bounds or turned by other than a quarter.</summary>
        public const string FloorPlace = "That place on the floor isn't allowed.";

        /// <summary>A built room of another user, or one that doesn't exist.</summary>
        public const string NotYourFloorRoom = "Floors can only hold your own rooms.";

        /// <summary>A room that is on another floor.</summary>
        public const string RoomOnAnotherFloor = "This room is on another floor. Take it off there first.";

        /// <summary>One floor more than allowed.</summary>
        public static readonly string TooManyFloors = $"A design can have at most {Floors.MaxPerDesign} floors.";

        /// <summary>The design a floor is for isn't the user's.</summary>
        public const string FloorDesignMissing = "Choose one of your designs for the floor.";

        /// <summary>A room of another design can't go on a floor.</summary>
        public const string RoomInAnotherDesign = "This room belongs to another design.";

        /// <summary>A built room's walls outside the allowed sizes.</summary>
        public static readonly string PlanWalls =
            $"Walls are {Plans.MinWallMetres} to {Plans.MaxWallMetres} m long, and the ceiling {Plans.MinHeightMetres} to {Plans.MaxHeightMetres} m high.";

        /// <summary>A built room's name that is too long.</summary>
        public static readonly string PlanName = $"A room's name has at most {Plans.MaxNameLength} characters.";

        /// <summary>Too many objects in a built room.</summary>
        public static readonly string PlanItems = $"A room holds at most {Plans.MaxItems} objects.";

        /// <summary>An object without a usable name.</summary>
        public static readonly string PlanItemLabel = $"Give each object a name of up to {Plans.MaxLabelLength} characters.";

        /// <summary>An object with a side outside the allowed range.</summary>
        public static readonly string PlanItemSize = $"An object's sides are {Plans.MinItemCentimetres} to {Plans.MaxItemCentimetres} cm.";

        /// <summary>An object that isn't turned in quarter turns, or has no valid position or shape.</summary>
        public const string PlanItemPlacement = "An object has a position, a known shape and a turn of 0, 90, 180 or 270 degrees.";

        /// <summary>A window, door or hung object that isn't on a wall, or a floor object that is.</summary>
        public const string PlanWallPlacement = "Windows, doors and things hung on walls go on one of the room's walls, and other objects stand on the floor.";

        /// <summary>A hung object that sticks out too far.</summary>
        public static readonly string PlanMountedDepth = $"Something hung on a wall sticks out at most {Plans.MaxMountedDepth:0} cm.";

        /// <summary>A room outline that isn't a valid room.</summary>
        public static readonly string PlanOutline =
            $"A room's walls must run straight across or down the plan and turn at right angles, each at least {Plans.MinWallSegmentCentimetres:0} cm " +
            $"long and none crossing another, with at most {Plans.MaxCorners} corners and the room {Plans.MinWallMetres} to {Plans.MaxWallMetres} m across.";

        /// <summary>An object's material is named too long.</summary>
        public static readonly string PlanItemMaterial = $"Name an object's material in up to {Plans.MaxMaterialLength} characters.";

        /// <summary>A worktop on something that isn't a floor unit, or without a material, or with a backsplash not in the list.</summary>
        public static readonly string PlanWorktop =
            $"Only a kitchen unit on the floor has a worktop, with a material named in up to {Plans.MaxMaterialLength} characters and a backsplash from the list.";

        /// <summary>A fitted kitchen on something that isn't a plain floor block, or with modules that don't fit.</summary>
        public static readonly string PlanKitchen =
            $"Only a plain block on the floor can be a fitted kitchen, with 1 to {Plans.MaxKitchenColumns} modules of {Plans.MinKitchenColumnCentimetres:0} to " +
            $"{Plans.MaxKitchenColumnCentimetres:0} cm from the lists; a tall module has nothing above or beside it on the wall, nothing stands on a hob, the modules add up to its width, a second row of wall cabinets " +
            $"stands on a first row of cabinets or open shelves, and a row is {Plans.MinKitchenWallRowCentimetres:0} to {Plans.MaxKitchenWallRowCentimetres:0} cm high (or automatic).";

        /// <summary>A covering on something that isn't a window, or one not in the lists, or with too long a fabric.</summary>
        public static readonly string PlanCovering =
            $"Only a window has curtains or blinds, of the kinds and lengths offered, with a fabric named in up to {Plans.MaxMaterialLength} characters.";

        /// <summary>A ceiling light placed on a wall, raised, or with decorations.</summary>
        public const string PlanCeilingLight = "A ceiling light hangs from the ceiling: it isn't on a wall, starts at the ceiling and has no decorations.";

        /// <summary>A floor or wall area whose material isn't a floor type or wall finish, or that has decorations.</summary>
        public const string PlanZoneMaterial = "A floor area needs a floor material (such as Tiles), and a wall area a wall finish (such as Brick); neither has decorations.";

        /// <summary>The photo instructions exceed the product limit.</summary>
        public static readonly string PlanItemInstructions = $"Use up to {Plans.MaxPhotoInstructions} characters for product photo instructions.";

        /// <summary>An object's decorations are too many, too long, empty or repeated.</summary>
        public static readonly string PlanItemDecorations =
            $"An object may have up to {Plans.MaxDecorations} different decorations, each named in up to {Plans.MaxDecorationLength} characters.";

        /// <summary>A corner object's parts don't fit it.</summary>
        public static readonly string PlanItemParts =
            $"The parts of a corner object must each be at least {Plans.MinPartCentimetres:0} cm and fit inside it, and a chaise at least as wide as the leg.";

        /// <summary>An object's outline doesn't suit its shape.</summary>
        public const string PlanItemForm = "Only sofas, tables and cabinets can be L-shaped. Only sofas can be P-shaped. Custom tabletop outlines are only available for tables.";
        /// <summary>A square or circular tabletop has unequal dimensions.</summary>
        public const string PlanTableEqualSides = "A square or circular tabletop must have equal width and depth.";

        /// <summary>A window, door or hung object that doesn't fit on its wall.</summary>
        /// <param name="label">Its name.</param>
        public static string PlanWallItem(string label)
        {
            return $"The {label} doesn't fit on its wall: keep it between the wall's ends and under the ceiling.";
        }

        /// <summary>A floor type or view that isn't one of the choices.</summary>
        public const string PlanLook = "Choose one of the floor types and one of the room's walls to look at.";

        /// <summary>A built room's wall finish, ceiling light or time of day isn't one of the choices.</summary>
        public const string PlanFinish = "Choose one of the wall finishes, ceiling lights and times of day.";

        /// <summary>A wall in its own finish that isn't one of the room's walls, or is given twice.</summary>
        public const string PlanOwnWalls = "Each wall in its own finish must be one of the room's walls, once.";

        /// <summary>A built room's ceiling style, moulding, wainscoting or casing isn't one of the choices, or a moulding is given twice.</summary>
        public const string PlanDetails = "Choose the ceiling style, mouldings (each once), wainscoting and casings from the lists.";

        /// <summary>A built room's cabinet fronts, handles, hardware, sink, tap, basin or tile pattern isn't one of the choices.</summary>
        public const string PlanFittings = "Choose the cabinet fronts, handles, hardware, sink, tap, basin and tile pattern from the lists.";

        /// <summary>An unsupported object design style.</summary>
        public const string PlanObjectStyle = "Choose an object style from the list.";

        /// <summary>An object's sheen that isn't matte, satin or gloss.</summary>
        public const string PlanSheen = "Choose matte, satin or gloss for an object's sheen.";

        /// <summary>A floor material that isn't one of its floor type's, or a paint sheen that isn't one of the choices.</summary>
        public const string PlanFloorMaterial = "Choose the floor's material from its type's list, and the paint's sheen from the list.";

        /// <summary>An archway with decorations.</summary>
        public const string PlanArchway = "An archway is an opening in the wall: it has no decorations.";

        /// <summary>A built room type or shape that doesn't exist.</summary>
        public const string UnknownRoomType = "Pick the room's type from the list.";

        /// <summary>A room without an id.</summary>
        public const string RoomNeedsId = "A room needs an id.";

        /// <summary>A photo with a zero or negative size.</summary>
        public const string PhotoSize = "Photo dimensions must be positive.";

        /// <summary>Text that isn't a #RRGGBB color.</summary>
        /// <param name="input">The text.</param>
        public static string NotAColor(string? input)
        {
            return $"'{input}' is not a #RRGGBB color.";
        }

        /// <summary>An AI mode that doesn't exist.</summary>
        /// <param name="mode">The mode.</param>
        public static string UnknownAiMode(AiMode mode)
        {
            return $"Unknown AI mode {mode}.";
        }

        /// <summary>A photo to choose from with no storage key, size or note within its limit.</summary>
        public static readonly string TakeFields = $"A photo needs a storage key, a size, and a note of at most {Rooms.MaxTakeNoteLength} characters.";

        /// <summary>Choosing a photo of another room.</summary>
        public const string TakeOfOtherRoom = "That photo belongs to another room.";

        /// <summary>A 360-degree photo with no storage key, or not twice as wide as it is tall.</summary>
        public const string PanoramaFields = "A 360° photo needs a storage key, must be twice as wide as it is tall, and must start facing away from its seam.";

        /// <summary>A 360-degree photo for a room that holds no plan's photos.</summary>
        public const string PanoramaNeedsPlan = "Only a room made in the room builder can have a 360° photo.";

        /// <summary>A product with no usable name, image, owner or category.</summary>
        public static readonly string ProductFields = $"A product needs a name of up to {Products.MaxNameLength} characters, an image and a category.";

        /// <summary>A product with a text that is too long.</summary>
        public static readonly string ProductText = $"A product's material can be up to {Products.MaxMaterialLength} characters and its notes up to {Products.MaxNotesLength}.";

        /// <summary>A product with a shape that can't stand for an uploaded thing.</summary>
        public const string ProductShape = "A product stands on the floor as a block or a round shape, or hangs on a wall as a block.";

        /// <summary>A plan object made from an uploaded product with a bad id or a shape a product can't have.</summary>
        public const string PlanItemProduct = "An object made from an uploaded product must stand on the floor as a block or a round shape, or hang on a wall as a block.";

        /// <summary>A product's selection that doesn't lie inside its photo.</summary>
        public const string ProductSelection = "The marked part of a product's photo must lie inside the photo.";

        /// <summary>A product that doesn't exist or isn't the user's.</summary>
        public const string ProductMissing = "That product isn't yours to change, or it was removed.";

        /// <summary>A product with a side that is too small or too big.</summary>
        public static readonly string ProductSize = $"Each side of a product must be between {Products.MinSize} and {Products.MaxSize} cm.";

    }
}
