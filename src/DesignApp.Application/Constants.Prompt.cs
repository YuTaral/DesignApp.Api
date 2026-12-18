using DesignApp.Application.Objects;
using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.Application;

/// <summary>The words of the photo prompts the room builder writes (see <c>PlanPrompt</c>), apart from the other constants.</summary>
public static partial class Constants
{
    /// <summary>The room builder's prompt words.</summary>
    public static partial class Builder
    {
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
            /// A redesign of a photo of a real room: what to change (areas, style, palette, the user's words), and what
            /// must stay, so the result is still the same room from the same spot.
            /// </summary>
            /// <param name="request">What the user chose.</param>
            public static string Redesign(DesignApp.Application.Objects.RedesignChoices request)
            {
                var room = System.Text.RegularExpressions.Regex.Replace(request.RoomType.ToString(), "(?<=[a-z])(?=[A-Z])", " ").ToLowerInvariant();
                var parts = new List<string> { $"Redesign the {room} in this interior photograph." };
                var kept = Enum.GetValues<RedesignArea>().Except(request.Areas);

                if (request.Areas.Count > 0)
                {
                    parts.Add($"Change only {string.Join("; ", request.Areas.Select(RedesignAreaWords))}. " +
                        $"Keep these exactly as they are in the photo, with the same color and material: {string.Join("; ", kept.Select(RedesignAreaWords))}. " +
                        "A new color or material stops at the edge of the parts being changed and does not spread to anything next to them.");
                }

                if (request.Style is { } style && RedesignStyleWords(style) is { Length: > 0 } look)
                {
                    parts.Add($"Give it a clearly {look} " +
                        "Make it look like a tasteful, lived-in home from an interiors magazine: express the style through a few well chosen " +
                        "materials, fabrics and shapes, not by adding its motifs to every surface.");
                }

                if (request.Palette is { } colors)
                {
                    parts.Add("The color palette is the most visible change and comes before the style's usual colors. " +
                        $"Recolor the largest surfaces being changed (such as wall paint, bedding, curtains, rug, upholstery or fronts) to {colors.Fabric.Value}, " +
                        $"use {colors.Cabinet.Value} as the secondary color, {colors.Accent.Value} for accents and {colors.Detail.Value} for small details.");
                }

                if (request.Words.Length > 0)
                {
                    parts.Add($"Also, as the owner asks: {request.Words}.");
                }

                parts.Add("Keep the architecture unchanged: the same walls, ceiling, windows, doors and openings, the same camera position, " +
                    "angle, lens and framing. Keep the pictures on the walls unless asked to change them. Do not add text or people. " +
                    "The result must look like a real photograph of this same room.");

                return string.Join(" ", parts);
            }

            /// <summary>A style in words for redesigning a whole room: its overall look, without per-object construction details.</summary>
            /// <param name="style">The style.</param>
            private static string RedesignStyleWords(PhotoStyle style)
            {
                return style switch
                {
                    PhotoStyle.Modern => "modern look: clean lines, smooth fronts, a few black or metal details.",
                    PhotoStyle.Scandinavian => "Scandinavian look: light wood, soft whites, wool and linen, simple rounded shapes.",
                    PhotoStyle.Boho => "boho look: rattan, woven and layered textiles, warm earthy tones, plants.",
                    PhotoStyle.Industrial => "industrial look: matte black metal, warm wood, some leather, concrete or charcoal tones.",
                    PhotoStyle.Japandi => "Japandi look: muted natural tones, light oak with some slats, linen, paper lamps, low calm shapes.",
                    PhotoStyle.MidCentury => "mid-century modern look: walnut wood, tapered legs, rounded shapes, a few retro accents.",
                    PhotoStyle.Farmhouse => "farmhouse look: painted shaker fronts, natural wood, linen, simple iron hardware.",
                    PhotoStyle.Coastal => "coastal look: airy whites, weathered wood, rattan, linen, soft sea tones.",
                    PhotoStyle.Minimalist => "minimalist look: few objects, plain flat surfaces, quiet neutral tones.",
                    PhotoStyle.Traditional => "traditional look: classic panelled furniture, rich woods, elegant fabrics, brass details.",
                    PhotoStyle.ArtDeco => "Art Deco look: velvet, brass, fluted details, deep colors, gentle geometric shapes.",
                    _ => "",
                };
            }

            /// <summary>A redesign area in words for the image model.</summary>
            /// <param name="area">The area.</param>
            private static string RedesignAreaWords(RedesignArea area)
            {
                return area switch
                {
                    RedesignArea.Walls => "the painted or papered wall surfaces (cabinets, wardrobes and doors are not walls)",
                    RedesignArea.Floor => "the flooring",
                    RedesignArea.Furniture => "all furniture and built-ins, including kitchen cabinets, wardrobes and upholstery",
                    RedesignArea.Lighting => "the lamps and light fittings",
                    _ => "the decor: textiles, curtains, art, plants and accessories",
                };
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
            /// <param name="corner">Whether the corner guide supplies the lens perspective.</param>
            public static string RealisticIntro(string room, bool corner = false)
            {
                var lens = corner ? "" : ", shot on a full-frame camera with a 24 mm lens";

                return $"Photorealistic real-estate interior photograph of a {room}{lens}, " +
                    "with level vertical lines. The image is only a layout sketch of this photo: keep its camera position, angle " +
                    "and framing. Preserve each object's place, size, outline and visible construction. Give the same " +
                    "surfaces realistic materials, lighting and shadows. Do not zoom out or show more of the room.";
            }

            /// <summary>
            /// The intro of a Realistic run's later photo: the first image is this view's layout sketch, the second the run's
            /// first photo, whose look every object keeps, each copied from its box there into its box here.
            /// </summary>
            /// <param name="room">The room type in words.</param>
            /// <param name="corner">Whether the corner guide supplies the lens perspective.</param>
            public static string RealisticIntroWithReference(string room, bool corner = false)
            {
                return $"Photorealistic real-estate interior photograph of the same {room}, from exactly the camera position, angle " +
                    "and framing of the first image, with level vertical lines; do not zoom out or show more of the room. The first " +
                    "image is a layout sketch of this view: preserve each object's place, size, outline and construction. " +
                    "The second image is a photograph of this same room taken from another camera position: every object, " +
                    "its materials, colors, patterns and decorations, and the walls, floor and light look exactly as they do in the " +
                    "second image, now seen from the first image's camera. Take only their look from the second image, never its " +
                    "camera or framing. Each object is copied from its box in the second image into its box in this view, and only there: " +
                    "where the first image shows bare floor or wall, this view shows bare floor or wall, even if the second image has an " +
                    "object at that place in its own frame." +
                    (corner ? "" : " Full-frame camera, 24 mm lens.");
            }

            /// <summary>Locks projected object scale and crop to the guide for every corner view.</summary>
            public const string KeepCornerScale =
                "Use the perspective of image one. Keep each object's on-screen width, height, and points of contact with the floor at the same " +
                "positions as in image one. Keep the same size relationship between near and distant objects. " +
                "Keep furniture cut off by the frame or hidden behind another object cropped in the same places.";

            /// <summary>The most uploaded product images used as appearance references in a photo.</summary>
            public const int MaxUploadReferences = 12;

            /// <summary>Explains the independent product crops supplied to a later Realistic view.</summary>
            public static string RealisticIntroWithProductReferences(string room, bool corner = false)
            {
                return RealisticIntro(room, corner) + " Image two is a separate contact sheet of product appearances. " +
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

            /// <summary>Catalog name of the barrel sofa, whose channelled back its name doesn't say.</summary>
            public const string BarrelSofa = "curved barrel sofa";

            /// <summary>Retains the barrel sofa's channelled back.</summary>
            public const string BarrelSofaDetail = "The curved barrel sofa's back is upholstered in narrow vertical channels, side by side along the whole curve.";

            /// <summary>The word in a name that gives an object an arch.</summary>
            public const string ArchedWord = "arched";

            /// <summary>The words in a name that make an arched object a piece with arched doors.</summary>
            public static readonly string[] ArchedDoorWords = ["armoire", "wardrobe", "cabinet", "tower"];

            /// <summary>Retains the arched panels on an arched piece's doors.</summary>
            /// <param name="name">The object's name.</param>
            public static string ArchedDoors(string name)
            {
                return $"Each door of the {name} has its own tall arched panel, rounded at the top.";
            }

            /// <summary>The words in the name of a table for folding laundry.</summary>
            public const string FoldingStation = "folding station";

            /// <summary>Keeps a sink from being invented on a folding station, which looks like a vanity.</summary>
            public const string FoldingStationDetail = "The folding station's top is one unbroken flat worktop for folding clothes, with no sink, basin or tap.";

            /// <summary>The legs and hardware of each design style whose finish a photo otherwise loses.</summary>
            public static readonly IReadOnlyDictionary<string, string> StyleTrims = new Dictionary<string, string>
            {
                ["OrganicModern"] = "light oak",
                ["Japandi"] = "smoked oak",
                ["QuietLuxury"] = "walnut",
                ["ArtDeco"] = "polished brass gold",
                ["NewHeritage"] = "dark walnut",
            };

            /// <summary>An object's legs and hardware in its style's finish.</summary>
            /// <param name="name">The object's name.</param>
            /// <param name="finish">The finish in words.</param>
            public static string StyleTrim(string name, string finish)
            {
                return $"Wherever the {name} shows legs, feet, handles or a frame, they are {finish}.";
            }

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

            /// <summary>Keep accents consistent between camera views, even when only some furniture is visible.</summary>
            public static string Palette(DesignApp.Domain.Objects.PhotoPalette? colors)
            {
                return colors is null ? "" : $" Furniture palette: upholstery {colors.Fabric}, cabinetry and tables {colors.Cabinet}, chairs and rugs {colors.Accent}, lamps and frames {colors.Detail}. Preserve walls, flooring and uploaded products.";
            }

            /// <summary>Keep product notes outside the provider's short box descriptions.</summary>
            /// <param name="note">Appearance requested for this object only.</param>
            public static string ItemNote(string? note)
            {
                return note is null ? "" : $", for this item only ({note.ReplaceLineEndings(" ")})";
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
            /// The daylight through the windows: orientation and the direction of natural light, with controlled exposure.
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
                    : $"The {sun} daylight comes from the {sunThrough}-facing windows, softened by the glass and any fitted coverings.";

                return $"The windows face {facing}. {light} Balance exposure for the room and windows. Keep the glass, outdoor view and " +
                    "any blinds or curtains legible. Use gentle falloff and avoid blown-out highlights, hard sun patches and glare.";
            }

            /// <summary>Keeps seating grounded and protects the finish of adjacent cabinetry.</summary>
            public const string KitchenSeatingShadows = "Keep subtle floor contact shadows under chairs and stools. Keep any island worktop and " +
                "cabinet fronts clear of chair- or stool-shaped shadows and strong reflections.";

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
                    TimeOfDay.GoldenHour => "Warm, low golden-hour daylight gives the room a softly lit look.",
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
                return FinishStyle(StyleDetails(style));
            }

            /// <summary>Material and construction details shared by planned and automatic designs.</summary>
            private static string StyleDetails(PhotoStyle style)
            {
                return style switch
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
            }

            // The dominant finish belongs on broad, visible surfaces even in rooms without upholstery.
            private static readonly Dictionary<RoomType, (string Main, string Secondary)> FurnitureSurfaces = new()
            {
                [RoomType.LivingRoom] = ("sofa upholstery and large seating", "tables and media storage"),
                [RoomType.Bedroom] = ("duvet and headboard", "bedside tables and wardrobe"),
                [RoomType.Kitchen] = ("cabinet fronts and island panels", "worktops and open shelves"),
                [RoomType.Bathroom] = ("vanity fronts, storage and bath textiles", "countertop and shelving"),
                // The tabletop fills much of the view. Keep the material texture while giving it the dominant finish.
                [RoomType.DiningRoom] = ("the full dining tabletop, chair backs and seats, and sideboard fronts where present. " +
                    "Tint the tabletop itself in this dominant color, retaining the grain or surface texture", "the table base and chair frames"),
                [RoomType.HomeOffice] = ("desk panels and storage fronts", "chair and desktop"),
                [RoomType.KidsRoom] = ("bedding and toy storage fronts", "desk and shelving"),
                [RoomType.Hallway] = ("coat storage and shoe cabinet fronts", "bench and console"),
                [RoomType.Laundry] = ("cupboard and drawer fronts", "worktop and shelves"),
                [RoomType.WalkInCloset] = ("wardrobe fronts and inner panels", "shelves and drawer fronts"),
            };

            /// <summary>In automatic mode the first two swatches follow room function, independent of material.</summary>
            private static string FurniturePalette(RoomType room, PhotoPalette colors)
            {
                var (main, secondary) = FurnitureSurfaces[room];
                return "The palette takes priority over style conventions. Target visible furnishing area only, excluding the room shell, appliances and plumbing fixtures. " +
                    $"Dominant {colors.Fabric} (60%) on {main}. Secondary {colors.Cabinet} (30%) on {secondary}. " +
                    $"Accent {colors.Accent} (10%) on small accessories. Reserve {colors.Detail} for tiny hardware and trim. " +
                    $"Make {colors.Fabric} the largest furnishing color. Preserve its hue and depth under neutral light. ";
            }

            /// <summary>Describe only measured furniture, independent of style, finish and camera visibility.</summary>
            private static string FurnitureScale(RoomType type, IReadOnlyList<PlanItem>? layout)
            {
                if (layout is null || layout.Count == 0)
                {
                    return "";
                }

                var pieces = layout.Where(i => i.Wall is null && i.Shape is ItemShape.Sofa or ItemShape.Bed or ItemShape.Box
                    or ItemShape.Table or ItemShape.Chair or ItemShape.Rounded or ItemShape.Cylinder)
                    .GroupBy(i => (i.Label, i.Width, i.Depth, i.Height))
                    .Select(group =>
                    {
                        var (label, width, depth, height) = group.Key;
                        var count = group.Count();

                        return FormattableString.Invariant($"{count} × {label} {width:0.#}×{depth:0.#}×{height:0.#}");
                    });
                var circulation = type switch
                {
                    RoomType.Kitchen => $"Keep {Layout.KitchenAisle} cm work aisles around any planned island. Never add an unlisted island, table or stools. ",
                    RoomType.Bedroom => "Keep the bed footprint fixed. Preserve access beside and beyond the bed. ",
                    RoomType.LivingRoom => "Keep sofas straight. Never add a chaise, sectional return, extra seating or unlisted coffee table. ",
                    _ => "",
                };

                return $"Room inventory (count × item, width×depth×height in cm): {string.Join(", ", pieces)}. " +
                    "Render only what this camera sees. No zoom or wider lens to fit hidden pieces. Preserve clear routes and add no floor furniture. " +
                    circulation;
            }

            /// <summary>Clean up an aligned kitchen photograph while retaining the pose and colors of the registered image.</summary>
            internal static string KitchenAlignment(DesignApp.Domain.Entities.RoomPlan plan, PhotoStyle style, PhotoPalette colors)
            {
                return "Finish image 1 as a realistic photograph preserving its exact framing, object positions, proportions and empty foreground. " +
                    "Image 1 is already aligned to the desired camera. Image 2 is the 3D geometry reference for the rear ceiling corners, island width and aisle. " +
                    "Make small corrections to textures and lighting. Keep ceiling pendants hanging vertically and keep appliance, cabinet and room edges straight and upright. Preserve the island edges, stool positions, and wall junctions in the frame. " +
                    $"Keep walls {plan.WallColor} and {plan.FloorType} flooring {plan.FloorColor}. " +
                    FurniturePalette(plan.RoomType, colors) +
                    $"Apply {StyleDetails(style)} through form, construction and texture only. Tint materials to the assigned colors. " +
                    "Soft daylight, accurate shadows, realistic material textures. No text or labels.";
            }

            /// <summary>Anchor one Automatic photo to the guide's lens and projected object outlines.</summary>
            internal static string AutomaticFrame(IReadOnlyList<PlanItem> items, IReadOnlyList<ItemBox>? boxes)
            {
                const string camera = " Image 1 fixes the camera position, lens, crop and vanishing points. " +
                    "Keep wall and ceiling junctions, object silhouettes, facing, occlusion and empty floor in the same screen positions. " +
                    "Do not zoom, pull back or widen the lens. Change finishes and styling within those outlines.";

                if (boxes is null || boxes.Count == 0)
                {
                    return camera;
                }

                var dimensions = boxes.Select(box => FormattableString.Invariant(
                    $"{items[box.Item].Label}: [{box.Left * 100:0}, {box.Top * 100:0}, {box.Right * 100:0}, {box.Bottom * 100:0}]{(box.Occluded ? " (partly hidden)" : "")}"));

                return camera + " Projected outlines from image 1 in percent [left, top, right, bottom], measured from its top left. " +
                    "Keep these positions and apparent sizes. Leave hidden portions behind foreground objects. " +
                    string.Join("; ", dimensions) + ".";
            }

            /// <summary>Use measured geometry for placement and the chosen style for appearance. Subsequent views share the first design.</summary>
            public static string Automatic(DesignApp.Domain.Entities.RoomPlan plan, PhotoStyle style, PhotoPalette colors,
                bool referenced, string? instructions, IReadOnlyList<PlanItem>? layout = null, bool part = false)
            {
                ArgumentNullException.ThrowIfNull(plan);
                ArgumentNullException.ThrowIfNull(colors);
                var design = referenced
                    ? "Use image 2 only for the identity, materials, colors and physical placement of furnishings and openings. " +
                        "Keep them fixed in the room. Recalculate their visible faces, scale, overlap and screen positions from image 1. " +
                        "Let objects leave the frame and reveal previously hidden surfaces. Never copy image 2's composition."
                    : "Design the lighting, materials and decorative details. Leave clear walkways and use realistic dimensions.";
                var extra = string.IsNullOrWhiteSpace(instructions) ? "" : " " + Extra(instructions.Trim().TrimEnd('.'));
                var size = FormattableString.Invariant($"{plan.Width} × {plan.Length} m, ceiling {plan.Height} m");
                var subject = part ? "Photograph one part of a" : "Design and furnish a";

                return $"Create a photorealistic interior photograph with natural perspective. {subject} {Helpers.PlanPrompt.RoomWords(plan.RoomType)} ({size}). " +
                    "Image 1 is a measured 3D guide. Preserve the room proportions, wall junctions and framing. " +
                    "Keep the major furniture and openings shown at their exact scale, position and orientation. Keep clear floor areas open. " +
                    "Use the guide for geometry only. Redesign the furniture details, materials and finishes in the requested style. " +
                    FurnitureScale(plan.RoomType, layout) +
                    $"{design} " +
                    $"Keep walls {plan.WallColor} and {plan.FloorType} flooring {plan.FloorColor}. " +
                    FurniturePalette(plan.RoomType, colors) +
                    $"Apply {StyleDetails(style)} through form, construction and texture only. Tint materials to the assigned colors. " +
                    $"Soft daylight, accurate shadows, realistic material textures. No text or labels.{extra}";
            }

            /// <summary>
            /// What one of the automatic 360-degree photo's views shows, so the model draws only that (it drew the whole
            /// room's furniture in every view when it was given the room's list).
            /// </summary>
            /// <param name="objects">The names of the objects in the view, one per object.</param>
            public static string FaceObjects(IReadOnlyList<string> objects)
            {
                ArgumentNullException.ThrowIfNull(objects);

                if (objects.Count == 0)
                {
                    return "This view shows no furniture, openings or decor: only bare walls, floor and ceiling. ";
                }

                var named = objects.GroupBy(name => name).Select(group => $"{group.Count()} × {group.Key}");

                return $"This view shows only these objects: {string.Join(", ", named)}. Nothing else stands, hangs or lies in it. ";
            }

            /// <summary>Keep the original plan's construction and colors when applying finish details.</summary>
            private static string FinishStyle(string words)
            {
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
}
