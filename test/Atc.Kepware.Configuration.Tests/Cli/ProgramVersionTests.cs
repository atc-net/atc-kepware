namespace Atc.Kepware.Configuration.Tests.Cli;

/// <summary>
/// Runs the built <c>atc-kepware-configuration</c> with <c>-v</c> and <c>--version</c>, as a user or a script would.
/// </summary>
public sealed class ProgramVersionTests
{
    [Theory]
    [InlineData("-v")]
    [InlineData("--version")]
    public async Task Version_WritesOnlyTheVersionAndExitsWithZero(
        string option)
    {
        // Act
        var result = await CliRunner.Run(TestContext.Current.CancellationToken, option);

        // Assert
        result.ExitCode.Should().Be(0, result.StandardError);
        result.StandardOutput.Trim().Should().Be(Program.GetDisplayVersion());
    }
}