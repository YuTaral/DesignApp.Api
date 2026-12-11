namespace DesignApp.Domain;

/// <summary>
/// Every fixed value of the domain in one place: the rules' limits and the messages shown when a
/// rule is broken. Other layers read the limits from here too, so they never drift apart.
/// </summary>
public static class Constants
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

    /// <summary>Which AI a room or plan uses: to read a photo into a plan, describe an object, and make and change photos.</summary>
    public enum AiMode
    {
        /// <summary>The built-in fakes: free, offline and instant.</summary>
        Fake,
        /// <summary>Claude and FLUX on fal.ai: real reading of photos and real photos, at about a cent each.</summary>
        Real,
    }

    /// <summary>The kinds of room the user can build, each with its own list of common objects.</summary>
    public enum RoomType
    {
        /// <summary>A living room.</summary>
        LivingRoom,
        /// <summary>A bedroom.</summary>
        Bedroom,
        /// <summary>A kitchen.</summary>
        Kitchen,
        /// <summary>A bathroom.</summary>
        Bathroom,
        /// <summary>A dining room.</summary>
        DiningRoom,
        /// <summary>A home office.</summary>
        HomeOffice,
        /// <summary>A child's room.</summary>
        KidsRoom,
        /// <summary>An entrance hallway.</summary>
        Hallway,
        /// <summary>A laundry or utility room.</summary>
        Laundry,
        /// <summary>A walk-in closet or dressing room.</summary>
        WalkInCloset,
    }

    /// <summary>How a built room's object is drawn in 3D: a few simple shapes cover everyday furniture.</summary>
    public enum ItemShape
    {
        /// <summary>A plain block: cabinets, wardrobes, shelves, appliances.</summary>
        Box,
        /// <summary>A block with soft edges: ottomans, mattresses, cushions.</summary>
        Rounded,
        /// <summary>A round shape: round tables, stools, bins, pots.</summary>
        Cylinder,
        /// <summary>A seat with a back and arms: sofas and armchairs.</summary>
        Sofa,
        /// <summary>A bed with a headboard.</summary>
        Bed,
        /// <summary>A top on four legs: tables and desks.</summary>
        Table,
        /// <summary>A seat with a back on four legs.</summary>
        Chair,
        /// <summary>A flat piece on the floor: rugs and mats.</summary>
        Rug,
        /// <summary>A plant in a pot.</summary>
        Plant,
        /// <summary>A lamp: a stand with a shade.</summary>
        Lamp,
        /// <summary>A window in a wall: a frame with glass, at a height above the floor.</summary>
        Window,
        /// <summary>A door in a wall, standing on the floor.</summary>
        Door,
        /// <summary>A flat thing hung on a wall: paintings, mirrors, a wall TV.</summary>
        Picture,
        /// <summary>A block hung on a wall: upper kitchen cabinets, wall shelves, a cooker hood, a mirror cabinet.</summary>
        WallBox,
        /// <summary>
        /// An area of the floor in its own material (a <see cref="FloorType"/> name) and color, such as tiles by the
        /// kitchen units: a surface, not furniture.
        /// </summary>
        FloorZone,
        /// <summary>
        /// An area of a wall in its own finish (a <see cref="WallFinish"/> name) and color, such as brick behind the sofa:
        /// a surface, not furniture.
        /// </summary>
        WallZone,
        /// <summary>A pendant light hanging from the ceiling on a cord, its height the drop from the ceiling.</summary>
        PendantLight,
        /// <summary>Recessed spotlights in the ceiling: one, or a row or grid of them over the size given.</summary>
        Spotlight,
        /// <summary>A chandelier hanging from the ceiling.</summary>
        Chandelier,
        /// <summary>A flush light fixed to the ceiling.</summary>
        CeilingLamp,
        /// <summary>A track on the ceiling with spot heads along it.</summary>
        TrackLight,
        /// <summary>An opening in a wall with no door, square or arched (its form), through to the space beyond.</summary>
        Archway,
        /// <summary>A recess in a wall, square or arched (its form), sometimes with shelves; it can hold decorations.</summary>
        Niche,
    }

    /// <summary>What kind of thing an uploaded product is, to find it among the others.</summary>
    public enum ProductCategory
    {
        /// <summary>Sofas, chairs, tables, beds and other furniture.</summary>
        Furniture,

        /// <summary>Cabinets, shelves, baskets and boxes.</summary>
        Storage,

        /// <summary>Lamps and lights.</summary>
        Lighting,

        /// <summary>Vases, frames, mirrors and other things to look at.</summary>
        Decor,

        /// <summary>Rugs, curtains, cushions and throws.</summary>
        Textiles,

        /// <summary>Plants and planters.</summary>
        Plants,

        /// <summary>Anything else.</summary>
        Other,
    }

    /// <summary>How a built room's ceiling is shaped under its paint.</summary>
    public enum CeilingStyle
    {
        /// <summary>A flat, plain ceiling.</summary>
        Flat,
        /// <summary>Exposed beams across the room's shorter span, in the beam color.</summary>
        Beams,
        /// <summary>A grid of recessed square panels.</summary>
        Coffered,
        /// <summary>A raised middle with a lower border around the walls.</summary>
        Tray,
    }

    /// <summary>A moulding run along a built room's walls, in the trim color.</summary>
    public enum Moulding
    {
        /// <summary>Crown moulding where the walls meet the ceiling.</summary>
        Crown,
        /// <summary>A picture rail a little below the ceiling.</summary>
        PictureRail,
        /// <summary>A dado (chair) rail at about hip height.</summary>
        DadoRail,
    }

    /// <summary>Panelling on the lower part of a built room's walls, up to the dado height, in the trim color.</summary>
    public enum Wainscot
    {
        /// <summary>No wainscoting.</summary>
        None,
        /// <summary>Classic raised panels.</summary>
        RaisedPanels,
        /// <summary>Narrow vertical tongue-and-groove boards.</summary>
        Beadboard,
        /// <summary>Flat panels in plain square frames.</summary>
        ShakerPanels,
    }

    /// <summary>The door style of a built room's cabinets (kitchen units, an island, tall cabinets, a vanity).</summary>
    public enum CabinetFronts
    {
        /// <summary>Flat, plain doors.</summary>
        Slab,
        /// <summary>Doors with a recessed middle in a square frame.</summary>
        Shaker,
        /// <summary>Doors with fine vertical reeds.</summary>
        Fluted,
    }

    /// <summary>The handles on a built room's cabinet doors and drawers.</summary>
    public enum HandleStyle
    {
        /// <summary>Slim bar handles.</summary>
        Bar,
        /// <summary>Round knobs.</summary>
        Knob,
        /// <summary>Cup pulls.</summary>
        CupPull,
        /// <summary>A thin pull along the doors' top edge.</summary>
        EdgePull,
        /// <summary>No handles: push-to-open doors with a groove.</summary>
        Handleless,
    }

    /// <summary>The metal finish of a built room's handles, taps and fittings.</summary>
    public enum Hardware
    {
        /// <summary>Brushed brass.</summary>
        BrushedBrass,
        /// <summary>Matte black.</summary>
        MatteBlack,
        /// <summary>Polished chrome.</summary>
        Chrome,
        /// <summary>Brushed stainless steel.</summary>
        BrushedSteel,
    }

    /// <summary>A built kitchen's sink.</summary>
    public enum KitchenSink
    {
        /// <summary>Mounted under the worktop.</summary>
        Undermount,
        /// <summary>A deep farmhouse sink with an apron front.</summary>
        Farmhouse,
        /// <summary>Dropped into the worktop, its rim on top.</summary>
        Inset,
    }

    /// <summary>A built kitchen's tap.</summary>
    public enum KitchenTap
    {
        /// <summary>A tall arched spout.</summary>
        Gooseneck,
        /// <summary>A traditional bridge tap with two handles.</summary>
        Bridge,
        /// <summary>A tap with a pull-down spray head.</summary>
        PullDown,
    }

    /// <summary>A built bathroom vanity's basin.</summary>
    public enum Basin
    {
        /// <summary>Moulded into the vanity top.</summary>
        Integrated,
        /// <summary>Mounted under the vanity top.</summary>
        Undermount,
        /// <summary>A bowl sitting on the vanity top.</summary>
        Vessel,
    }

    /// <summary>How a built room's tiles are laid, wherever they are (walls, floor, a backsplash).</summary>
    public enum TilePattern
    {
        /// <summary>Square tiles in a straight grid.</summary>
        Grid,
        /// <summary>Subway tiles in a brick bond.</summary>
        Subway,
        /// <summary>Herringbone.</summary>
        Herringbone,
        /// <summary>Long tiles stacked vertically.</summary>
        VerticalStack,
        /// <summary>Large-format tiles, about 60 × 120 cm.</summary>
        LargeFormat,
        /// <summary>Six-sided tiles fitted together in a honeycomb.</summary>
        Hexagon,
        /// <summary>Square tiles turned diagonally into diamonds.</summary>
        Diamond,
        /// <summary>Eight-sided tiles with small square inserts between them.</summary>
        Octagon,
    }

    /// <summary>How shiny an object's surface is.</summary>
    public enum Sheen
    {
        /// <summary>Flat, no shine.</summary>
        Matte,
        /// <summary>A soft sheen.</summary>
        Satin,
        /// <summary>High gloss.</summary>
        Gloss,
    }

    /// <summary>How shiny a built room's painted walls are.</summary>
    public enum PaintSheen
    {
        /// <summary>Flat, chalky matte paint.</summary>
        Matte,
        /// <summary>A faint eggshell sheen.</summary>
        Eggshell,
        /// <summary>A satin sheen.</summary>
        Satin,
        /// <summary>Glossy, lacquer-like paint.</summary>
        Gloss,
    }

    /// <summary>The trim around a built room's doors, windows and archways, in the trim color.</summary>
    public enum Casing
    {
        /// <summary>No casing: a plain plastered reveal.</summary>
        Plain,
        /// <summary>A slim, simple casing.</summary>
        Simple,
        /// <summary>A wide, flat casing.</summary>
        Wide,
        /// <summary>A classic stepped casing with a head cap.</summary>
        Ornate,
    }

    /// <summary>The color of a built room's lamps and ceiling lights.</summary>
    public enum LightTone
    {
        /// <summary>Warm white, cosy (about 2700 K).</summary>
        Warm,
        /// <summary>Neutral white (about 4000 K).</summary>
        Neutral,
        /// <summary>Cool, daylight white (about 5500 K).</summary>
        Cool,
    }

    /// <summary>
    /// The form of a built room's object within its width × depth: most are plain boxes of their shape, but a corner sofa
    /// or desk is L-shaped seen from above, a round table or rug is an ellipse, a window may have a round top, and a box
    /// may be a shower's glass.
    /// </summary>
    public enum ItemForm
    {
        /// <summary>The object fills its width × depth.</summary>
        Standard,
        /// <summary>
        /// An L: a run along its whole back, <see cref="Plans.LegShare"/> of its smaller side deep, and a leg of the same
        /// width running forward from the back run at its right end as seen from above before turning (sofas, tables, boxes).
        /// </summary>
        LShaped,
        /// <summary>
        /// A P: an L with thinner runs (<see cref="Plans.PLegShare"/> of its smaller side deep) whose leg widens at its
        /// front end into a chaise, <see cref="Plans.ChaiseShare"/> times as wide as the runs are deep and as deep (corner sofas).
        /// </summary>
        PShaped,
        /// <summary>An ellipse in its width × depth: round when they are equal (tables and rugs).</summary>
        Round,
        /// <summary>A window with a round top: a half circle as wide as the window.</summary>
        Arched,
        /// <summary>A shower's glass screen (boxes): a low tray and a clear pane along part of its front.</summary>
        GlassScreen,
        /// <summary>A glass shower cubicle (boxes): a low tray and clear panes on its front and right side.</summary>
        GlassCubicle,
        /// <summary>A swivel office chair (chairs): a five-star base on wheels, a gas column, a tall back and armrests.</summary>
        Swivel,
        /// <summary>A rectangular tabletop with independently sized sides.</summary>
        Rectangular,
        /// <summary>A square tabletop with equal width and depth.</summary>
        Square,
        /// <summary>A circular tabletop with equal width and depth.</summary>
        Circular,
        /// <summary>An oval tabletop with independently sized axes.</summary>
        Oval,
        /// <summary>A six-sided tabletop.</summary>
        Hexagonal,
        /// <summary>An eight-sided tabletop.</summary>
        Octagonal,
    }

    /// <summary>
    /// The sides of a built room's floor plan seen from above: Back at the top, Front at the bottom, Left and Right at the
    /// sides. Each wall of a room's outline is on one of them (see <see cref="Objects.OutlineWall.Side"/>); a rectangle's
    /// walls are numbered in this order, so <c>(int)PlanWall.Left</c> is its left wall.
    /// </summary>
    public enum PlanWall
    {
        /// <summary>The wall at the top of the plan.</summary>
        Back,
        /// <summary>The wall on the right of the plan.</summary>
        Right,
        /// <summary>The wall at the bottom of the plan.</summary>
        Front,
        /// <summary>The wall on the left of the plan.</summary>
        Left,
    }

    /// <summary>
    /// Where the 3D view's camera stands to look at the wall in view: straight across from its middle, or in one of the
    /// near corners, turned to look diagonally across the room (as most room photos are taken).
    /// </summary>
    public enum ViewCorner
    {
        /// <summary>Straight across the room from the middle of the wall in view, looking straight at it.</summary>
        None,
        /// <summary>In the near left corner, looking towards the far right corner.</summary>
        Left,
        /// <summary>In the near right corner, looking towards the far left corner.</summary>
        Right,
        /// <summary>At the plan's camera spot (where the photo it was read from was taken), looking at the middle of the wall in view.</summary>
        Spot,
    }

    /// <summary>How a built room's photo is made from its 3D view.</summary>
    public enum PhotoLook
    {
        /// <summary>
        /// The 3D view turned into a photo: every object exactly where, as big and in the color it is drawn, the colors
        /// named to the hex code.
        /// </summary>
        Exact,
        /// <summary>
        /// A real photograph of the room as planned: the 3D view (a flat sketch) gives only where things stand, and the
        /// prompt describes the room in words, so the image model paints real materials and light instead of copying the
        /// render's look.
        /// </summary>
        Realistic,
    }

    /// <summary>The interior style a built room's photo is made in: its materials and finishes, not its layout.</summary>
    public enum PhotoStyle
    {
        /// <summary>No style: the materials the objects' names and colors suggest.</summary>
        AsBuilt,
        /// <summary>Clean lines, smooth surfaces, a few bold accents.</summary>
        Modern,
        /// <summary>Light wood, white, wool and linen, cosy and simple.</summary>
        Scandinavian,
        /// <summary>Rattan, macramé, layered patterned textiles, warm earthy tones.</summary>
        Boho,
        /// <summary>Exposed brick and concrete, black metal, leather and reclaimed wood.</summary>
        Industrial,
        /// <summary>Japanese calm with Scandinavian warmth: low pale wood, paper and stone.</summary>
        Japandi,
        /// <summary>Tapered wooden legs, walnut, curved shapes, 1950s and 60s details.</summary>
        MidCentury,
        /// <summary>Rustic wood, shiplap, linen and wrought iron.</summary>
        Farmhouse,
        /// <summary>Breezy whites and blues, light wood, rope and linen.</summary>
        Coastal,
        /// <summary>Very few things, plain surfaces, no clutter.</summary>
        Minimalist,
        /// <summary>Classic moulding, turned wood, rich fabrics and patterns.</summary>
        Traditional,
        /// <summary>Geometric patterns, brass, velvet and lacquer.</summary>
        ArtDeco,
    }

    /// <summary>What covers the wall behind a kitchen worktop.</summary>
    public enum BacksplashKind
    {
        /// <summary>Nothing: the wall as it is (an island has no wall behind it).</summary>
        None,
        /// <summary>A low upstand of the worktop's material along the wall.</summary>
        Upstand,
        /// <summary>The worktop's material running up the wall to the wall cabinets.</summary>
        WorktopUp,
        /// <summary>Tiles up to the wall cabinets.</summary>
        Tiles,
        /// <summary>A sheet of colored glass up to the wall cabinets.</summary>
        Glass,
    }

    /// <summary>What stands on the floor in one module of a fitted kitchen (up to the worktop, or the whole height for a tall one).</summary>
    public enum KitchenLower
    {
        /// <summary>A base cabinet with doors.</summary>
        Cabinet,
        /// <summary>A base unit of drawers.</summary>
        Drawers,
        /// <summary>A sink unit with its tap.</summary>
        Sink,
        /// <summary>A unit with a hob in the worktop and a cupboard under it.</summary>
        Hob,
        /// <summary>A unit with a built-in oven under the worktop.</summary>
        Oven,
        /// <summary>A built-in dishwasher.</summary>
        Dishwasher,
        /// <summary>An under-counter fridge.</summary>
        UnderFridge,
        /// <summary>An open bay with shelves.</summary>
        OpenShelves,
        /// <summary>A tall cabinet, floor to top.</summary>
        TallCabinet,
        /// <summary>A tall pantry, floor to top.</summary>
        Pantry,
        /// <summary>A tall fridge freezer.</summary>
        TallFridge,
        /// <summary>A tall unit with a built-in oven and a microwave.</summary>
        OvenTower,
        /// <summary>A tall unit with two built-in ovens.</summary>
        DoubleOvenTower,
    }

    /// <summary>What sits between the worktop and the wall cabinets in one module of a fitted kitchen, on the backsplash.</summary>
    public enum KitchenMiddle
    {
        /// <summary>Nothing: the backsplash.</summary>
        None,
        /// <summary>A microwave on the worktop.</summary>
        Microwave,
        /// <summary>A coffee machine on the worktop.</summary>
        CoffeeMachine,
        /// <summary>A rail with hooks and a shelf.</summary>
        Rail,
    }

    /// <summary>What hangs on the wall above one module of a fitted kitchen.</summary>
    public enum KitchenUpper
    {
        /// <summary>Nothing.</summary>
        None,
        /// <summary>A wall cabinet with doors.</summary>
        Cabinet,
        /// <summary>A wall cabinet with glass doors.</summary>
        GlassCabinet,
        /// <summary>Open shelves.</summary>
        OpenShelves,
        /// <summary>A cooker hood.</summary>
        Hood,
    }

    /// <summary>How far the wall behind a fitted kitchen's base units is covered by its backsplash.</summary>
    public enum KitchenPanel
    {
        /// <summary>The usual backsplash, a hand's height above the worktop.</summary>
        Standard,
        /// <summary>Up to the underside of the wall cabinets.</summary>
        ToWallCabinets,
        /// <summary>The whole wall, up to the top of the kitchen.</summary>
        ToTop,
    }

    /// <summary>Where a catalog object's worktop is: along a wall (with a backsplash behind it) or on an island.</summary>
    public enum WorktopSpot
    {
        /// <summary>Base cabinets, a sink unit or a dishwasher, along a wall.</summary>
        Wall,
        /// <summary>A kitchen island, with no wall behind it.</summary>
        Island,
    }

    /// <summary>What a window of a built room is dressed with.</summary>
    public enum CoveringKind
    {
        /// <summary>Sheer curtains that let the light through.</summary>
        Sheers,
        /// <summary>Full curtains, drawn open to the sides.</summary>
        Curtains,
        /// <summary>Sheer curtains under full curtains drawn open to the sides.</summary>
        SheersAndCurtains,
        /// <summary>A roller blind, half down.</summary>
        RollerBlind,
        /// <summary>A Roman blind folded up half way.</summary>
        RomanBlind,
        /// <summary>Venetian blinds of horizontal slats.</summary>
        VenetianBlind,
        /// <summary>Vertical blinds, drawn open.</summary>
        VerticalBlinds,
    }

    /// <summary>How a window's curtains are gathered and hung.</summary>
    public enum CurtainStyle
    {
        /// <summary>A gathered sleeve threaded directly onto a rod.</summary>
        RodPocket,
        /// <summary>Metal eyelets threaded onto an exposed rod.</summary>
        Eyelet,
        /// <summary>Groups of pinched folds hanging below the rod.</summary>
        PinchPleat,
        /// <summary>Even, wide folds suspended from a low-profile track.</summary>
        Wave,
        /// <summary>Visible fabric tabs looped over an exposed rod.</summary>
        TabTop,
        /// <summary>Closely gathered, narrow folds below the rod.</summary>
        PencilPleat,
    }

    /// <summary>How far a window's curtains hang.</summary>
    public enum CurtainLength
    {
        /// <summary>To just below the windowsill.</summary>
        Sill,
        /// <summary>To the floor.</summary>
        Floor,
    }

    /// <summary>What a built room's walls are finished in.</summary>
    public enum WallFinish
    {
        /// <summary>Smooth painted walls.</summary>
        Paint,
        /// <summary>Patterned wallpaper.</summary>
        Wallpaper,
        /// <summary>Limewash or Venetian plaster, softly mottled.</summary>
        Plaster,
        /// <summary>Exposed brick.</summary>
        Brick,
        /// <summary>Wooden wall panelling.</summary>
        WoodPanelling,
        /// <summary>Wall tiles.</summary>
        Tiles,
        /// <summary>Raw or polished concrete.</summary>
        Concrete,
    }

    /// <summary>The light on a room's ceiling, as read from a photo (a built room has ceiling lights as objects).</summary>
    public enum CeilingLight
    {
        /// <summary>No ceiling light.</summary>
        None,
        /// <summary>A pendant lamp hanging from the middle.</summary>
        Pendant,
        /// <summary>Recessed spotlights.</summary>
        Spotlights,
        /// <summary>A chandelier.</summary>
        Chandelier,
        /// <summary>A flush ceiling light.</summary>
        FlushLight,
        /// <summary>Track lights.</summary>
        TrackLights,
    }

    /// <summary>When a built room's photo is taken, which sets its light and mood.</summary>
    public enum TimeOfDay
    {
        /// <summary>Soft, cool morning light.</summary>
        Morning,
        /// <summary>Bright, even daylight.</summary>
        Midday,
        /// <summary>Warm, low sunlight with long shadows.</summary>
        GoldenHour,
        /// <summary>After dark: the lamps on, warm and cosy.</summary>
        Evening,
    }

    /// <summary>What a built room's floor is made of.</summary>
    public enum FloorType
    {
        /// <summary>Wooden planks.</summary>
        Wood,
        /// <summary>Wooden parquet in a herringbone pattern.</summary>
        Parquet,
        /// <summary>Ceramic tiles.</summary>
        Tiles,
        /// <summary>Large stone or marble slabs.</summary>
        Stone,
        /// <summary>Polished concrete.</summary>
        Concrete,
        /// <summary>Wall-to-wall carpet.</summary>
        Carpet,
        /// <summary>Vinyl planks.</summary>
        Vinyl,
    }
}
