using System.Net.Http.Json;
using System.Text.Json;
using DesignApp.Api.Helpers;

namespace DesignApp.IntegrationTests;

/// <summary>The problem texts come back in the language the web app asks for, and in English otherwise.</summary>
/// <param name="factory">The API running against test containers.</param>
public class LanguageApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{

    [Fact]
    public async Task A_wrong_sign_in_is_answered_in_the_language_of_the_request()
    {
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add(DesignApp.Api.Constants.Languages.Header, "bg");

        using var response = await client.PostAsJsonAsync("/api/account/sign-in", new { email = "nobody@example.com", password = "whatever it is" });
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(DesignApp.Api.Constants.Languages.BulgarianTexts[DesignApp.Api.Constants.Messages.WrongCredentials], problem.GetProperty("detail").GetString());
        Assert.Equal(DesignApp.Api.Constants.Languages.BulgarianTexts[DesignApp.Api.Constants.Titles.SignInFailed], problem.GetProperty("title").GetString());
    }

    [Fact]
    public async Task Without_a_language_the_answer_stays_English()
    {
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync("/api/account/sign-in", new { email = "nobody@example.com", password = "whatever it is" });
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(DesignApp.Api.Constants.Messages.WrongCredentials, problem.GetProperty("detail").GetString());
    }

    [Theory]
    [InlineData("bg", "bg")]
    [InlineData("bg-BG,bg;q=0.9,en;q=0.5", "bg")]
    [InlineData("fr, bg;q=0.5", "bg")]
    [InlineData("en-US,en;q=0.9", "en")]
    [InlineData("de", "en")]
    [InlineData("", "en")]
    [InlineData(null, "en")]
    public void The_first_supported_language_of_the_header_is_picked(string? header, string expected)
    {
        Assert.Equal(expected, RequestLanguage.Pick(header));
    }

    [Fact]
    public void Every_bulgarian_text_is_filled_and_differs_from_its_english_source()
    {
        foreach (var (english, bulgarian) in DesignApp.Api.Constants.Languages.BulgarianTexts)
        {
            Assert.False(string.IsNullOrWhiteSpace(bulgarian), english);
            Assert.NotEqual(english, bulgarian);
        }
    }

    [Fact]
    public void Messages_with_names_and_numbers_are_translated_by_pattern()
    {
        var wall = ErrorText.Translate(DesignApp.Domain.Constants.Messages.PlanWallItem("Sofa"), DesignApp.Api.Constants.Languages.Bulgarian);
        var full = ErrorText.Translate(DesignApp.Application.Constants.Messages.PlanDesignAlreadyFull("Loft"), DesignApp.Api.Constants.Languages.Bulgarian);
        var unknown = ErrorText.Translate("Something nobody translated.", DesignApp.Api.Constants.Languages.Bulgarian);

        Assert.Contains("„Sofa“", wall);
        Assert.StartsWith("„Loft“ е пълен.", full);
        Assert.Contains(DesignApp.Api.Constants.Languages.BulgarianTexts[DesignApp.Domain.Constants.Messages.DesignFull], full);
        Assert.Equal("Something nobody translated.", unknown);
    }
}
