namespace Atc.Kepware.Configuration.Tests.Cli;

/// <summary>
/// "get all" is under "get", as the help and the README show; the old form without "get" still works, hidden.
/// </summary>
public sealed class ProgramGetAllTests
{
    [Theory]
    [InlineData("channels")]
    [InlineData("devices")]
    public async Task GetAll_IsListedUnderGet(string branch)
    {
        // Act
        var result = await CliRunner.Run(
            TestContext.Current.CancellationToken,
            "connectivity",
            branch,
            "get",
            "--help");

        // Assert
        result.ExitCode.Should().Be(0);
        GetCommandNames(result.StandardOutput).Should().Contain("all");
    }

    [Theory]
    [InlineData("channels")]
    [InlineData("devices")]
    public async Task GetAll_Parses(string branch)
    {
        // Act
        var result = await CliRunner.Run(
            TestContext.Current.CancellationToken,
            "connectivity",
            branch,
            "get",
            "all",
            "--help");

        // Assert
        result.ExitCode.Should().Be(0);
        result.StandardOutput.Should().Contain("--server-url");
    }

    [Theory]
    [InlineData("channels")]
    [InlineData("devices")]
    public async Task AllWithoutGet_StillParsesButIsNotListed(string branch)
    {
        // Act
        var withoutGet = await CliRunner.Run(
            TestContext.Current.CancellationToken,
            "connectivity",
            branch,
            "all",
            "--help");

        var branchHelp = await CliRunner.Run(
            TestContext.Current.CancellationToken,
            "connectivity",
            branch,
            "--help");

        // Assert
        withoutGet.ExitCode.Should().Be(0);
        withoutGet.StandardOutput.Should().Contain("--server-url");
        branchHelp.ExitCode.Should().Be(0);
        GetCommandNames(branchHelp.StandardOutput).Should().NotContain("all");
    }

    private static string[] GetCommandNames(string help)
    {
        const string commandsHeader = "COMMANDS:";
        var index = help.IndexOf(commandsHeader, StringComparison.Ordinal);
        index.Should().BeGreaterThanOrEqualTo(0);

        return help[(index + commandsHeader.Length)..]
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(line => line.Split(' ')[0])
            .ToArray();
    }
}