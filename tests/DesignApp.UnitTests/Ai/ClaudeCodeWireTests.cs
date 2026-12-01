using System.Text.Json;
using DesignApp.Infrastructure.Ai.ClaudeCode;

namespace DesignApp.UnitTests.Ai;

/// <summary>Reading Claude Code's printed result, the development route to Claude on the subscription.</summary>
public class ClaudeCodeWireTests
{
    private const string Answer = """
        {"isRoom": true}
        """;

    private static string Printed(string answer, bool isError = false)
    {
        // Claude Code prints one JSON line per message; the result comes last.
        var result = JsonSerializer.Serialize(new Dictionary<string, object>
        {
            ["type"] = "result",
            ["is_error"] = isError,
            ["result"] = "done",
            ["structured_output"] = JsonDocument.Parse(answer).RootElement,
            ["total_cost_usd"] = 0.021,
            ["modelUsage"] = new Dictionary<string, object>
            {
                ["claude-haiku-4-5"] = new { inputTokens = 50, outputTokens = 10 },
                ["claude-sonnet-5-5"] = new { inputTokens = 5500, outputTokens = 1300, cacheReadInputTokens = 0, cacheCreationInputTokens = 0 },
            },
        });

        return "{\"type\":\"system\",\"subtype\":\"init\"}\n{\"type\":\"assistant\"}\n" + result + "\n";
    }

    [Fact]
    public void The_model_that_did_the_work_and_its_tokens_are_read()
    {
        var result = ClaudeCodeWire.Read(Printed(Answer));

        Assert.Equal("claude-sonnet-5-5", result.Model);
        Assert.Equal(5500, result.InputTokens);
        Assert.Equal(1300, result.OutputTokens);
        Assert.Equal(0.021, result.CostUsd);
    }

    [Fact]
    public void A_failed_run_or_one_without_a_structured_answer_throws()
    {
        Assert.Throws<InvalidOperationException>(() => ClaudeCodeWire.Read(Printed(Answer, isError: true)));
        Assert.Throws<InvalidOperationException>(() => ClaudeCodeWire.Read("""{"type":"result","is_error":false,"result":"Not logged in"}"""));
    }
}
