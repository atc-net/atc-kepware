namespace Atc.Kepware.Configuration.Tests.Cli;

/// <summary>
/// When the start-up banner and update check are written: only to a terminal, and never for the version.
/// </summary>
public sealed class ProgramTests
{
    [Theory]
    [InlineData]
    [InlineData("connectivity")]
    [InlineData("connectivity", "channels", "all", "-s", "https://localhost:57412/config/v1/")]
    [InlineData("-h")]
    [InlineData("iot-gateway", "iot-agent", "rest-client", "all", "--help")]
    public void ShouldWriteStartupHeader_Terminal_IsTrue(params string[] args)
    {
        // Act
        var result = Program.ShouldWriteStartupHeader(args, isOutputRedirected: false);

        // Assert
        result.Should().BeTrue();
    }

    [Theory]
    [InlineData]
    [InlineData("connectivity")]
    [InlineData("connectivity", "channels", "all", "-s", "https://localhost:57412/config/v1/")]
    public void ShouldWriteStartupHeader_RedirectedOutput_IsFalse(
        params string[] args)
    {
        // Act
        var result = Program.ShouldWriteStartupHeader(args, isOutputRedirected: true);

        // Assert
        result.Should().BeFalse();
    }

    [Theory]
    [InlineData("-v")]
    [InlineData("--version")]
    [InlineData("--verbose", "--version")]
    public void ShouldWriteStartupHeader_Version_IsFalse(params string[] args)
    {
        // Act
        var result = Program.ShouldWriteStartupHeader(args, isOutputRedirected: false);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void CreateUpdateCheckOptions_UsesThePackageAndItsOptOutVariable()
    {
        // Act
        var options = Program.CreateUpdateCheckOptions();

        // Assert
        options.PackageId.Should().Be("atc-kepware-configuration");
        options.OptOutEnvironmentVariable.Should().Be("ATC_KEPWARE_CONFIGURATION_NO_UPDATE_CHECK");
        options.CurrentVersion.Should().NotBeNull();
    }
}