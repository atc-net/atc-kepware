namespace Atc.Kepware.Configuration.Tests.Cli;

/// <summary>
/// The IEC 61850 MMS Client device create command sends --device-id to Kepware, with 0.0.0.0 as the default.
/// </summary>
public sealed class DeviceCreateIec61850MmsClientCommandTests
{
    private const string ServerUrl = "https://localhost:57412/config/v1/";

    [Fact]
    public void Settings_NoDeviceId_UsesTheDefaultAndIsValid()
    {
        // Act
        var settings = new DeviceCreateIec61850MmsClientCommandSettings { ServerUrl = ServerUrl, ChannelName = "MyChannel", DeviceName = "MyDevice" };

        // Assert
        settings.DeviceId.Should().Be("0.0.0.0");
        settings.Validate().Successful.Should().BeTrue();
    }

    [Fact]
    public void BuildRequest_SendsTheDeviceId()
    {
        // Arrange
        var settings = new DeviceCreateIec61850MmsClientCommandSettings { ServerUrl = ServerUrl, ChannelName = "MyChannel", DeviceName = "MyDevice", DeviceId = "192.168.1.1" };

        // Act
        var request = (Iec61850MmsClientDeviceRequest)typeof(DeviceCreateIec61850MmsClientCommand)
            .GetMethod("BuildIec61850MmsClientDeviceRequest", BindingFlags.NonPublic | BindingFlags.Static)
            .Invoke(obj: null, [settings]);

        // Assert
        request.DeviceId.Should().Be("192.168.1.1");
    }

    [Fact]
    public void DeviceRequest_NoDeviceId_UsesTheDefault()
    {
        // Act
        var result = new Iec61850MmsClientDeviceRequest();

        // Assert
        result.DeviceId.Should().Be("0.0.0.0");
    }
}