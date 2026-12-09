namespace Atc.Kepware.Configuration.Tests.Cli;

/// <summary>
/// An option the command does not have is an error, so a mistyped option is not silently ignored.
/// </summary>
public sealed class ProgramStrictParsingTests
{
    [Fact]
    public async Task UnknownOption_IsAnErrorAndTheCommandDoesNotRun()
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
            "MyChannel",
            "--bogus");

        // Assert
        var output = result.StandardOutput + result.StandardError;
        result.ExitCode.Should().NotBe(0);
        output.Should().Contain("Unknown option 'bogus'");
        output.Should().NotContain("Failed to retrieve");
    }
}