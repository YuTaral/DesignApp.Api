using System.Net;
using System.Net.Http.Json;

namespace DesignApp.IntegrationTests;

/// <summary>End-to-end tests of the blog's read marks over HTTP: only for a signed-in user, kept apart per user.</summary>
/// <param name="factory">The API running against test containers.</param>
public class BlogApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Password = "correct horse battery";

    [Fact]
    public async Task A_guest_cannot_read_or_mark_posts()
    {
        using var guest = factory.CreateClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await guest.GetAsync("/api/blog/reads")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await guest.PutAsJsonAsync("/api/blog/reads/plan-a-room-in-3d", new { read = true })).StatusCode);
    }

    [Fact]
    public async Task A_user_marks_and_unmarks_posts_and_marks_are_per_user()
    {
        using var reader = await SignedUpAsync();
        using var other = await SignedUpAsync();

        Assert.Empty(await ReadsAsync(reader));

        Assert.Equal(HttpStatusCode.NoContent, (await reader.PutAsJsonAsync("/api/blog/reads/small-room-layouts", new { read = true })).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await reader.PutAsJsonAsync("/api/blog/reads/plan-a-room-in-3d", new { read = true })).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await reader.PutAsJsonAsync("/api/blog/reads/plan-a-room-in-3d", new { read = true })).StatusCode);

        Assert.Equal(["plan-a-room-in-3d", "small-room-layouts"], await ReadsAsync(reader));
        Assert.Empty(await ReadsAsync(other));

        Assert.Equal(HttpStatusCode.NoContent, (await reader.PutAsJsonAsync("/api/blog/reads/plan-a-room-in-3d", new { read = false })).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await reader.PutAsJsonAsync("/api/blog/reads/never-marked", new { read = false })).StatusCode);

        Assert.Equal(["small-room-layouts"], await ReadsAsync(reader));
    }

    [Fact]
    public async Task A_slug_that_cannot_be_a_post_is_refused_and_not_stored()
    {
        using var reader = await SignedUpAsync();
        var tooLong = new string('a', 101);

        foreach (var slug in new[] { "Has-Capitals", "two--dashes", "-leading", "trailing-", "with_underscore", tooLong })
        {
            Assert.Equal(HttpStatusCode.NotFound, (await reader.PutAsJsonAsync($"/api/blog/reads/{slug}", new { read = true })).StatusCode);
        }

        Assert.Empty(await ReadsAsync(reader));
    }

    [Fact]
    public async Task Anyone_sees_a_posts_votes_and_a_signed_in_user_likes_dislikes_and_takes_back()
    {
        using var fan = await SignedUpAsync();
        using var critic = await SignedUpAsync();
        using var guest = factory.CreateClient();
        var slug = $"vote-{Guid.NewGuid():N}";

        Assert.Equal(HttpStatusCode.Unauthorized, (await guest.PutAsJsonAsync($"/api/blog/votes/{slug}", new { vote = "Like" })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await fan.PutAsJsonAsync($"/api/blog/votes/{slug}", new { vote = "Love" })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await fan.PutAsJsonAsync("/api/blog/votes/Not_A_Slug", new { vote = "Like" })).StatusCode);

        var liked = await VoteAsync(fan, slug, "Like");
        var again = await VoteAsync(fan, slug, "Like");
        var disliked = await VoteAsync(critic, slug, "Dislike");

        Assert.Equal((1, 0, "Like"), (liked.Likes, liked.Dislikes, liked.Mine));
        Assert.Equal((1, 0, "Like"), (again.Likes, again.Dislikes, again.Mine));
        Assert.Equal((1, 1, "Dislike"), (disliked.Likes, disliked.Dislikes, disliked.Mine));

        var asGuest = await VotesOfAsync(guest, slug);
        var asFan = await VotesOfAsync(fan, slug);

        Assert.Equal((1, 1, "None"), (asGuest.Likes, asGuest.Dislikes, asGuest.Mine));
        Assert.Equal((1, 1, "Like"), (asFan.Likes, asFan.Dislikes, asFan.Mine));

        var changed = await VoteAsync(fan, slug, "Dislike");
        var withdrawn = await VoteAsync(critic, slug, "None");

        Assert.Equal((0, 2, "Dislike"), (changed.Likes, changed.Dislikes, changed.Mine));
        Assert.Equal((0, 1, "None"), (withdrawn.Likes, withdrawn.Dislikes, withdrawn.Mine));
        Assert.Equal((0, 1), ((await VotesOfAsync(guest, slug)).Likes, (await VotesOfAsync(guest, slug)).Dislikes));

        await VoteAsync(fan, slug, "None");

        Assert.DoesNotContain(await AllVotesAsync(guest), v => v.Slug == slug);
    }

    private sealed record VotesDto(string Slug, int Likes, int Dislikes, string Mine);

    /// <summary>Votes on a post and returns its votes.</summary>
    /// <param name="browser">The client.</param>
    /// <param name="slug">The post.</param>
    /// <param name="vote">Like, Dislike or None.</param>
    private static async Task<VotesDto> VoteAsync(HttpClient browser, string slug, string vote)
    {
        var response = await browser.PutAsJsonAsync($"/api/blog/votes/{slug}", new { vote });

        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<VotesDto>())!;
    }

    /// <summary>Every post's votes, as the client sees them.</summary>
    /// <param name="browser">The client.</param>
    private static async Task<VotesDto[]> AllVotesAsync(HttpClient browser)
    {
        var all = await browser.GetFromJsonAsync<VotesDto[]>("/api/blog/votes");

        return all!;
    }

    /// <summary>One post's votes, as the client sees them.</summary>
    /// <param name="browser">The client.</param>
    /// <param name="slug">The post.</param>
    private static async Task<VotesDto> VotesOfAsync(HttpClient browser, string slug)
    {
        var all = await AllVotesAsync(browser);

        return all.Single(v => v.Slug == slug);
    }

    /// <summary>The slugs a user has read.</summary>
    /// <param name="browser">The client.</param>
    private static async Task<string[]> ReadsAsync(HttpClient browser)
    {
        var slugs = await browser.GetFromJsonAsync<string[]>("/api/blog/reads");

        return slugs!;
    }

    /// <summary>A browser signed in as a new account.</summary>
    private async Task<HttpClient> SignedUpAsync()
    {
        var browser = factory.CreateClient();

        (await browser.PostAsJsonAsync("/api/account/sign-up", new { email = $"blog-{Guid.NewGuid():N}@example.com", password = Password })).EnsureSuccessStatusCode();

        return browser;
    }
}
