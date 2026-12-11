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

    /// <summary>The design style of an individual catalog piece.</summary>
    public enum ObjectStyle
    {
        /// <summary>Modern design.</summary>
        Modern,
        /// <summary>Traditional design.</summary>
        Traditional,
        /// <summary>Scandinavian design.</summary>
        Scandinavian,
        /// <summary>MidCentury design.</summary>
        MidCentury,
        /// <summary>Industrial design.</summary>
        Industrial,
        /// <summary>Coastal design.</summary>
        Coastal,
        /// <summary>Farmhouse design.</summary>
        Farmhouse,
        /// <summary>Bohemian design.</summary>
        Bohemian,
        /// <summary>Transitional design.</summary>
        Transitional,
        /// <summary>Rustic design.</summary>
        Rustic,
        /// <summary>Glam design.</summary>
        Glam,

        /// <summary>Bench seat with slim arms.</summary>
        BenchSeat,

        /// <summary>Rolled arms with button backs.</summary>
        RolledTufted,

        /// <summary>Loose pillow backs with wide arms.</summary>
        PillowBack,

        /// <summary>Track arms with divided cushions.</summary>
        TrackArms,

        /// <summary>Channel-stitched back with rounded arms.</summary>
        ChannelBack,

        /// <summary>Crossed trestle with thick top.</summary>
        CrossedTrestle,

        /// <summary>Metal frame with glass top.</summary>
        MetalGlass,

        /// <summary>Pedestal base with beveled top.</summary>
        PedestalTop,

        /// <summary>Open lower shelf with solid top.</summary>
        OpenShelf,

        /// <summary>Concealed drawer with slab top.</summary>
        DrawerStorage,

        /// <summary>Open media shelves with low plinth.</summary>
        OpenMedia,

        /// <summary>Slatted doors with center bay.</summary>
        SlattedMedia,

        /// <summary>Wide drawers with raised legs.</summary>
        DrawerMedia,

        /// <summary>Glass doors with metal base.</summary>
        GlassMedia,

        /// <summary>Framed doors with open equipment shelf.</summary>
        ShakerMedia,

        /// <summary>Double border and inset field.</summary>
        BorderedRug,

        /// <summary>Wide bands and contrast stripes.</summary>
        StripedRug,

        /// <summary>Diamond lattice and inset border.</summary>
        DiamondRug,

        /// <summary>Ribbed weave and tonal bands.</summary>
        RibbedRug,

        /// <summary>Central medallion and corner accents.</summary>
        MedallionRug,

        /// <summary>Open back and equal shelves.</summary>
        OpenBookcase,

        /// <summary>Cube compartments and full back.</summary>
        GridBookcase,

        /// <summary>Leaning sides and stepped shelves.</summary>
        LadderBookcase,

        /// <summary>Low drawers and open upper shelves.</summary>
        DrawerBookcase,

        /// <summary>Offset dividers and mixed shelf heights.</summary>
        AsymmetricBookcase,

        /// <summary>Drum shade and enclosed diffuser.</summary>
        DrumShade,

        /// <summary>Tapered shade and open underside.</summary>
        ConeShade,

        /// <summary>Opal globe and collar mount.</summary>
        GlobeShade,

        /// <summary>Pleated shade and rolled rim.</summary>
        PleatedShade,

        /// <summary>Open cage and exposed bulb.</summary>
        CageShade,

        /// <summary>Straight ceramic pot and saucer.</summary>
        CylinderPlanter,

        /// <summary>Tapered pot and rolled rim.</summary>
        TaperedPlanter,

        /// <summary>Low bowl and raised foot.</summary>
        BowlPlanter,

        /// <summary>Raised planter and open frame.</summary>
        RaisedPlanter,

        /// <summary>Woven basket and banded rim.</summary>
        WovenPlanter,

        /// <summary>Edge-to-edge screen and slim bezel.</summary>
        SlimScreen,

        /// <summary>Picture-frame bezel and matte inset.</summary>
        FramedScreen,

        /// <summary>Raised screen and integrated soundbar.</summary>
        SoundbarScreen,

        /// <summary>Deep surround and recessed screen.</summary>
        RecessedScreen,

        /// <summary>Floating screen and light halo.</summary>
        BacklitScreen,

        /// <summary>Piped edges and single cushion.</summary>
        PipedCushion,

        /// <summary>Button tufting and deep seams.</summary>
        TuftedCushion,

        /// <summary>Channel quilting and segmented top.</summary>
        ChanneledCushion,

        /// <summary>Stacked pads and contrast band.</summary>
        LayeredCushion,

        /// <summary>Boxed edges and stitched corners.</summary>
        BoxedCushion,

        /// <summary>Spindle back and open sides.</summary>
        SpindleChair,

        /// <summary>Slatted back and shaped seat.</summary>
        SlatChair,

        /// <summary>Wraparound shell and tapered legs.</summary>
        ShellChair,

        /// <summary>Padded back and cushioned seat.</summary>
        UpholsteredChair,

        /// <summary>Open arms and framed back.</summary>
        ArmChair,

        /// <summary>Deep mantel and inset firebox.</summary>
        MantelFire,

        /// <summary>Wide firebox and flush surround.</summary>
        LinearFire,

        /// <summary>Glazed stove and raised feet.</summary>
        StoveFire,

        /// <summary>Raised hearth and framed opening.</summary>
        HearthFire,

        /// <summary>Arched firebox and projecting shelf.</summary>
        ArchedFire,

        /// <summary>Open weave and side handles.</summary>
        OpenBasket,

        /// <summary>Fitted lid and loop handle.</summary>
        LiddedBasket,

        /// <summary>Open wire frame and raised rim.</summary>
        WireBasket,

        /// <summary>Solid weave and tall handles.</summary>
        HandledBasket,

        /// <summary>Fabric lining and folded rim.</summary>
        LinedBasket,

        /// <summary>Unbroken pane and narrow frame.</summary>
        PictureWindow,

        /// <summary>Paired casements and center mullion.</summary>
        CasementWindow,

        /// <summary>Double sash and meeting rail.</summary>
        SashWindow,

        /// <summary>Divided panes and deep rails.</summary>
        GridWindow,

        /// <summary>Upper transom and wide lower panes.</summary>
        TransomWindow,

        /// <summary>Flush slab and lever handle.</summary>
        FlushDoor,

        /// <summary>Two inset panels and square rails.</summary>
        ShakerDoor,

        /// <summary>Glazed upper panel and solid base.</summary>
        GlazedDoor,

        /// <summary>Vertical boards and pull handle.</summary>
        PlankDoor,

        /// <summary>Three stacked panels and stepped trim.</summary>
        ThreePanelDoor,

        /// <summary>Flush reveal and narrow edge.</summary>
        FlushReveal,

        /// <summary>Deep reveal and broad casing.</summary>
        DeepReveal,

        /// <summary>Stepped casing and inner bead.</summary>
        BeadedReveal,

        /// <summary>Contrast lining and squared edges.</summary>
        LinedReveal,

        /// <summary>Side pilasters and raised cap.</summary>
        PilasterReveal,

        /// <summary>Thin frame and full-size face.</summary>
        SlimFrame,

        /// <summary>Wide mat and narrow outer frame.</summary>
        MattedFrame,

        /// <summary>Beveled surround and inset face.</summary>
        BeveledFrame,

        /// <summary>Double frame and contrasting inner rim.</summary>
        DoubleFrame,

        /// <summary>Deep gallery frame and floated face.</summary>
        GalleryFrame,

        /// <summary>Floating slab and hidden mount.</summary>
        FloatingShelf,

        /// <summary>Visible brackets and solid shelf.</summary>
        BracketShelf,

        /// <summary>Box frame and deep ledge.</summary>
        BoxShelf,

        /// <summary>Raised front rail and shallow ledge.</summary>
        RailShelf,

        /// <summary>Two tiers and open sides.</summary>
        TierShelf,

        /// <summary>Round columns and exposed headers.</summary>
        ColumnRadiator,

        /// <summary>Flat panel and narrow ribs.</summary>
        PanelRadiator,

        /// <summary>Horizontal tubes and open gaps.</summary>
        TubeRadiator,

        /// <summary>Vertical fins and recessed frame.</summary>
        FinRadiator,

        /// <summary>Slatted cover and top ledge.</summary>
        CoverRadiator,

        /// <summary>Plain dial and baton hands.</summary>
        MinimalClock,

        /// <summary>Bold hour marks and raised rim.</summary>
        StationClock,

        /// <summary>Roman numerals and stepped bezel.</summary>
        RomanClock,

        /// <summary>Square surround and inset round dial.</summary>
        SquareClock,

        /// <summary>Lower pendulum and raised dial.</summary>
        PendulumClock,

        /// <summary>Flush lip and open recess.</summary>
        PlainNiche,

        /// <summary>Contrast lining and deep edge.</summary>
        LinedNiche,

        /// <summary>One shelf and open lower bay.</summary>
        SingleNiche,

        /// <summary>Three levels and inset ledges.</summary>
        TierNiche,

        /// <summary>Concealed upper light and stepped edge.</summary>
        LitNiche,

        /// <summary>Single outlet and flush front.</summary>
        SlotVent,

        /// <summary>Open louvers and projecting grille.</summary>
        LouverVent,

        /// <summary>Split fascia and lower outlet.</summary>
        PanelVent,

        /// <summary>Perforated grille and solid sides.</summary>
        PerforatedVent,

        /// <summary>Wide linear outlet and contrasting trim.</summary>
        LinearVent,

        /// <summary>Trimless aperture and recessed lens.</summary>
        TrimlessSpot,

        /// <summary>Deep reflector and ring trim.</summary>
        ReflectorSpot,

        /// <summary>Ribbed baffle and recessed lens.</summary>
        BaffleSpot,

        /// <summary>Tilting head and open ring.</summary>
        AdjustableSpot,

        /// <summary>Flush diffuser and broad bezel.</summary>
        DiffusedSpot,

        /// <summary>Cylinder heads and slim rail.</summary>
        CylinderTrack,

        /// <summary>Globe heads and individual collars.</summary>
        GlobeTrack,

        /// <summary>Cone shades and swiveling stems.</summary>
        ConeTrack,

        /// <summary>Linear diffuser and low rail.</summary>
        BarTrack,

        /// <summary>Square heads and adjustable mounts.</summary>
        BoxTrack,

        /// <summary>Smooth shaft and flush ends.</summary>
        SmoothColumn,

        /// <summary>Fluted shaft and raised base.</summary>
        FlutedColumn,

        /// <summary>Inset panels and capped top.</summary>
        PaneledColumn,

        /// <summary>Segmented shaft and raised bands.</summary>
        BandedColumn,

        /// <summary>Tapered shaft and projecting plinth.</summary>
        TaperedColumn,

        /// <summary>Flat slab fronts with bar pulls.</summary>
        SlabBarFront,

        /// <summary>Shaker fronts with round knobs.</summary>
        ShakerKnobFront,

        /// <summary>Vertically fluted fronts with edge pulls.</summary>
        FlutedEdgeFront,

        /// <summary>Flat slab fronts with recessed finger channels.</summary>
        HandlelessFront,

        /// <summary>Shaker fronts with cup pulls.</summary>
        ShakerCupFront,

        /// <summary>A tall gooseneck tap and a slim basin rim.</summary>
        GooseneckSink,

        /// <summary>A bridge tap with two separate handles.</summary>
        BridgeSink,

        /// <summary>A pull-down tap with a spray head.</summary>
        PullDownSink,

        /// <summary>A grooved side drainboard and a gooseneck tap.</summary>
        DrainboardSink,

        /// <summary>A workstation sink with a narrow integrated ledge and pull-down tap.</summary>
        WorkstationSink,

        /// <summary>Four substantial square legs supporting a shallow apron and an open base.</summary>
        LegFrameIsland,

        /// <summary>Worktop waterfall panels down both ends and enclosed storage.</summary>
        WaterfallIsland,

        /// <summary>Two open display tiers between solid end panels.</summary>
        DisplayShelfIsland,

        /// <summary>Stacked drawers and a recessed plinth.</summary>
        DrawerIsland,

        /// <summary>A deep seating overhang with open knee space and storage behind.</summary>
        SeatingIsland,

        /// <summary>Straight projecting bar handles.</summary>
        BarFridge,

        /// <summary>Recessed pocket handles integrated into the door edges.</summary>
        PocketFridge,

        /// <summary>Rounded door edges and curved chrome latch handles.</summary>
        RetroFridge,

        /// <summary>A small flush display and discreet edge pulls.</summary>
        DisplayFridge,

        /// <summary>Framed door panels with round knobs.</summary>
        PanelFridge,

        /// <summary>Gas burners under separate cast grates.</summary>
        GasCooker,

        /// <summary>A flat dark induction-glass top with thin zone markings.</summary>
        InductionCooker,

        /// <summary>A smooth radiant ceramic top with concentric heating rings.</summary>
        RadiantCooker,

        /// <summary>An induction-glass top with a long linked cooking zone beside the round zones.</summary>
        FlexZoneCooker,

        /// <summary>Raised solid electric hotplates.</summary>
        SolidPlateCooker,

        /// <summary>A continuous dishwasher front with concealed top controls.</summary>
        HiddenControlDishwasher,

        /// <summary>A visible upper control strip with a recessed horizontal handle.</summary>
        VisibleControlDishwasher,

        /// <summary>A tubular handle spanning the upper half of the dishwasher door.</summary>
        BarPullDishwasher,

        /// <summary>A wide pocket grip recessed in the otherwise continuous door.</summary>
        PocketDishwasher,

        /// <summary>A framed dishwasher door with a short centered handle.</summary>
        FramedDishwasher,

        /// <summary>A tapered canopy below a narrow vertical chimney.</summary>
        ChimneyHood,

        /// <summary>A four-sided pyramidal canopy with a broad lower intake.</summary>
        PyramidHood,

        /// <summary>An angled extractor panel with an intake under its lower edge.</summary>
        AngledHood,

        /// <summary>A rectangular chimney over a broad box-shaped canopy.</summary>
        BoxHood,

        /// <summary>A full-width housing with a flush underside extractor and a shallow projecting fascia.</summary>
        IntegratedHood,

        /// <summary>One continuous thin-edged stone slab.</summary>
        SingleSlabBacksplash,

        /// <summary>One stone panel within a raised perimeter border.</summary>
        BorderedSlabBacksplash,

        /// <summary>Two face-aligned stone slabs meeting at one vertical seam.</summary>
        JointedSlabBacksplash,

        /// <summary>A continuous stone slab with a narrow top display ledge.</summary>
        LedgeSlabBacksplash,

        /// <summary>A stone slab with narrow contrasting metal edge channels.</summary>
        TrimmedSlabBacksplash,

        /// <summary>Four straight legs and a slim apron under the top.</summary>
        FourPostTable,

        /// <summary>A slab top on two open metal sled frames.</summary>
        SledTable,

        /// <summary>Two pedestal columns on wide feet.</summary>
        TwinPedestalTable,

        /// <summary>A framed back with a woven cane insert.</summary>
        CaneBackChair,

        /// <summary>Four tapered legs and a low foot rail.</summary>
        FourLegStool,

        /// <summary>Two open metal sled frames and a low footrest.</summary>
        SledStool,

        /// <summary>One central pedestal, a round base and a circular footrest.</summary>
        PedestalStool,

        /// <summary>Three splayed wooden legs with cross braces.</summary>
        TripodStool,

        /// <summary>A square metal frame with a wraparound footrest.</summary>
        BoxFrameStool,

        /// <summary>A hinged lid with a foot pedal.</summary>
        PedalBin,

        /// <summary>A domed lid with a visible swing flap.</summary>
        SwingLidBin,

        /// <summary>An open top and wide continuous rim.</summary>
        OpenTopBin,

        /// <summary>A flush flat lid with a front push catch.</summary>
        TouchLidBin,

        /// <summary>A raised automatic lid and a visible sensor panel.</summary>
        SensorBin,

        /// <summary>Open shelves carried by slim metal side frames.</summary>
        SideFrameShelf,

        /// <summary>A padded seat over visible timber legs.</summary>
        OpenLegBench,

        /// <summary>A padded seat over integrated pull-out drawers.</summary>
        DrawerBench,

        /// <summary>A padded seat over open divided storage cubbies.</summary>
        CubbyBench,

        /// <summary>A parallel-channel seat above solid end panels.</summary>
        ChannelBench,

        /// <summary>A padded lift-up seat over enclosed storage with a visible front finger pull.</summary>
        LiftTopBench,

        /// <summary>Open storage tiers on caster wheels.</summary>
        OpenTierTrolley,

        /// <summary>A full-width drawer and an open lower tier on caster wheels.</summary>
        DrawerTrolley,

        /// <summary>Open wire basket drawers carried by a slim rolling frame.</summary>
        BasketTrolley,

        /// <summary>Tray shelves with raised edges and a side push handle on a rolling frame.</summary>
        RailTrolley,

        /// <summary>A single framed cupboard below the work surface on caster wheels.</summary>
        CupboardTrolley,
        /// <summary>A framed timber panel headboard and a low matching foot rail.</summary>
        PanelBed,
        /// <summary>An open headboard with evenly spaced vertical spindles and exposed feet.</summary>
        SpindleBed,
        /// <summary>A padded base and a headboard with tall vertical upholstered channels.</summary>
        ChannelBed,
        /// <summary>An upholstered headboard with forward-projecting wings at both sides.</summary>
        WingbackBed,
        /// <summary>A low plinth base with visible under-bed drawers along both sides.</summary>
        DrawerBed,
        /// <summary>Hinged doors with recessed Shaker panels and round knobs.</summary>
        PanelWardrobe,
        /// <summary>Overlapping wardrobe doors on sliding tracks with full-height mirror panels.</summary>
        MirrorWardrobe,
        /// <summary>Vertically fluted full-height doors with long metal pulls.</summary>
        FlutedWardrobe,
        /// <summary>An open front with a clothes rail and a separate bay of stacked shelves.</summary>
        OpenWardrobe,
        /// <summary>Overlapping flat slab doors on sliding tracks with narrow recessed pulls.</summary>
        SlabWardrobe,
        /// <summary>An open bedside shelf with slim visible supports.</summary>
        OpenNightstand,
        /// <summary>One bedside drawer above an open lower shelf.</summary>
        DrawerNightstand,
        /// <summary>Two stacked bedside drawers with visible pulls.</summary>
        DoubleNightstand,
        /// <summary>An enclosed fluted front on a recessed plinth.</summary>
        FlutedNightstand,
        /// <summary>A shallow lipped tray top on a single pedestal with a broad foot.</summary>
        PedestalNightstand,
        /// <summary>Stacked framed drawer fronts with round knobs.</summary>
        FramedDrawers,
        /// <summary>Flush drawer fronts divided by dark recessed finger-pull gaps.</summary>
        HandlelessDrawers,
        /// <summary>Vertically fluted drawer fronts with metal bar pulls.</summary>
        FlutedDrawers,
        /// <summary>Two small drawers across the top above full-width drawers.</summary>
        SplitDrawers,
        /// <summary>A full-width open shelf above stacked lower drawers.</summary>
        ShelfDrawers,
        /// <summary>A thin writing surface on four tapered legs with open knee space.</summary>
        WritingDesk,
        /// <summary>A stack of drawers at one end and exposed legs at the other.</summary>
        PedestalDesk,
        /// <summary>Two shallow drawers below the top with open space underneath.</summary>
        TwinDrawerDesk,
        /// <summary>Open storage shelves at one end of the tabletop.</summary>
        ShelfDesk,
        /// <summary>Two open splayed trestles joined by a horizontal cross brace.</summary>
        TrestleDesk,
        /// <summary>Evenly spaced vertical wood slats with shallow shadow gaps.</summary>
        SlatHeadboard,
        /// <summary>Wide padded vertical channels across the wall panel.</summary>
        WideChannelHeadboard,
        /// <summary>A stitched grid of raised square upholstery panels.</summary>
        GridHeadboard,
        /// <summary>Three framed rectangular panels with recessed centers.</summary>
        FrameHeadboard,
        /// <summary>Horizontal wood boards with staggered visible joints.</summary>
        PlankHeadboard,
        /// <summary>A rectangular mesh back, adjustable armrests and a five-star caster base.</summary>
        TaskSwivel,
        /// <summary>A curved molded seat shell without arms on a five-star caster base.</summary>
        ShellSwivel,
        /// <summary>A padded high back and loop armrests above a five-star caster base.</summary>
        PaddedSwivel,
        /// <summary>A split lumbar back and separate headrest on a five-star caster base.</summary>
        HeadrestSwivel,
        /// <summary>A low wraparound upholstered barrel back on a central swivel base.</summary>
        LowSwivel,

        /// <summary>Roll top, claw feet.</summary>
        ClawfootTub,

        /// <summary>Slipper, raised back.</summary>
        SlipperTub,

        /// <summary>Built-in, panelled front.</summary>
        PanelledTub,

        /// <summary>Square, thin rim.</summary>
        SquareRimTub,

        /// <summary>Slatted wood surround.</summary>
        SlattedTub,

        /// <summary>Linear drain.</summary>
        LinearDrainTray,

        /// <summary>Centre drain, raised rim.</summary>
        CentreDrainTray,

        /// <summary>Timber duckboard.</summary>
        SlattedTray,

        /// <summary>Anti-slip ridges.</summary>
        RidgedTray,

        /// <summary>Deep lip, corner drain.</summary>
        RaisedLipTray,

        /// <summary>Frameless glass, clamps.</summary>
        FramelessGlass,

        /// <summary>Black grid frame.</summary>
        GridGlass,

        /// <summary>Slim metal frame.</summary>
        FramedGlass,

        /// <summary>Reeded glass.</summary>
        ReededGlass,

        /// <summary>Frameless, rain head.</summary>
        RainHeadGlass,

        /// <summary>Close-coupled, lever flush.</summary>
        CloseCoupledToilet,

        /// <summary>Skirted, smooth sides.</summary>
        SkirtedToilet,

        /// <summary>Square pan.</summary>
        SquareToilet,

        /// <summary>Slim seat, slim cistern.</summary>
        SlimSeatToilet,

        /// <summary>Bidet seat, side controls.</summary>
        SmartToilet,

        /// <summary>Two drawers, bar pulls.</summary>
        DrawerVanity,

        /// <summary>Framed doors, knobs.</summary>
        FramedVanity,

        /// <summary>Reeded front.</summary>
        ReededVanity,

        /// <summary>Drawer, open shelf.</summary>
        OpenShelfVanity,

        /// <summary>Wall-hung, handleless.</summary>
        FloatingVanity,

        /// <summary>Straight round rungs.</summary>
        RoundRungRail,

        /// <summary>Curved rungs.</summary>
        CurvedRungRail,

        /// <summary>Flat bars in groups.</summary>
        FlatBarRail,

        /// <summary>Flat panel, single bar.</summary>
        FlatPanelRail,

        /// <summary>Vertical tubes.</summary>
        UprightTubeRail,

        /// <summary>Round rungs.</summary>
        RoundRungLadder,

        /// <summary>Tapered, narrow top.</summary>
        TaperedLadder,

        /// <summary>Ladder with shelves.</summary>
        ShelfLadder,

        /// <summary>Wide flat slats.</summary>
        SlatLadder,

        /// <summary>Metal rungs, hooks.</summary>
        HookLadder,

        /// <summary>Two mirror doors.</summary>
        TwinMirrorCabinet,

        /// <summary>Three mirror doors.</summary>
        TripleMirrorCabinet,

        /// <summary>Mirror doors, open shelf.</summary>
        NicheMirrorCabinet,

        /// <summary>Framed doors, cornice.</summary>
        FramedMirrorCabinet,

        /// <summary>Arched mirror doors.</summary>
        ArchedMirrorCabinet,

        /// <summary>Chrome ring door.</summary>
        ChromeDoorWasher,

        /// <summary>Large dark door.</summary>
        DarkDoorWasher,

        /// <summary>Black touch panel.</summary>
        TouchPanelWasher,

        /// <summary>Pedestal drawer.</summary>
        PedestalWasher,

        /// <summary>Integrated cabinet door.</summary>
        IntegratedWasher,

        /// <summary>Slatted seat.</summary>
        SlattedStool,

        /// <summary>Solid block.</summary>
        BlockStool,

        /// <summary>Wire hairpin legs.</summary>
        WireLegStool,

        /// <summary>Lower shelf.</summary>
        ShelfStool,

        /// <summary>Saddle seat.</summary>
        SaddleStool,

        /// <summary>Framed glass doors.</summary>
        FramedGlassDisplay,

        /// <summary>Black frame, glass sides.</summary>
        MetalGlassDisplay,

        /// <summary>Open shelving.</summary>
        OpenDisplay,

        /// <summary>Arched glass doors.</summary>
        ArchedDisplay,

        /// <summary>Reeded glass doors.</summary>
        ReededGlassDisplay,

        /// <summary>Glazed upper doors.</summary>
        GlazedHutch,

        /// <summary>Open plate rack.</summary>
        PlateRackHutch,

        /// <summary>Arched upper doors.</summary>
        ArchedHutch,

        /// <summary>Cross-bar glass doors.</summary>
        CrossBarHutch,

        /// <summary>Open shelves on metal posts.</summary>
        OpenShelfHutch,

        /// <summary>Drop-down flap.</summary>
        FlapBar,

        /// <summary>Glass doors.</summary>
        GlassDoorBar,

        /// <summary>Reeded doors.</summary>
        ReededBar,

        /// <summary>Open shelves, hanging glasses.</summary>
        OpenShelfBar,

        /// <summary>Arched glass doors.</summary>
        ArchedBar,

        /// <summary>Square cubbies.</summary>
        CubbyWineRack,

        /// <summary>Diamond lattice.</summary>
        LatticeWineRack,

        /// <summary>Open slatted tiers.</summary>
        LayeredWineRack,

        /// <summary>Glass door.</summary>
        GlassDoorWineRack,

        /// <summary>Cubbies over a drawer.</summary>
        DrawerWineRack,

        /// <summary>Padded back, tray.</summary>
        TrayHighChair,

        /// <summary>Adjustable wooden frame.</summary>
        StepHighChair,

        /// <summary>Spindle back, wooden tray.</summary>
        SlattedHighChair,

        /// <summary>Pedestal base.</summary>
        PedestalHighChair,

        /// <summary>Folding crossed legs.</summary>
        FoldingHighChair,

        /// <summary>Tripod legs.</summary>
        TripodPlantStand,

        /// <summary>Black metal frame.</summary>
        FramePlantStand,

        /// <summary>Pale column.</summary>
        ColumnPlantStand,

        /// <summary>Solid square plinth.</summary>
        BlockPlantStand,

        /// <summary>Gold hoop stand.</summary>
        RingPlantStand,

        /// <summary>Twin lifting columns.</summary>
        LiftColumnDesk,

        /// <summary>C-frame, open front.</summary>
        CFrameDesk,

        /// <summary>Four-leg frame.</summary>
        FourLegStandingDesk,

        /// <summary>Slim drawer, lift columns.</summary>
        DrawerStandingDesk,

        /// <summary>Monitor shelf, lift columns.</summary>
        RiserStandingDesk,

        /// <summary>Bar pulls, plinth.</summary>
        BarPullFile,

        /// <summary>Label holders, cup pulls.</summary>
        LabelHolderFile,

        /// <summary>Recessed pulls.</summary>
        RecessedPullFile,

        /// <summary>Wood top, splayed legs.</summary>
        WoodTopFile,

        /// <summary>Rolling, caster wheels.</summary>
        CasterFile,

        /// <summary>Oak frame.</summary>
        OakFramePinboard,

        /// <summary>Slim aluminium frame.</summary>
        AluminiumPinboard,

        /// <summary>Frameless.</summary>
        FramelessPinboard,

        /// <summary>Six cork tiles.</summary>
        TilePinboard,

        /// <summary>Arched wood frame.</summary>
        ArchedPinboard,

        /// <summary>Aluminium frame, pen tray.</summary>
        TrayWhiteboard,

        /// <summary>Frameless.</summary>
        FramelessWhiteboard,

        /// <summary>Wood frame, ledge.</summary>
        WoodFrameWhiteboard,

        /// <summary>Black frame.</summary>
        BlackFrameWhiteboard,

        /// <summary>Metal standoffs.</summary>
        StandoffWhiteboard,

        /// <summary>Upholstered panels.</summary>
        PanelScreen,

        /// <summary>Angled louvre slats.</summary>
        SlatScreen,

        /// <summary>Shoji grid.</summary>
        ShojiScreen,

        /// <summary>Cane webbing.</summary>
        CaneScreen,

        /// <summary>Arched panels.</summary>
        ArchedScreen,

        /// <summary>Open cube grid.</summary>
        CubeDivider,

        /// <summary>Staggered uprights.</summary>
        StaggeredDivider,

        /// <summary>Black metal frame.</summary>
        MetalFrameDivider,

        /// <summary>Cupboard base.</summary>
        CupboardDivider,

        /// <summary>Arched top.</summary>
        ArchedDivider,

        /// <summary>Plain trough.</summary>
        GrassPlanterDivider,

        /// <summary>Trough with trellis.</summary>
        TrellisPlanterDivider,

        /// <summary>Trough on metal frame.</summary>
        FramePlanterDivider,

        /// <summary>Trough on wooden legs.</summary>
        LeggedPlanterDivider,

        /// <summary>Two stepped troughs.</summary>
        TieredPlanterDivider,

        /// <summary>Black brackets.</summary>
        BracketWallShelves,

        /// <summary>Four box shelves.</summary>
        CubeWallShelves,

        /// <summary>Staggered boards.</summary>
        StaggeredWallShelves,

        /// <summary>Black side frames.</summary>
        MetalFrameWallShelves,

        /// <summary>Industrial pipes.</summary>
        PipeWallShelves,

        /// <summary>Open leaning ladder.</summary>
        TimberLadderShelf,

        /// <summary>Black metal rails.</summary>
        MetalLadderShelf,

        /// <summary>Bottom drawer.</summary>
        DrawerLadderShelf,

        /// <summary>Pull-up desk shelf.</summary>
        DeskLadderShelf,

        /// <summary>Box shelves, upright back.</summary>
        BoxLadderShelf,

        /// <summary>Open guard rails.</summary>
        LadderBunk,

        /// <summary>Solid panel guards.</summary>
        PanelBunk,

        /// <summary>House-shaped roof.</summary>
        HouseBunk,

        /// <summary>Black metal frame.</summary>
        MetalBunk,

        /// <summary>Side curtains.</summary>
        CurtainBunk,

        /// <summary>Spindle sides.</summary>
        SlattedCrib,

        /// <summary>Solid end panels.</summary>
        PanelEndCrib,

        /// <summary>Rounded end boards.</summary>
        RoundedCrib,

        /// <summary>Clear side panels.</summary>
        ClearSideCrib,

        /// <summary>Wooden rockers.</summary>
        RockerCrib,

        /// <summary>Wooden lid.</summary>
        LidChest,

        /// <summary>Rounded, hand holes.</summary>
        HandHoleChest,

        /// <summary>Panelled front.</summary>
        PanelledChest,

        /// <summary>Cushion seat lid.</summary>
        CushionChest,

        /// <summary>Open top, low front.</summary>
        OpenFrontChest,

        /// <summary>Coloured bins.</summary>
        BinGridUnit,

        /// <summary>Tilted bins.</summary>
        SlopedBinUnit,

        /// <summary>Doors, open top row.</summary>
        DoorToyUnit,

        /// <summary>Coloured drawers.</summary>
        DrawerToyUnit,

        /// <summary>Open cubbies.</summary>
        OpenShelfToyUnit,

        /// <summary>Pear shape.</summary>
        PearBeanbag,

        /// <summary>Round pouf.</summary>
        PuffBeanbag,

        /// <summary>Chair with arms.</summary>
        ChairBeanbag,

        /// <summary>Soft cube.</summary>
        CubeBeanbag,

        /// <summary>Two-tone panels.</summary>
        PanelledBeanbag,

        /// <summary>Splayed round legs.</summary>
        RoundLegPlayTable,

        /// <summary>Panel sides.</summary>
        PanelSidePlayTable,

        /// <summary>Drawer under top.</summary>
        DrawerPlayTable,

        /// <summary>Pedestal base.</summary>
        PedestalPlayTable,

        /// <summary>Raised rim top.</summary>
        RimTrayPlayTable,

        /// <summary>Plain fabric.</summary>
        PlainTent,

        /// <summary>Stripes.</summary>
        StripedTent,

        /// <summary>Scalloped trim.</summary>
        ScallopTent,

        /// <summary>Round windows.</summary>
        WindowTent,

        /// <summary>Pompoms.</summary>
        PompomTent,

        /// <summary>Stepped ledges.</summary>
        LedgeBookRack,

        /// <summary>Fabric slings.</summary>
        SlingBookRack,

        /// <summary>Ledges over bins.</summary>
        BinBaseBookRack,

        /// <summary>House-shaped top.</summary>
        HouseBookRack,

        /// <summary>A-frame sides.</summary>
        SideFrameBookRack,

        /// <summary>Fabric bins.</summary>
        FabricBinCubes,

        /// <summary>Woven baskets.</summary>
        WickerBinCubes,

        /// <summary>Bottom-row bins.</summary>
        BottomBinCubes,

        /// <summary>Bottom doors.</summary>
        DoorBinCubes,

        /// <summary>Splayed legs.</summary>
        LeggedBinCubes,

        /// <summary>Angled branches.</summary>
        BranchTreeShelf,

        /// <summary>Alternating shelves.</summary>
        StaggeredTreeShelf,

        /// <summary>Triangle fir shape.</summary>
        TriangleTreeShelf,

        /// <summary>Book-end branches.</summary>
        BoxTreeShelf,

        /// <summary>Pot base.</summary>
        PotTreeShelf,

        /// <summary>Stars.</summary>
        StarStickers,

        /// <summary>Rainbow.</summary>
        RainbowStickers,

        /// <summary>Balloons.</summary>
        BalloonStickers,

        /// <summary>Clouds.</summary>
        CloudStickers,

        /// <summary>Polka dots.</summary>
        DotStickers,

        /// <summary>Plain ruler.</summary>
        RulerChart,

        /// <summary>Arrow.</summary>
        ArrowChart,

        /// <summary>Giraffe.</summary>
        GiraffeChart,

        /// <summary>Tree.</summary>
        TreeChart,

        /// <summary>Rocket.</summary>
        RocketChart,

        /// <summary>Mountains.</summary>
        MountainMural,

        /// <summary>Pine forest.</summary>
        ForestMural,

        /// <summary>Space.</summary>
        SpaceMural,

        /// <summary>Rainbow.</summary>
        RainbowMural,

        /// <summary>Sea waves.</summary>
        WaveMural,

        /// <summary>Louvred doors.</summary>
        LouvreShoe,

        /// <summary>Framed panel doors.</summary>
        FramedShoe,

        /// <summary>Flat doors, splayed legs.</summary>
        LeggedShoe,

        /// <summary>Fluted doors.</summary>
        FlutedShoe,

        /// <summary>Open slanted shelves.</summary>
        ShelfShoe,

        /// <summary>Long bar pulls.</summary>
        BarPullTilt,

        /// <summary>On wooden legs.</summary>
        LeggedTilt,

        /// <summary>Drawer on top.</summary>
        DrawerTopTilt,

        /// <summary>Slatted flaps.</summary>
        SlatTilt,

        /// <summary>Cane flaps.</summary>
        CaneTilt,

        /// <summary>Splayed round legs.</summary>
        SplayedBench,

        /// <summary>Panel sides.</summary>
        PanelSideBench,

        /// <summary>Slatted seat.</summary>
        SlatSeatBench,

        /// <summary>Black metal frame.</summary>
        MetalBench,

        /// <summary>Drawers under seat.</summary>
        DrawerHallBench,

        /// <summary>Hooks on a board.</summary>
        BoardHooks,

        /// <summary>Knob-ended pegs.</summary>
        KnobHooks,

        /// <summary>Double hooks.</summary>
        DoubleHooks,

        /// <summary>Hooks on a metal rod.</summary>
        BarHooks,

        /// <summary>Fold-down blocks.</summary>
        BlockHooks,

        /// <summary>Plank shelf, side supports.</summary>
        PlankHookShelf,

        /// <summary>Slatted shelf, guard rail.</summary>
        SlatHookShelf,

        /// <summary>Cubbies under shelf.</summary>
        CubbyHookShelf,

        /// <summary>Black metal brackets.</summary>
        BracketHookShelf,

        /// <summary>Mirror panel.</summary>
        MirrorHookShelf,

        /// <summary>Round pegs.</summary>
        RoundPegRail,

        /// <summary>Knob pegs.</summary>
        KnobPegRail,

        /// <summary>Square pegs.</summary>
        SquarePegRail,

        /// <summary>Scalloped board.</summary>
        ScallopPegRail,

        /// <summary>Disc pegs.</summary>
        DiscPegRail,

        /// <summary>Panelled back.</summary>
        PanelHallTree,

        /// <summary>Slatted back.</summary>
        SlatHallTree,

        /// <summary>Black metal frame.</summary>
        MetalHallTree,

        /// <summary>Mirror back.</summary>
        MirrorHallTree,

        /// <summary>Cubbies under seat.</summary>
        CubbyHallTree,

        /// <summary>Straight tube frame.</summary>
        TubeClothesRail,

        /// <summary>Wooden A-frame.</summary>
        AFrameClothesRail,

        /// <summary>Slatted bottom shelf.</summary>
        ShelfClothesRail,

        /// <summary>Arched top.</summary>
        ArchClothesRail,

        /// <summary>Double bar.</summary>
        DoubleClothesRail,

        /// <summary>Tripod feet.</summary>
        TripodCoatStand,

        /// <summary>Round weighted base.</summary>
        DiscCoatStand,

        /// <summary>Spiral pegs.</summary>
        BranchCoatStand,

        /// <summary>Upturned arms.</summary>
        CurvedCoatStand,

        /// <summary>Square post, cross base.</summary>
        CrossCoatStand,

        /// <summary>Solid drum, band.</summary>
        DrumUmbrella,

        /// <summary>Open wire frame.</summary>
        WireUmbrella,

        /// <summary>Slotted sides.</summary>
        SlottedUmbrella,

        /// <summary>Square open frame.</summary>
        SquareFrameUmbrella,

        /// <summary>Ribbed drum.</summary>
        RibbedUmbrella,

        /// <summary>Straight cylinder.</summary>
        StraightCeramic,

        /// <summary>Flared top.</summary>
        FlaredCeramic,

        /// <summary>White bands.</summary>
        BandedCeramic,

        /// <summary>Rounded belly.</summary>
        BellyCeramic,

        /// <summary>Square.</summary>
        SquareCeramic,

        /// <summary>Solid side panels.</summary>
        PanelLaundryShelves,

        /// <summary>Slatted shelves, square posts.</summary>
        SlatLaundryShelves,

        /// <summary>Black metal frame.</summary>
        MetalLaundryShelves,

        /// <summary>Chrome wire shelves.</summary>
        WireLaundryShelves,

        /// <summary>Leaning ladder.</summary>
        LadderLaundryShelves,

        /// <summary>Concertina arms.</summary>
        ConcertinaAirer,

        /// <summary>Tilt-out frame.</summary>
        FrameAirer,

        /// <summary>Wooden wall ladder.</summary>
        LadderWallAirer,

        /// <summary>Retractable lines.</summary>
        RetractLineAirer,

        /// <summary>Fan of arms.</summary>
        FanAirer,

        /// <summary>Fold-out wings.</summary>
        WingedAirer,

        /// <summary>Three-tier tower.</summary>
        TowerAirer,

        /// <summary>A-frame.</summary>
        AFrameAirer,

        /// <summary>Flat top, crossed legs.</summary>
        FlatTopAirer,

        /// <summary>Scissor tower.</summary>
        ScissorAirer,

        /// <summary>Arched iron ends, laths.</summary>
        ArchEndPulley,

        /// <summary>Wooden end boards.</summary>
        FlatEndPulley,

        /// <summary>Tube frame.</summary>
        TubePulley,

        /// <summary>Two levels.</summary>
        TwoTierPulley,

        /// <summary>Oval hoop.</summary>
        OvalPulley,

        /// <summary>Crossed metal legs.</summary>
        XLegBoard,

        /// <summary>Single column, H foot.</summary>
        TBaseBoard,

        /// <summary>Crossed wooden legs.</summary>
        WoodLegBoard,

        /// <summary>Wire shelf underneath.</summary>
        ShelfBoard,

        /// <summary>Wire iron rest.</summary>
        IronRestBoard,

        /// <summary>Flat door.</summary>
        FlatDoorBoard,

        /// <summary>Framed door.</summary>
        ShakerDoorBoard,

        /// <summary>Mirrored door.</summary>
        MirrorDoorBoard,

        /// <summary>Slatted door.</summary>
        SlatDoorBoard,

        /// <summary>Open niche, board showing.</summary>
        OpenNicheBoard,

        /// <summary>Side panels and shelves.</summary>
        PanelClosetRail,

        /// <summary>Black steel posts.</summary>
        PostClosetRail,

        /// <summary>Chrome wire shelves.</summary>
        WireClosetRail,

        /// <summary>Wall track and brackets.</summary>
        TrackClosetRail,

        /// <summary>Rolling rack on casters.</summary>
        RollingClosetRail,

        /// <summary>Flat grooved fronts.</summary>
        FlatDrawerIsland,

        /// <summary>Framed fronts with knobs.</summary>
        ShakerDrawerIsland,

        /// <summary>Flat fronts with bar pulls.</summary>
        BarPullIsland,

        /// <summary>Drawers over an open bay.</summary>
        OpenBayIsland,

        /// <summary>Slim legs and shallow drawers.</summary>
        LeggedIsland,

        /// <summary>Slanted shelves.</summary>
        SlantShoeShelves,

        /// <summary>Cubby grid.</summary>
        CubbyShoeShelves,

        /// <summary>Slatted shelves.</summary>
        SlatShoeShelves,

        /// <summary>Chrome wire shelves.</summary>
        WireShoeShelves,

        /// <summary>Black frame with rod rests.</summary>
        RodShoeShelves,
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
