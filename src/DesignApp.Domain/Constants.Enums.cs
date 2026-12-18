namespace DesignApp.Domain;

/// <summary>The domain's enums: room types, shapes, finishes, fittings, photo looks and styles, and the like.</summary>
public static partial class Constants
{
    /// <summary>Which AI a room or plan uses: to describe an object, and make and change photos.</summary>
    public enum AiMode
    {
        /// <summary>The built-in fakes: free, offline and instant.</summary>
        Fake,
        /// <summary>Claude and FLUX on fal.ai: real reading of photos and real photos, at about a cent each.</summary>
        Real,
    }

    /// <summary>What a gallery entry is: a whole design or one room's photos.</summary>
    public enum GalleryKind
    {
        /// <summary>A design, with the photos of its rooms.</summary>
        Design,
        /// <summary>A single room's photos.</summary>
        Room,
    }

    /// <summary>The orders the gallery can be listed in.</summary>
    public enum GallerySort
    {
        /// <summary>The most recently made public first.</summary>
        Newest,
        /// <summary>The longest public first.</summary>
        Oldest,
        /// <summary>By title, A to Z.</summary>
        Title,
        /// <summary>The best liked first (likes minus dislikes), then the most liked.</summary>
        MostLiked,
    }

    /// <summary>What a user thinks of a gallery item.</summary>
    public enum Vote
    {
        /// <summary>No vote: none cast, or taken back.</summary>
        None,
        /// <summary>A like.</summary>
        Like,
        /// <summary>A dislike.</summary>
        Dislike,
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
        /// <summary>
        /// A staircase up to the floor above, its footprint's width across and its depth along (its <see cref="ItemForm"/>:
        /// straight, an L or a U turn, or a spiral). It rises its whole height; the bottom step is at the front, the top at the back.
        /// </summary>
        Staircase,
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
        /// <summary>A staircase with a quarter turn: a flight, a square landing and a second flight (staircases).</summary>
        LTurn,
        /// <summary>A staircase with a half turn: a flight up the right side, a landing across the back and a flight down the left (staircases).</summary>
        UTurn,
        /// <summary>A round staircase around a central post (staircases).</summary>
        Spiral,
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
        /// <summary>The rendered pixels are saved directly, with no image synthesis.</summary>
        Render,
        /// <summary>Furnish an empty room from its dimensions, type, style and palette.</summary>
        Automatic,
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

    /// <summary>A part of a room that a redesign of its photo may change.</summary>
    public enum RedesignArea
    {
        /// <summary>Wall paint and wall finishes.</summary>
        Walls,
        /// <summary>The floor.</summary>
        Floor,
        /// <summary>Furniture and its upholstery.</summary>
        Furniture,
        /// <summary>Lamps and light fittings.</summary>
        Lighting,
        /// <summary>Textiles, art, plants and accessories.</summary>
        Decor,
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

    /// <summary>The kind of light on a room's ceiling, each one an object of the catalog.</summary>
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

    /// <summary>How serious a system log entry is.</summary>
    public enum SystemLogLevel
    {
        /// <summary>The request was refused because of what it asked (a broken rule, a bad body, a conflict).</summary>
        Warning,
        /// <summary>The server failed: an unexpected exception.</summary>
        Error,
    }
}
