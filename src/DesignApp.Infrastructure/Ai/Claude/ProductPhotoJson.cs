using System.Text.Json;
using System.Text.Json.Serialization;
using DesignApp.Application.Objects;
using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;
using F = DesignApp.Infrastructure.Constants.Ai.RoomBuilder.ProductPhoto.Fields;
using RB = DesignApp.Infrastructure.Constants.Ai.RoomBuilder;

namespace DesignApp.Infrastructure.Ai.Claude;

/// <summary>Reading a product's photo into the upload form's details, the same on the Claude API and on Claude Code: the answer's JSON schema and reading the answer.</summary>
internal static class ProductPhotoJson
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };
    private static readonly string[] Shapes = [nameof(ItemShape.Box), nameof(ItemShape.Cylinder), nameof(ItemShape.WallBox)];

    /// <summary>The answer's JSON schema: every field required.</summary>
    public static Dictionary<string, JsonElement> Schema()
    {
        return new()
        {
            ["type"] = JsonSerializer.SerializeToElement("object"),
            ["additionalProperties"] = JsonSerializer.SerializeToElement(false),
            ["required"] = JsonSerializer.SerializeToElement(new[] { F.Name, F.Category, F.Shape, F.Width, F.Depth, F.Height, F.Color, F.Material }),
            ["properties"] = JsonSerializer.SerializeToElement(new Dictionary<string, object>
            {
                [F.Name] = new { type = "string" },
                [F.Category] = new { type = "string", @enum = Enum.GetNames<ProductCategory>() },
                [F.Shape] = new { type = "string", @enum = Shapes },
                [F.Width] = new { type = "number" },
                [F.Depth] = new { type = "number" },
                [F.Height] = new { type = "number" },
                [F.Color] = new { type = "string" },
                [F.Material] = new { type = "string" },
            }),
        };
    }

    /// <summary>Reads the answer, keeping every field within the product's limits.</summary>
    /// <param name="json">The answer.</param>
    /// <returns>The suggestion, or a failure the user can read.</returns>
    public static Result<ProductSuggestion> Parse(string json)
    {
        try
        {
            var answer = JsonSerializer.Deserialize<Answer>(json, Json);

            if (answer is null || string.IsNullOrWhiteSpace(answer.Name) || !Enum.IsDefined(answer.Category) || !Shapes.Contains(answer.Shape.ToString()))
            {
                return Result.Failure<ProductSuggestion>(Application.Constants.Messages.ProductSuggestFailed);
            }

            var color = HexColor.TryParse(answer.Color, out var parsed) ? parsed : HexColor.Parse(Colors.Fallback);

            return new ProductSuggestion(Cut(answer.Name, Products.MaxNameLength), answer.Category, answer.Shape, Side(answer.Width), Side(answer.Depth), Side(answer.Height), color,
                Cut(answer.Material ?? "", Products.MaxMaterialLength));
        }
        catch (JsonException)
        {
            return Result.Failure<ProductSuggestion>(Application.Constants.Messages.ProductSuggestFailed);
        }
    }

    /// <summary>A side kept in the allowed range.</summary>
    /// <param name="centimetres">The side Claude gave.</param>
    private static double Side(double centimetres)
    {
        return double.IsFinite(centimetres) ? Math.Clamp(Math.Round(centimetres), Products.MinSize, Products.MaxSize) : Products.MinSize;
    }

    /// <summary>A text cut to its limit.</summary>
    /// <param name="text">The text.</param>
    /// <param name="limit">The most characters.</param>
    private static string Cut(string text, int limit)
    {
        var trimmed = text.Trim();

        return trimmed.Length <= limit ? trimmed : trimmed[..limit];
    }

    /// <summary>The answer as Claude gives it.</summary>
    /// <param name="Name">Its name.</param>
    /// <param name="Category">Its category.</param>
    /// <param name="Shape">How it is drawn.</param>
    /// <param name="Width">Its width, in centimetres.</param>
    /// <param name="Depth">Its depth, in centimetres.</param>
    /// <param name="Height">Its height, in centimetres.</param>
    /// <param name="Color">Its color.</param>
    /// <param name="Material">What it is made of.</param>
    private sealed record Answer(string? Name, ProductCategory Category, ItemShape Shape, double Width, double Depth, double Height, string? Color, string? Material);
}
