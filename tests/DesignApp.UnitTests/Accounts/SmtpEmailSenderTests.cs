using DesignApp.Infrastructure.Email;

namespace DesignApp.UnitTests.Accounts;

/// <summary>Which mail server an email goes to.</summary>
public class SmtpEmailSenderTests
{
    private static readonly EmailOptions Provider = new()
    {
        Host = "smtp.provider.test", Port = 587, UserName = "me", Password = "key", TestHost = "localhost", TestPort = 1025,
    };

    [Fact]
    public void A_real_address_goes_to_the_configured_server()
    {
        var server = SmtpEmailSender.ServerFor(Provider, "ann@gmail.com");

        Assert.Equal(new EmailServer("smtp.provider.test", 587, "me", "key"), server);
    }

    [Theory]
    [InlineData("ff-1@example.com")]
    [InlineData("a@EXAMPLE.ORG")]
    [InlineData("a@mail.test")]
    public void A_made_up_address_stays_in_the_test_inbox(string to)
    {
        var server = SmtpEmailSender.ServerFor(Provider, to);

        Assert.Equal(new EmailServer("localhost", 1025, "", ""), server);
    }

    [Fact]
    public void Without_a_server_everything_goes_to_the_test_inbox_and_without_either_nothing_can_be_sent()
    {
        var server = SmtpEmailSender.ServerFor(new EmailOptions { TestHost = "localhost", TestPort = 1025 }, "ann@gmail.com");

        Assert.Equal("localhost", server.Host);
        Assert.Throws<InvalidOperationException>(() => SmtpEmailSender.ServerFor(new EmailOptions(), "ann@gmail.com"));
    }
}
