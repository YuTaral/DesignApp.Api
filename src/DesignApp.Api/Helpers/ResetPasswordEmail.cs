using System.Net;
using DesignApp.Application.Objects;

namespace DesignApp.Api.Helpers;

/// <summary>
/// Writes the password reset email. Mail readers ignore stylesheets, so the HTML is a table with its styles on each
/// element, in the web app's colors.
/// </summary>
internal static class ResetPasswordEmail
{
    /// <summary>The email with the reset link.</summary>
    /// <param name="email">The account's email.</param>
    /// <param name="link">Where to choose a new password.</param>
    public static EmailMessage Create(string email, string link)
    {
        return new EmailMessage(email, Constants.Messages.ResetSubject, Text(email, link), Html(email, link));
    }

    /// <summary>The plain-text version; the link has a line to itself.</summary>
    /// <param name="email">The account's email.</param>
    /// <param name="link">The reset link.</param>
    private static string Text(string email, string link)
    {
        return string.Join("\n\n",
            Constants.Messages.ResetGreeting,
            Constants.Messages.ResetReason(email),
            $"{Constants.Messages.ResetButton}:\n{link}",
            Constants.Messages.ResetExpiry,
            Constants.Messages.ResetNotYou,
            Constants.Messages.ResetSignature) + "\n";
    }

    /// <summary>The HTML version.</summary>
    /// <param name="email">The account's email.</param>
    /// <param name="link">The reset link.</param>
    private static string Html(string email, string link)
    {
        var href = WebUtility.HtmlEncode(link);

        return $"""
            <!DOCTYPE html>
            <html lang="en">
            <head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1"><title>{Encode(Constants.Messages.ResetSubject)}</title></head>
            <body style="margin:0;padding:0;background:#faf9f7;font-family:-apple-system,Segoe UI,Roboto,Helvetica,Arial,sans-serif;color:#1c1917;">
              <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="background:#faf9f7;padding:32px 16px;">
                <tr><td align="center">
                  <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="max-width:520px;">
                    <tr><td style="padding:0 4px 16px;font-size:18px;font-weight:700;color:#b64c1c;">DesignApp</td></tr>
                    <tr><td style="background:#ffffff;border:1px solid #e7e5e4;border-radius:16px;padding:32px;">
                      <h1 style="margin:0 0 20px;font-family:Georgia,'Times New Roman',serif;font-size:26px;line-height:1.25;">{Encode(Constants.Messages.ResetHeading)}</h1>
                      <p style="margin:0 0 12px;font-size:15px;line-height:1.6;">{Encode(Constants.Messages.ResetGreeting)}</p>
                      <p style="margin:0 0 24px;font-size:15px;line-height:1.6;">{Encode(Constants.Messages.ResetReason(email))}</p>
                      <table role="presentation" cellpadding="0" cellspacing="0"><tr><td style="border-radius:10px;background:#b64c1c;">
                        <a href="{href}" style="display:inline-block;padding:13px 26px;font-size:15px;font-weight:600;color:#ffffff;text-decoration:none;">{Encode(Constants.Messages.ResetButton)}</a>
                      </td></tr></table>
                      <p style="margin:24px 0 0;font-size:14px;line-height:1.6;color:#57534e;">{Encode(Constants.Messages.ResetExpiry)}</p>
                      <p style="margin:12px 0 0;font-size:14px;line-height:1.6;color:#57534e;">{Encode(Constants.Messages.ResetNotYou)}</p>
                      <p style="margin:24px 0 0;font-size:15px;line-height:1.6;">{Encode(Constants.Messages.ResetSignature)}</p>
                      <hr style="border:0;border-top:1px solid #e7e5e4;margin:28px 0 16px;">
                      <p style="margin:0;font-size:12px;line-height:1.6;color:#78716c;">{Encode(Constants.Messages.ResetCopyLink)}<br><a href="{href}" style="color:#b64c1c;word-break:break-all;">{href}</a></p>
                    </td></tr>
                    <tr><td style="padding:16px 4px 0;font-size:12px;color:#78716c;">{Encode(Constants.Messages.ResetFooter)}</td></tr>
                  </table>
                </td></tr>
              </table>
            </body>
            </html>
            """;
    }

    /// <summary>Makes text safe to put into the HTML (the address comes from whoever signed up).</summary>
    /// <param name="text">The text.</param>
    private static string Encode(string text)
    {
        return WebUtility.HtmlEncode(text);
    }
}
