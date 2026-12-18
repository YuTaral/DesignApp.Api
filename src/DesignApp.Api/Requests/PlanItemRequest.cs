using static DesignApp.Domain.Constants;

namespace DesignApp.Api.Requests;

/// <summary>
/// One object of a built room, as sent and as returned. A window or door is on a <c>wall</c> instead of the floor: its
/// <c>x</c> is its middle along that wall, from the wall's left end as seen from inside the room facing it, <c>y</c> is 0,
/// and <c>elevation</c> is how high its bottom is above the floor.
/// </summary>
/// <param name="Label">What it is, such as "sofa".</param>
/// <param name="Shape">How it is drawn in 3D.</param>
/// <param name="X">Its middle across the room, in centimetres from the back-left corner seen from above.</param>
/// <param name="Y">Its middle along the room, in centimetres.</param>
/// <param name="Width">Its width, in centimetres.</param>
/// <param name="Depth">Its depth, in centimetres.</param>
/// <param name="Height">Its height, in centimetres.</param>
/// <param name="Rotation">Its turn, clockwise from above: 0, 90, 180 or 270 degrees.</param>
/// <param name="Color">Its color as #RRGGBB.</param>
/// <param name="Wall">The number of the wall a window or door is on (a rectangle's are 0 back, 1 right, 2 front, 3 left); null for other objects.</param>
/// <param name="Elevation">A window's height above the floor, in centimetres; 0 for other objects.</param>
/// <param name="Form">Its outline from above: Standard (a rectangle), LShaped (sofas, tables, boxes) or Round (tables, rugs).</param>
/// <param name="Parts">An L- or P-shaped object's parts (the usual ones when missing); null for other outlines.</param>
/// <param name="Decorations">The small things on it, such as "cushions", shown on it in the photo; none when missing.</param>
/// <param name="Material">What it is made of or covered in, such as "velvet"; none when missing or empty.</param>
/// <param name="Covering">A window's curtains or blinds; null for none, and for other objects.</param>
/// <param name="Worktop">A kitchen unit's worktop and backsplash; null for none, and for other objects.</param>
/// <param name="Lit">Whether a lamp or light is switched on; null to follow the time of day (on in the evening).</param>
/// <param name="Style">The chosen design style; missing for older objects.</param>
/// <param name="Sheen">How shiny it is (Matte, Satin, Gloss); null when not said.</param>
/// <param name="ProductId">The uploaded product it was made from, whose image is drawn on it; null for everything else.</param>
/// <param name="PhotoInstructions">Optional appearance details, absent in older plans.</param>
/// <param name="Kitchen">A fitted kitchen's modules (base units, appliances and wall cabinets side by side); null for everything else.</param>
/// <param name="Stairs">A staircase's step and riser colors; null to use its color for all, and for everything else.</param>
public sealed record PlanItemRequest(string? Label, ItemShape Shape, double X, double Y, double Width, double Depth, double Height, int Rotation, string? Color,
    int? Wall = null, double Elevation = 0, ItemForm Form = ItemForm.Standard, ItemPartsRequest? Parts = null, IReadOnlyList<string>? Decorations = null,
    string? Material = null, WindowCoveringRequest? Covering = null, WorktopRequest? Worktop = null, bool? Lit = null, Sheen? Sheen = null, string? Style = null, Guid? ProductId = null,
    KitchenRequest? Kitchen = null, string? PhotoInstructions = null, StairColorsRequest? Stairs = null);
