using static DesignApp.Domain.Constants;

namespace DesignApp.Application;

public static partial class Constants
{
    /// <summary>Furnishing rules for full-sphere automatic photos. Accessories are opt-in per object.</summary>
    internal static class Sphere
    {
        internal const string Projection = "Make one photorealistic full sphere interior panorama. Image 1 is the mandatory 2:1 " +
            "equirectangular 360 by 180 degree geometry and camera guide. Keep each object and opening at its exact scale and position. " +
            "Wrap seamlessly left to right with matching exposure. Top is ceiling zenith and bottom floor nadir. Keep vertical lines straight, " +
            "preserve curved latitude lines of the guide. Long furniture edges must appear straight in perspective. No collage or borders. ";
        internal const string Appearance = "Image 2 shows the same room from a different viewpoint. Use its appearance, never its camera. " +
            "Match its exact furniture and decoration details, colour grading, lighting, contact shadows, softness, materials and exposure. " +
            "Preserve the layout, object counts, openings and fixtures of image 1 including those outside the reference. No extra clutter. ";
        internal const string Contents = "Newly installed interior before move-in. Keep all furniture, fixtures, fitted window coverings, " +
            "upholstery, hardware, artwork and plants listed below. All specified curtains and blinds must be visible. " +
            "Storage units marked empty show every bare shelf and clear back panel. Add only decorations explicitly listed " +
            "for each numbered object. Leave all other surfaces bare. Keep bare floor bare.";
        internal const string Reference = " Image two is the same room. Match the furniture and materials only. Image one fixes the projection and placement.";
        internal const string Bare = " without added decor";
        internal const string EmptyShelf = ", completely bare uninterrupted wood surface from end to end, only the wall above";
        internal const string EmptyStorage = ", newly installed, completely empty including its top. Every compartment shows only bare shelf boards and an uninterrupted visible back panel, zero contents";
        internal const string EmptyCounter = ", clear work surface all the way to the edges, preserve fitted fixtures and appliances only, zero loose items";
        internal const string EmptyTable = ", completely bare top from edge to edge, uninterrupted surface finish, nothing resting on it";
        internal const string Tables = @"\b(tables?|sideboards?|desks?|nightstands?|dressers?|credenzas?|buffets?|tv stand|console unit|bedside cabinet|chest of drawers)\b";
        internal const string Fixtures = @"\b(lamp|light|mirror|clock|fan)\b";
        internal const string Counters = @"\b(countertops?|worktops?|counters?|island|vanity)\b";
        internal const string Shelf = "bathroom shelf";

        internal static readonly IReadOnlyDictionary<string, string> Storage = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["bookshelf"] = "tall open shelving unit",
            ["front-facing kids' bookshelf"] = "low open shelving unit",
            ["display cabinet"] = "glass-fronted storage cabinet",
            [Shelf] = "floating wall plank",
            ["open kitchen shelves"] = "open wall cubbies",
            ["wall shelves"] = "open wall shelving",
            ["open laundry shelving"] = "open laundry shelving",
            ["shoe shelving"] = "shoe shelving",
            ["open shelving with a hanging rail"] = "open shelving with a hanging rail",
        };

        // Match kitchen-panorama.ts, whose transient finishes are already in the guide.
        internal static (string Material, TimeOfDay Light) Kitchen(PhotoStyle style)
        {
            return style switch
            {
                PhotoStyle.Scandinavian => ("oak", TimeOfDay.Morning),
                PhotoStyle.Boho => ("terrazzo", TimeOfDay.GoldenHour),
                PhotoStyle.Industrial => ("concrete", TimeOfDay.Midday),
                PhotoStyle.Japandi => ("oak", TimeOfDay.GoldenHour),
                PhotoStyle.MidCentury => ("walnut", TimeOfDay.GoldenHour),
                PhotoStyle.Farmhouse => ("oak", TimeOfDay.Morning),
                PhotoStyle.Coastal => ("quartz", TimeOfDay.Morning),
                PhotoStyle.Minimalist => ("quartz", TimeOfDay.Midday),
                PhotoStyle.Traditional => ("Carrara marble", TimeOfDay.Morning),
                PhotoStyle.ArtDeco => ("Calacatta marble", TimeOfDay.Evening),
                _ => ("oak", TimeOfDay.Midday),
            };
        }
    }
}
