namespace Atc.Kepware.Configuration.Tests.Cli;

/// <summary>
/// Invalid arguments exit with 1 (Failure), like any other error, not with a negative code.
/// </summary>
public sealed class ProgramExitCodeTests
{
    [Fact]
    public async Task ValidationError_ExitsWithFailure()
    {
        // Act
        var result = await CliRunner.Run(
            TestContext.Current.CancellationToken,
            "connectivity",
            "channels",
            "get",
            "modbustcpipethernet",
            "-s",
            "https://localhost:1/config/v1/",
            "--name",
            "My.Channel");

        // Assert
        var output = result.StandardOutput + result.StandardError;
        result.ExitCode.Should().Be(1);
        output.Should().Contain("--name: ");
        output.Should().NotContain("Failed to retrieve");
    }

    [Fact]
    public async Task UnknownCommand_ExitsWithFailure()
    {
        // Act
        var result = await CliRunner.Run(
            TestContext.Current.CancellationToken,
            "connectivity",
            "channels",
            "bogus");

        // Assert
        result.ExitCode.Should().Be(1);
    }
}