using System.Text.Json.Serialization;

namespace DesignApp.Infrastructure.Identity;

/// <summary>Who Google says an access token belongs to.</summary>
/// <param name="Sub">Google's lasting id of the person.</param>
/// <param name="Email">Their email.</param>
/// <param name="EmailVerified">Whether Google checked it.</param>
/// <param name="Hd">Their Google Workspace domain, if any.</param>
internal sealed record GoogleProfile(
    string? Sub, string? Email, [property: JsonPropertyName("email_verified")] bool EmailVerified, string? Hd);
