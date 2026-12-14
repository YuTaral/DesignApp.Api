using DesignApp.Domain.Exceptions;
using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.Domain.Entities;

/// <summary>
/// A room the user builds from scratch: its type, its walls (an outline on the floor plan whose walls bend at right
/// angles, a rectangle to start with, and the ceiling height) and their colors, and the objects placed on its floor
/// plan. Generating a photo of it makes an ordinary room.
/// </summary>
public sealed class RoomPlan
{
    private IReadOnlyList<PlanItem> _items = [];

    /// <summary>The plan's id.</summary>
    public Guid Id { get; private set; }

    /// <summary>The account or guest who owns it.</summary>
    public string OwnerId { get; private set; } = "";

    /// <summary>Its name.</summary>
    public string Name { get; private set; } = "";

    /// <summary>What kind of room it is, which decides the common objects offered.</summary>
    public RoomType RoomType { get; private set; }

    /// <summary>The room's overall width (its outline's extent across the plan), in metres.</summary>
    public double Width { get; private set; }

    /// <summary>The room's overall length (its outline's extent down the plan), in metres.</summary>
    public double Length { get; private set; }

    /// <summary>The room's walls on the floor plan, numbered clockwise from the top-left corner.</summary>
    public RoomOutline Outline { get; private set; } = RoomOutline.Rectangle(Constants.Plans.MinWallMetres, Constants.Plans.MinWallMetres);

    /// <summary>The ceiling height, in metres.</summary>
    public double Height { get; private set; }

    /// <summary>The walls' color.</summary>
    public HexColor WallColor { get; private set; }

    /// <summary>The floor's color.</summary>
    public HexColor FloorColor { get; private set; }

    /// <summary>What the floor is made of.</summary>
    public FloorType FloorType { get; private set; }

    /// <summary>The number of the wall the 3D view and the photo look at; the camera stands across the room from it.</summary>
    public int View { get; private set; }

    /// <summary>Where the camera stands to look at <see cref="View"/>: across from its middle, or in a near corner.</summary>
    public ViewCorner Corner { get; private set; }

    /// <summary>
    /// Where a photo the plan was read from was taken, on the plan (in centimetres), for <see cref="ViewCorner.Spot"/>;
    /// <c>null</c> when there is none.
    /// </summary>
    public OutlinePoint? CameraSpot { get; private set; }

    /// <summary>How the room is seen: <see cref="View"/>, <see cref="Corner"/> and <see cref="CameraSpot"/> together.</summary>
    public PlanView Viewpoint => new(View, Corner, CameraSpot);

    /// <summary>The objects placed in the room.</summary>
    public IReadOnlyList<PlanItem> Items => _items;

    /// <summary>Validate a temporary layout against the original shell without replacing the tracked items.</summary>
    public RoomPlan WithPhotoLayout(IReadOnlyList<PlanItem> items)
    {
        var snapshot = (RoomPlan)MemberwiseClone();
        snapshot.Update(Name, Outline, Height, WallColor, FloorColor, FloorType, Viewpoint, items, UpdatedAt, Finish);
        return snapshot;
    }

    /// <summary>Build a read-only photo snapshot without recoloring the persisted plan or changing item order.</summary>
    public RoomPlan ForPhoto(PhotoPalette? palette)
    {
        if (palette is null)
        {
            return this;
        }

        var snapshot = (RoomPlan)MemberwiseClone();
        snapshot._items = [.. _items.Select(item => item with { Color = palette.For(item) })];
        return snapshot;
    }

    /// <summary>The AI its photos are made with (and the rooms made from them use).</summary>
    public AiMode AiMode { get; private set; }

    /// <summary>When it was created.</summary>
    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>When it was last changed.</summary>
    public DateTimeOffset UpdatedAt { get; private set; }

    /// <summary>The plan's own design, which the rooms of its generated photos go into; <c>null</c> until there is one.</summary>
    public Guid? DesignId { get; private set; }

    /// <summary>How the walls and ceiling are finished and lit, and when the photo is taken.</summary>
    public RoomFinish Finish { get; private set; } = RoomFinish.Default;

    /// <summary>The uploaded room whose photo the plan was read from; <c>null</c> for a plan built from scratch.</summary>
    public Guid? FromRoomId { get; private set; }

    /// <summary>
    /// The new design the user started the plan for (in Build a room), made with this name and description when the
    /// first room of the plan's photos is added; <c>null</c> when the plan's photos go into an existing design or one
    /// named after the plan.
    /// </summary>
    public DesignDetails? NewDesign { get; private set; }

    private RoomPlan() { } // for EF Core

    /// <summary>Starts a room with its walls and no objects.</summary>
    /// <param name="id">The new plan's id.</param>
    /// <param name="ownerId">The account or guest who builds it.</param>
    /// <param name="name">Its name.</param>
    /// <param name="roomType">What kind of room it is.</param>
    /// <param name="width">The width, in metres.</param>
    /// <param name="length">The length, in metres.</param>
    /// <param name="height">The ceiling height, in metres.</param>
    /// <param name="wallColor">The walls' color.</param>
    /// <param name="floorColor">The floor's color.</param>
    /// <param name="floorType">What the floor is made of.</param>
    /// <param name="aiMode">The AI its photos are made with.</param>
    /// <param name="now">The current time.</param>
    /// <exception cref="DomainException">The name, type, walls, floor or AI are invalid.</exception>
    public static RoomPlan Create(Guid id, string ownerId, string name, RoomType roomType, double width, double length, double height,
        HexColor wallColor, HexColor floorColor, FloorType floorType, AiMode aiMode, DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ownerId);

        if (!Enum.IsDefined(roomType))
        {
            throw new DomainException(Constants.Messages.UnknownRoomType);
        }

        var plan = new RoomPlan
        {
            Id = id,
            OwnerId = ownerId,
            RoomType = roomType,
            AiMode = Enum.IsDefined(aiMode) ? aiMode : throw new DomainException(Constants.Messages.UnknownAiMode(aiMode)),
            CreatedAt = now,
        };

        plan.Update(name, RectangleOutline(width, length), height, wallColor, floorColor, floorType, PlanWall.Back, [], now);

        return plan;
    }

    /// <summary>Saves the room as the user left it: its name, walls, colors, floor, view and objects.</summary>
    /// <param name="name">Its name.</param>
    /// <param name="outline">Its walls on the floor plan.</param>
    /// <param name="height">The ceiling height, in metres.</param>
    /// <param name="wallColor">The walls' color.</param>
    /// <param name="floorColor">The floor's color.</param>
    /// <param name="floorType">What the floor is made of.</param>
    /// <param name="view">
    /// How the 3D view and the photo see it: the wall, where the camera stands, and the photo's spot (kept to the walls
    /// by <see cref="PlanView.Within"/>).
    /// </param>
    /// <param name="items">The objects.</param>
    /// <param name="now">The current time.</param>
    /// <param name="finish">How the walls and ceiling are finished and lit; <c>null</c> keeps the current one (without an accent wall the outline no longer has).</param>
    /// <exception cref="DomainException">
    /// The name, ceiling, floor, view or number of objects are invalid, or an object on a wall is on no wall of the room
    /// or doesn't fit on its wall.
    /// </exception>
    public void Update(string name, RoomOutline outline, double height, HexColor wallColor, HexColor floorColor,
        FloorType floorType, PlanView view, IReadOnlyList<PlanItem> items, DateTimeOffset now, RoomFinish? finish = null)
    {
        ArgumentNullException.ThrowIfNull(outline);
        ArgumentNullException.ThrowIfNull(view);
        ArgumentNullException.ThrowIfNull(items);
        var trimmed = (name ?? "").Trim();
        // A kept finish loses the own looks of walls the new outline no longer has; a new one must name its walls.
        var kept = finish ?? Finish.Within(outline.Walls.Count);
        var seen = view.Within(outline);

        if (trimmed.Length > Constants.Plans.MaxNameLength)
        {
            throw new DomainException(Constants.Messages.PlanName);
        }

        if (height is < Constants.Plans.MinHeightMetres or > Constants.Plans.MaxHeightMetres or double.NaN)
        {
            throw new DomainException(Constants.Messages.PlanWalls);
        }

        if (items.Count > Constants.Plans.MaxItems)
        {
            throw new DomainException(Constants.Messages.PlanItems);
        }

        if (!Enum.IsDefined(floorType))
        {
            throw new DomainException(Constants.Messages.PlanLook);
        }

        if (kept.OwnWalls.Any(w => w.Wall >= outline.Walls.Count))
        {
            throw new DomainException(Constants.Messages.PlanOwnWalls);
        }

        // A new finish must name a material of the floor's type; a kept one loses it when the floor's type changed.
        if (!Constants.Plans.IsFloorMaterial(floorType, kept.FloorMaterial))
        {
            kept = finish is null ? kept.WithFloorMaterial("") : throw new DomainException(Constants.Messages.PlanFloorMaterial);
        }

        foreach (var item in items)
        {
            if (item.Wall is not { } wall)
            {
                continue;
            }

            if (wall >= outline.Walls.Count)
            {
                throw new DomainException(Constants.Messages.PlanWallPlacement);
            }

            var (along, ceiling, slack) = (outline.WallLength(wall), height * 100, Constants.Plans.WallTolerance);

            if (item.X - item.Width / 2 < -slack || item.X + item.Width / 2 > along + slack || item.Elevation + item.Height > ceiling + slack)
            {
                throw new DomainException(Constants.Messages.PlanWallItem(item.Label));
            }
        }

        (Name, Outline, Width, Length, Height, WallColor, FloorColor) = (trimmed, outline, outline.WidthMetres, outline.LengthMetres, height, wallColor, floorColor);
        (FloorType, View, Corner, CameraSpot, Finish) = (floorType, seen.Wall, seen.Corner, seen.Spot, kept);
        _items = [.. items];
        UpdatedAt = now;
    }

    /// <summary>Saves a rectangular room (as <see cref="Update(string, RoomOutline, double, HexColor, HexColor, FloorType, PlanView, IReadOnlyList{PlanItem}, DateTimeOffset, RoomFinish)"/>).</summary>
    /// <param name="name">Its name.</param>
    /// <param name="width">The width, in metres.</param>
    /// <param name="length">The length, in metres.</param>
    /// <param name="height">The ceiling height, in metres.</param>
    /// <param name="wallColor">The walls' color.</param>
    /// <param name="floorColor">The floor's color.</param>
    /// <param name="floorType">What the floor is made of.</param>
    /// <param name="view">How the 3D view and the photo see it (a rectangle's walls are numbered as <see cref="PlanWall"/>).</param>
    /// <param name="items">The objects.</param>
    /// <param name="now">The current time.</param>
    /// <param name="finish">How the walls and ceiling are finished and lit; <c>null</c> keeps the current one.</param>
    /// <exception cref="DomainException">The room is too small or too big, or see the other overload.</exception>
    public void Update(string name, double width, double length, double height, HexColor wallColor, HexColor floorColor,
        FloorType floorType, PlanView view, IReadOnlyList<PlanItem> items, DateTimeOffset now, RoomFinish? finish = null)
    {
        if (!double.IsFinite(width) || !double.IsFinite(length))
        {
            throw new DomainException(Constants.Messages.PlanWalls);
        }

        Update(name, RectangleOutline(width, length), height, wallColor, floorColor, floorType, view, items, now, finish);
    }

    /// <summary>How long a wall is, in centimetres.</summary>
    /// <param name="wall">The wall's number.</param>
    public double WallCentimetres(int wall)
    {
        return Outline.WallLength(wall);
    }

    /// <summary>Makes a design the plan's own: the rooms of its generated photos go into it.</summary>
    /// <param name="designId">The design.</param>
    public void UseDesign(Guid designId)
    {
        DesignId = designId;
    }

    /// <summary>Takes the plan out of its design, so it is in none.</summary>
    public void LeaveDesign()
    {
        DesignId = null;
    }

    /// <summary>Notes the uploaded room whose photo the plan was read from, so the builder can show the photo beside it.</summary>
    /// <param name="roomId">The room.</param>
    public void ReadFrom(Guid roomId)
    {
        FromRoomId = roomId;
    }

    /// <summary>
    /// Chooses the design a new plan's photos go into: an existing one, or else a new one, made with these details when
    /// its first photo's room is added; neither when both are missing.
    /// </summary>
    /// <param name="designId">The existing design; none when missing.</param>
    /// <param name="newDesign">The new design's name and description, used without an existing design; none when missing.</param>
    public void ChooseDesign(Guid? designId, DesignDetails? newDesign)
    {
        if (designId is Guid id)
        {
            UseDesign(id);
        }
        else
        {
            NewDesign = newDesign;
        }
    }

    /// <summary>Gives the plan to another user: a guest who signs in keeps the plans made before, under the account.</summary>
    /// <param name="newOwnerId">The account's user id.</param>
    public void TransferTo(string newOwnerId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newOwnerId);
        OwnerId = newOwnerId;
    }

    /// <summary>A rectangular room's outline, with the walls' message when its size is out of bounds.</summary>
    /// <param name="width">The width, in metres.</param>
    /// <param name="length">The length, in metres.</param>
    /// <exception cref="DomainException">The room is too small or too big.</exception>
    public static RoomOutline RectangleOutline(double width, double length)
    {
        if (width is < Constants.Plans.MinWallMetres or > Constants.Plans.MaxWallMetres || length is < Constants.Plans.MinWallMetres or > Constants.Plans.MaxWallMetres)
        {
            throw new DomainException(Constants.Messages.PlanWalls);
        }

        return RoomOutline.Rectangle(width, length);
    }
}
