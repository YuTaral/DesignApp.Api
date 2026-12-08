using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using DesignApp.Application.Objects;
using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;
using F = DesignApp.Infrastructure.Constants.Ai.RoomBuilder.Photo.Fields;
using P = DesignApp.Infrastructure.Constants.Ai.RoomBuilder.Photo;
using RB = DesignApp.Infrastructure.Constants.Ai.RoomBuilder;

namespace DesignApp.Infrastructure.Ai.Claude;

/// <summary>
/// Reading a room photo into a plan, the same on the Claude API and on Claude Code: the message (the plan's rules and
/// the catalog to pick from), the answer's JSON schema (every field required, objects limited to the catalog's keys),
/// and reading the answer.
/// </summary>
internal static class PhotoPlanJson
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };
    private static readonly string[] Walls = [P.OnFloor, nameof(PlanWall.Back), nameof(PlanWall.Right), nameof(PlanWall.Front), nameof(PlanWall.Left)];
    private static readonly int[] Turns = [0, 90, 180, 270];
    private static readonly string[] ObjectFields =
        [F.Key, F.Variant, F.X, F.Y, F.Rotation, F.Width, F.Depth, F.Height, F.Color, F.Material, F.Wall, F.Along, F.Elevation, F.Decorations];
    private static readonly string[] PlanFields =
        [F.RoomType, F.RoomWidth, F.RoomLength, F.RoomHeight, F.WallColor, F.Walls, F.FloorColor, F.FloorType, F.CeilingLight, F.CameraX, F.CameraY, F.Objects,
            F.Finish, F.Architecture, F.Fittings, F.Worktop];
    private static readonly string[] WorktopFields = [F.WorktopMaterial, F.WorktopColor, F.Backsplash, F.BacksplashColor];
    private static readonly string[] FinishFields = [F.CeilingColor, F.TrimColor, F.WallSheen, F.FloorMaterial, F.LightTone, F.TimeOfDay];
    private static readonly string[] ArchitectureFields = [F.Ceiling, F.BeamColor, F.Mouldings, F.Wainscot, F.Casing];
    private static readonly string[] FittingFields =
        [F.CabinetFronts, F.GlassUpperCabinets, F.Handles, F.Hardware, F.KitchenSink, F.KitchenTap, F.Basin, F.TilePattern];

    /// <summary>The message: the photo's size, the plan's rules and the catalog.</summary>
    /// <param name="catalog">The objects to pick from.</param>
    /// <param name="width">The photo's width, in pixels.</param>
    /// <param name="height">The photo's height, in pixels.</param>
    public static string Message(IReadOnlyList<CatalogObject> catalog, int width, int height)
    {
        var text = new StringBuilder().AppendLine(P.Size(width, height));

        foreach (var rule in P.Rules)
        {
            text.AppendLine(rule);
        }

        foreach (var o in catalog)
        {
            var variants = (o.Variants ?? []).Select(v => $"{v.Key} = {v.Label} {v.Width} x {v.Depth} x {v.Height}");
            var materials = (o.Variants ?? []).SelectMany(v => v.Materials ?? []).Union(o.Materials ?? []).ToList();

            text.AppendLine(P.CatalogLine(o.Key, variants, materials, o.Decorations ?? []));
        }

        foreach (var line in P.Surfaces)
        {
            text.AppendLine(line);
        }

        return text.AppendLine(P.FloorMaterials(Plans.FloorMaterials)).ToString();
    }

    /// <summary>The answer's JSON schema.</summary>
    /// <param name="catalog">The objects it may name.</param>
    public static Dictionary<string, JsonElement> Schema(IReadOnlyList<CatalogObject> catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        var number = new { type = "number" };
        var text = new { type = "string" };
        var item = new
        {
            type = "object",
            additionalProperties = false,
            required = ObjectFields,
            properties = new Dictionary<string, object>
            {
                [F.Key] = new { type = "string", @enum = catalog.Select(o => o.Key).ToArray() },
                [F.Variant] = text,
                [F.X] = number,
                [F.Y] = number,
                [F.Rotation] = new { type = "integer", @enum = Turns },
                [F.Width] = number,
                [F.Depth] = number,
                [F.Height] = number,
                [F.Color] = text,
                [F.Material] = text,
                [F.Wall] = new { type = "string", @enum = Walls },
                [F.Along] = number,
                [F.Elevation] = number,
                [F.Decorations] = new { type = "array", items = text },
            },
        };

        return new()
        {
            ["type"] = JsonSerializer.SerializeToElement("object"),
            ["additionalProperties"] = JsonSerializer.SerializeToElement(false),
            ["required"] = JsonSerializer.SerializeToElement(PlanFields),
            ["properties"] = JsonSerializer.SerializeToElement(new Dictionary<string, object>
            {
                [F.RoomType] = Choice<RoomType>(),
                [F.RoomWidth] = number,
                [F.RoomLength] = number,
                [F.RoomHeight] = number,
                [F.WallColor] = text,
                [F.Walls] = Choice<WallFinish>(),
                [F.FloorColor] = text,
                [F.FloorType] = Choice<FloorType>(),
                [F.CeilingLight] = Choice<CeilingLight>(),
                [F.CameraX] = number,
                [F.CameraY] = number,
                [F.Objects] = new { type = "array", items = item },
                [F.Finish] = Group(FinishFields, new Dictionary<string, object>
                {
                    [F.CeilingColor] = text,
                    [F.TrimColor] = text,
                    [F.WallSheen] = Choice<PaintSheen>(),
                    [F.FloorMaterial] = new { type = "string", @enum = Plans.FloorMaterials.Values.SelectMany(m => m).Distinct().Prepend("").ToArray() },
                    [F.LightTone] = Choice<LightTone>(),
                    [F.TimeOfDay] = Choice<TimeOfDay>(),
                }),
                [F.Architecture] = Group(ArchitectureFields, new Dictionary<string, object>
                {
                    [F.Ceiling] = Choice<CeilingStyle>(),
                    [F.BeamColor] = text,
                    [F.Mouldings] = new { type = "array", items = Choice<Moulding>() },
                    [F.Wainscot] = Choice<Wainscot>(),
                    [F.Casing] = Choice<Casing>(),
                }),
                [F.Fittings] = Group(FittingFields, new Dictionary<string, object>
                {
                    [F.CabinetFronts] = Choice<CabinetFronts>(),
                    [F.GlassUpperCabinets] = new { type = "boolean" },
                    [F.Handles] = Choice<HandleStyle>(),
                    [F.Hardware] = Choice<Hardware>(),
                    [F.KitchenSink] = Choice<KitchenSink>(),
                    [F.KitchenTap] = Choice<KitchenTap>(),
                    [F.Basin] = Choice<Basin>(),
                    [F.TilePattern] = Choice<TilePattern>(),
                }),
                [F.Worktop] = Group(WorktopFields, new Dictionary<string, object>
                {
                    [F.WorktopMaterial] = new { type = "string", @enum = Application.Constants.Builder.Layout.WorktopMaterials },
                    [F.WorktopColor] = text,
                    [F.Backsplash] = Choice<BacksplashKind>(),
                    [F.BacksplashColor] = text,
                }),
            }),
        };
    }

    /// <summary>A group of fields in the schema, every one required.</summary>
    /// <param name="required">Its fields.</param>
    /// <param name="properties">Each field's schema.</param>
    private static object Group(string[] required, Dictionary<string, object> properties)
    {
        return new { type = "object", additionalProperties = false, required, properties };
    }

    /// <summary>Reads the answer.</summary>
    /// <param name="json">The answer's JSON.</param>
    /// <returns>The plan as read, or a failure the user can read when the answer is malformed.</returns>
    public static Result<PhotoPlan> Parse(string json)
    {
        try
        {
            var answer = JsonSerializer.Deserialize<Answer>(json, Json);

            if (answer?.Objects is null || !Enum.IsDefined(answer.RoomType))
            {
                return Result.Failure<PhotoPlan>(RB.Messages.PhotoPlanFailed);
            }

            var objects = answer.Objects
                .Select(o => new PhotoPlanItem(o.Key ?? "", o.Variant ?? "", o.X, o.Y, o.Rotation, o.Width, o.Depth, o.Height, o.Color ?? "", o.Material ?? "",
                    Enum.TryParse<PlanWall>(o.Wall, out var wall) && o.Wall != P.OnFloor ? wall : null, o.Along, o.Elevation, o.Decorations))
                .ToList();

            var finish = answer.Finish is { } f && answer.Architecture is { } a && answer.Fittings is { } k
                ? new PhotoPlanFinish(f.CeilingColor ?? "", f.TrimColor ?? "", a.Ceiling, a.BeamColor ?? "", a.Mouldings ?? [], a.Wainscot, a.Casing, f.FloorMaterial ?? "",
                    f.WallSheen, f.LightTone, f.TimeOfDay,
                    new RoomFittings(k.CabinetFronts, k.GlassUpperCabinets, k.Handles, k.Hardware, k.KitchenSink, k.KitchenTap, k.Basin, k.TilePattern))
                : null;

            return new PhotoPlan(answer.RoomType, answer.WidthMetres, answer.LengthMetres, answer.HeightMetres, answer.WallColor ?? "", answer.Walls, answer.FloorColor ?? "",
                answer.FloorType, answer.CeilingLight, new OutlinePoint(answer.CameraX, answer.CameraY), objects, finish,
                answer.Worktop is { } w ? new PhotoPlanWorktop(w.Material ?? "", w.Color ?? "", w.Backsplash, w.BacksplashColor ?? "") : null);
        }
        catch (JsonException)
        {
            return Result.Failure<PhotoPlan>(RB.Messages.PhotoPlanFailed);
        }
    }

    /// <summary>A choice among an enum's names, for the schema.</summary>
    /// <typeparam name="T">The enum.</typeparam>
    private static object Choice<T>()
        where T : struct, Enum
    {
        return new { type = "string", @enum = Enum.GetNames<T>() };
    }

    /// <summary>The answer as Claude gives it.</summary>
    private sealed record Answer(RoomType RoomType, double WidthMetres, double LengthMetres, double HeightMetres, string? WallColor, WallFinish Walls, string? FloorColor,
        FloorType FloorType, CeilingLight CeilingLight, double CameraX, double CameraY, List<AnswerObject>? Objects, AnswerFinish? Finish,
        AnswerArchitecture? Architecture, AnswerFittings? Fittings, AnswerWorktop? Worktop);

    /// <summary>The answer's kitchen worktop.</summary>
    private sealed record AnswerWorktop(string? Material, string? Color, BacksplashKind Backsplash, string? BacksplashColor);

    /// <summary>The answer's finish.</summary>
    private sealed record AnswerFinish(string? CeilingColor, string? TrimColor, PaintSheen WallSheen, string? FloorMaterial, LightTone LightTone, TimeOfDay TimeOfDay);

    /// <summary>The answer's architecture.</summary>
    private sealed record AnswerArchitecture(CeilingStyle Ceiling, string? BeamColor, List<Moulding>? Mouldings, Wainscot Wainscot, Casing Casing);

    /// <summary>The answer's fittings.</summary>
    private sealed record AnswerFittings(CabinetFronts CabinetFronts, bool GlassUpperCabinets, HandleStyle Handles, Hardware Hardware, KitchenSink KitchenSink,
        KitchenTap KitchenTap, Basin Basin, TilePattern TilePattern);

    /// <summary>One object of the answer.</summary>
    private sealed record AnswerObject(string? Key, string? Variant, double X, double Y, int Rotation, double Width, double Depth, double Height, string? Color,
        string? Material, string? Wall, double Along, double Elevation, List<string>? Decorations);
}
