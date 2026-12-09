using DesignApp.Infrastructure.Ai.Claude;

using static DesignApp.Domain.Constants;

namespace DesignApp.UnitTests.Ai;

/// <summary>Reading Claude's answer for a product photo.</summary>
public class ProductPhotoJsonTests
{
    [Fact]
    public void A_good_answer_becomes_a_suggestion()
    {
        var result = ProductPhotoJson.Parse("""{"name":" Oak side table ","category":"Furniture","shape":"Cylinder","width":45.4,"depth":45,"height":50,"color":"#b8864b","material":"oak"}""");

        Assert.True(result.Succeeded);
        Assert.Equal(("Oak side table", ProductCategory.Furniture, ItemShape.Cylinder, 45.0, "oak"), (result.Value.Name, result.Value.Category, result.Value.Shape, result.Value.Width, result.Value.Material));
    }

    [Fact]
    public void Sizes_and_texts_are_kept_within_the_limits_and_a_bad_color_falls_back()
    {
        var long_name = new string('x', 200);
        var result = ProductPhotoJson.Parse($$"""{"name":"{{long_name}}","category":"Decor","shape":"Box","width":9999,"depth":0,"height":50,"color":"nope","material":""}""");

        Assert.True(result.Succeeded);
        Assert.Equal((DesignApp.Domain.Constants.Products.MaxNameLength, (double)DesignApp.Domain.Constants.Products.MaxSize, (double)DesignApp.Domain.Constants.Products.MinSize), (result.Value.Name.Length, result.Value.Width, result.Value.Depth));
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("""{"name":"","category":"Decor","shape":"Box","width":1,"depth":1,"height":1,"color":"#000000","material":""}""")]
    [InlineData("""{"name":"Rug","category":"Decor","shape":"Window","width":1,"depth":1,"height":1,"color":"#000000","material":""}""")]
    [InlineData("""{"name":"Rug","category":"Spaceship","shape":"Box","width":1,"depth":1,"height":1,"color":"#000000","material":""}""")]
    public void An_unusable_answer_is_a_failure_the_user_can_read(string json)
    {
        var result = ProductPhotoJson.Parse(json);

        Assert.False(result.Succeeded);
        Assert.Equal(DesignApp.Application.Constants.Messages.ProductSuggestFailed, result.Error);
    }
}
