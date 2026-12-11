using System.Reflection;
using DesignApp.Domain.Exceptions;
using DesignApp.Domain.Objects;
using static DesignApp.Domain.Constants;

namespace DesignApp.UnitTests.Builder;

/// <summary>The catalog's object styles, read from their data file.</summary>
public class ObjectStylesTests
{
    private static readonly HexColor Grey = HexColor.Parse("#8A8580");

    [Fact]
    public void Every_style_the_code_names_is_in_the_file()
    {
        var named = typeof(Styles).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.IsLiteral && field.Name == (string?)field.GetValue(null))
            .Select(field => field.Name)
            .ToList();

        var missing = named.Where(name => ObjectStyles.Find(name) != name).ToList();

        Assert.NotEmpty(named);
        Assert.Empty(missing);
    }

    [Fact]
    public void The_file_lists_the_design_styles_first_then_the_pieces()
    {
        var first = ObjectStyles.Names[0];
        var bench = ObjectStyles.Names.ToList().IndexOf("BenchSeat");

        Assert.Equal("Modern", first);
        Assert.True(ObjectStyles.IsDesignStyle("Glam"));
        Assert.False(ObjectStyles.IsDesignStyle("BenchSeat"));
        Assert.All(ObjectStyles.Names.Take(bench), name => Assert.True(ObjectStyles.IsDesignStyle(name)));
        Assert.True(ObjectStyles.KeepsConstruction(Styles.BridgeSink));
        Assert.False(ObjectStyles.KeepsConstruction("TrackArms"));
    }

    [Fact]
    public void A_style_is_found_in_any_letter_case_and_kept_as_the_catalog_spells_it()
    {
        var item = new PlanItem("sofa", ItemShape.Sofa, 200, 200, 220, 95, 85, 0, Grey, style: " trackarms ");

        Assert.Equal("TrackArms", item.Style);
        Assert.Null(ObjectStyles.Find("NoSuchStyle"));
        Assert.Throws<DomainException>(() => new PlanItem("sofa", ItemShape.Sofa, 200, 200, 220, 95, 85, 0, Grey, style: "NoSuchStyle"));
    }

    [Fact]
    public void A_style_can_word_itself_differently_on_some_objects()
    {
        var usual = ObjectStyles.Words("SlattedStool", "bar stool");
        var stepStool = ObjectStyles.Words("SlattedStool", "step stool");

        Assert.Equal("two treads with grooves along the top one", stepStool);
        Assert.NotEqual(stepStool, usual);
    }
}
