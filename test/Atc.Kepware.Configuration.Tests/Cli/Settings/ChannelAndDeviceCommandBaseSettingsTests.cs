namespace Atc.Kepware.Configuration.Tests.Cli.Settings;

/// <summary>
/// The options of the device commands: the error names the option as it's typed.
/// </summary>
public sealed class ChannelAndDeviceCommandBaseSettingsTests
{
    private const string ServerUrl = "https://localhost:57412/config/v1/";

    [Fact]
    public void Validate_ValidChannelAndDeviceName_ShouldBeValid()
    {
        // Act
        var result = new ChannelAndDeviceCommandBaseSettings { ServerUrl = ServerUrl, ChannelName = "MyChannel", DeviceName = "MyDevice" }
            .Validate();

        // Assert
        result.Successful.Should().BeTrue();
    }

    [Fact]
    public void Validate_InvalidChannelName_ShouldNameChannelName()
    {
        // Act
        var result = new ChannelAndDeviceCommandBaseSettings { ServerUrl = ServerUrl, ChannelName = "My.Channel", DeviceName = "MyDevice" }
            .Validate();

        // Assert
        result.Message.Should().StartWith("--channel-name: ");
    }

    [Fact]
    public void Validate_InvalidDeviceName_ShouldNameDeviceName()
    {
        // Act
        var result = new ChannelAndDeviceCommandBaseSettings { ServerUrl = ServerUrl, ChannelName = "MyChannel", DeviceName = "My.Device" }
            .Validate();

        // Assert
        result.Message.Should().StartWith("--device-name: ");
    }
}