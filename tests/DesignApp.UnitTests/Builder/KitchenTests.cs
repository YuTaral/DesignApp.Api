using DesignApp.Application.Helpers;
using DesignApp.Domain.Entities;
using DesignApp.Domain.Exceptions;
using DesignApp.Domain.Objects;
using DesignApp.Infrastructure.Builder;
using DesignApp.Infrastructure.Database;

using static DesignApp.Domain.Constants;

namespace DesignApp.UnitTests.Builder;

/// <summary>
/// A fitted kitchen: modules side by side (base units, appliances, tall units, what sits on the worktop and hangs above),
/// only on a plain floor block, offered by the kitchen catalog, worded in the photo prompt and stored with the plan.
/// </summary>
public class KitchenTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 11, 9, 0, 0, TimeSpan.Zero);
    private static readonly HexColor White = HexColor.Parse("#F4F1EA");

    /// <summary>A run of a tall fridge, a sink under a wall cabinet and a hob under a hood.</summary>
    private static KitchenLayout Run()
    {
        return new KitchenLayout(
        [
            new KitchenColumn(60, KitchenLower.TallFridge),
            new KitchenColumn(80, KitchenLower.Sink, KitchenMiddle.CoffeeMachine, KitchenUpper.GlassCabinet, KitchenUpper.Cabinet,
                new KitchenWallStyle(60), new KitchenWallStyle(35, CabinetFronts.Shaker, null, "#2e4057")),
            new KitchenColumn(60, KitchenLower.Hob, KitchenMiddle.None, KitchenUpper.Hood),
        ], KitchenPanel.ToWallCabinets);
    }

    /// <summary>A kitchen block along the back wall.</summary>
    /// <param name="layout">Its modules; <c>null</c> for none.</param>
    private static PlanItem Kitchen(KitchenLayout? layout)
    {
        return new PlanItem("fitted kitchen", ItemShape.Box, 200, 30, 200, 60, 220, 0, White, kitchen: layout);
    }

    [Fact]
    public void Floor_handles_are_independent_of_the_wall_rows_and_inherit_by_default()
    {
        var column = new KitchenColumn(60, KitchenLower.Drawers, upper: KitchenUpper.Cabinet,
            upperStyle: new KitchenWallStyle(handles: HandleStyle.Knob), lowerHandles: HandleStyle.Bar);

        Assert.Equal(HandleStyle.Bar, column.LowerHandles);
        Assert.Equal(HandleStyle.Knob, column.UpperStyle.Handles);
        Assert.Null(new KitchenColumn(60, KitchenLower.Cabinet).LowerHandles);
        Assert.Throws<DomainException>(() => new KitchenColumn(60, KitchenLower.Cabinet, lowerHandles: (HandleStyle)99));
    }

    [Fact]
    public void A_tall_module_has_nothing_on_the_worktop_or_above_it()
    {
        var pantry = new KitchenColumn(60, KitchenLower.Pantry);

        Assert.True(pantry.IsTall);
        Assert.False(new KitchenColumn(60, KitchenLower.Oven).IsTall);
        Assert.Throws<DomainException>(() => new KitchenColumn(60, KitchenLower.Pantry, KitchenMiddle.None, KitchenUpper.Cabinet));
        Assert.Throws<DomainException>(() => new KitchenColumn(60, KitchenLower.TallFridge, KitchenMiddle.Microwave));
    }

    [Fact]
    public void A_module_keeps_to_its_widths_and_lists()
    {
        Assert.Throws<DomainException>(() => new KitchenColumn(Plans.MinKitchenColumnCentimetres - 1, KitchenLower.Cabinet));
        Assert.Throws<DomainException>(() => new KitchenColumn(Plans.MaxKitchenColumnCentimetres + 1, KitchenLower.Cabinet));
        Assert.Throws<DomainException>(() => new KitchenColumn(double.NaN, KitchenLower.Cabinet));
        Assert.Throws<DomainException>(() => new KitchenColumn(60, (KitchenLower)99));
        Assert.Throws<DomainException>(() => new KitchenColumn(60, KitchenLower.Cabinet, (KitchenMiddle)99));
        Assert.Throws<DomainException>(() => new KitchenColumn(60, KitchenLower.Cabinet, KitchenMiddle.None, (KitchenUpper)99));
    }

    [Fact]
    public void A_second_row_stands_on_cabinets_or_shelves_and_a_row_keeps_to_its_heights()
    {
        var shaker = new KitchenWallStyle(40, CabinetFronts.Shaker, HandleStyle.Knob);
        var two = new KitchenColumn(60, KitchenLower.Cabinet, KitchenMiddle.None, KitchenUpper.Cabinet, KitchenUpper.OpenShelves, new KitchenWallStyle(70), shaker);

        Assert.Equal(KitchenUpper.OpenShelves, two.Upper2);
        Assert.Equal(shaker, two.Upper2Style);
        Assert.Equal(KitchenWallStyle.Default, new KitchenColumn(60, KitchenLower.Cabinet).UpperStyle);
        Assert.Throws<DomainException>(() => new KitchenColumn(60, KitchenLower.Cabinet, KitchenMiddle.None, KitchenUpper.Hood, KitchenUpper.Cabinet));
        Assert.Throws<DomainException>(() => new KitchenColumn(60, KitchenLower.Cabinet, KitchenMiddle.None, KitchenUpper.None, KitchenUpper.Cabinet));
        Assert.Throws<DomainException>(() => new KitchenColumn(60, KitchenLower.Pantry, KitchenMiddle.None, KitchenUpper.None, KitchenUpper.Cabinet));
        Assert.Throws<DomainException>(() => new KitchenWallStyle(Plans.MinKitchenWallRowCentimetres - 1));
        Assert.Throws<DomainException>(() => new KitchenWallStyle(Plans.MaxKitchenWallRowCentimetres + 1));
        Assert.Throws<DomainException>(() => new KitchenWallStyle(40, (CabinetFronts)99));
        Assert.Throws<DomainException>(() => new KitchenWallStyle(40, null, (HandleStyle)99));
        Assert.Throws<DomainException>(() => new KitchenWallStyle(40, null, null, "navy"));
        Assert.Equal("#2E4057", new KitchenWallStyle(40, null, null, "#2e4057").Color);
        Assert.Throws<DomainException>(() => new KitchenLayout([two], (KitchenPanel)99));
    }

    [Fact]
    public void Modules_add_up_to_the_width_and_nothing_stands_on_a_hob()
    {
        var layout = Run();

        Assert.Throws<DomainException>(() => new PlanItem("fitted kitchen", ItemShape.Box, 200, 30, 100, 60, 220, 0, White, kitchen: layout));
        Assert.Throws<DomainException>(() => new PlanItem("fitted kitchen", ItemShape.Box, 200, 30, 202, 60, 220, 0, White, kitchen: layout));
        Assert.Equal(200, new PlanItem("fitted kitchen", ItemShape.Box, 200, 30, 200.4, 60, 220, 0, White, kitchen: layout).Kitchen!.Columns.Sum(column => column.Width));
        Assert.Throws<DomainException>(() => new KitchenColumn(60, KitchenLower.Hob, KitchenMiddle.Microwave));
    }

    [Fact]
    public void A_layout_has_one_to_sixteen_modules()
    {
        var module = new KitchenColumn(60, KitchenLower.Cabinet);
        var most = Enumerable.Repeat(module, Plans.MaxKitchenColumns).ToList();
        var tooMany = Enumerable.Repeat(module, Plans.MaxKitchenColumns + 1).ToList();

        Assert.Equal(Plans.MaxKitchenColumns, new KitchenLayout(most).Columns.Count);
        Assert.Throws<DomainException>(() => new KitchenLayout([]));
        Assert.Throws<DomainException>(() => new KitchenLayout(tooMany));
    }

    [Fact]
    public void Only_a_plain_floor_block_is_a_fitted_kitchen()
    {
        var layout = Run();

        Assert.Equal(layout, Kitchen(layout).Kitchen);
        Assert.Throws<DomainException>(() => new PlanItem("sofa", ItemShape.Sofa, 200, 200, 200, 90, 85, 0, White, kitchen: layout));
        Assert.Throws<DomainException>(() => new PlanItem("upper cabinets", ItemShape.WallBox, 100, 0, 120, 35, 70, 0, White, wall: 0, elevation: 145, kitchen: layout));
        Assert.Throws<DomainException>(() => new PlanItem("fitted kitchen", ItemShape.Box, 200, 30, 200, 120, 220, 0, White, form: ItemForm.LShaped, kitchen: layout));
    }

    [Fact]
    public void Two_layouts_are_equal_when_their_modules_are()
    {
        var other = new KitchenLayout([.. Run().Columns.Skip(1)]);

        Assert.Equal(Run(), Run());
        Assert.Equal(Run().GetHashCode(), Run().GetHashCode());
        Assert.NotEqual(Run(), other);
    }

    [Fact]
    public void The_kitchen_catalog_offers_a_fitted_kitchen_in_three_lengths()
    {
        var catalog = new EmbeddedObjectCatalog();
        var kitchen = catalog.ForRoom(RoomType.Kitchen).Single(o => o.Key == "fitted-kitchen");

        Assert.Equal(WorktopSpot.Wall, kitchen.Worktop);
        Assert.Equal([180d, 300d, 420d], kitchen.Variants!.Select(v => v.Width).Order());
    }

    [Fact]
    public void The_photo_prompt_words_every_module_from_left_to_right()
    {
        var plan = RoomPlan.Create(Guid.CreateVersion7(Now), "user-1", "", RoomType.Kitchen, 4, 5, 2.6, White, White, FloorType.Tiles, AiMode.Fake, Now);

        plan.Update("", 4, 5, 2.6, White, White, FloorType.Tiles, PlanWall.Back, [Kitchen(Run())], Now);
        var prompt = PlanPrompt.Write(plan);

        Assert.Contains("a fitted kitchen run made, from left to right, of: a tall fridge freezer; a sink unit with a tap, a coffee machine on the worktop, a glass-front wall cabinet 60 cm high above, a wall cabinet 35 cm high with shaker doors in navy (#2E4057) in a second row above that; a hob in the worktop over a cupboard, a cooker hood above; the backsplash covers the wall from the worktop up to the wall cabinets", prompt, StringComparison.Ordinal);
    }

    [Fact]
    public void The_modules_are_stored_with_the_plan()
    {
        IReadOnlyList<PlanItem> items = [Kitchen(Run()), Kitchen(null)];

        var json = (string)PlanItemsJson.Converter.ConvertToProvider(items)!;
        var back = (IReadOnlyList<PlanItem>)PlanItemsJson.Converter.ConvertFromProvider(json)!;

        Assert.Equal(Run(), back[0].Kitchen);
        Assert.Equal(KitchenPanel.ToWallCabinets, back[0].Kitchen!.Panel);
        Assert.Equal(new KitchenWallStyle(35, CabinetFronts.Shaker, null, "#2E4057"), back[0].Kitchen!.Columns[1].Upper2Style);
        Assert.Null(back[1].Kitchen);
        Assert.Contains("\"Lower\":\"TallFridge\"", json, StringComparison.OrdinalIgnoreCase);
    }
}
