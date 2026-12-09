namespace Atc.Kepware.Configuration.Tests.Cli.Settings;

/// <summary>
/// The device create commands for these drivers need --device-id: the address Kepware connects to.
/// </summary>
public sealed class DeviceCreateDeviceIdCommandSettingsTests
{
    private const string ServerUrl = "https://localhost:57412/config/v1/";

    public static TheoryData<string> Drivers
        => new(
            "geethernet",
            "omronnjethernet",
            "simaticti505ethernet",
            "snmp",
            "yokogawacxethernet",
            "yokogawadarwinethernet",
            "yokogawadxethernet",
            "yokogawadxpethernet",
            "yokogawagxethernet",
            "yokogawamwethernet",
            "yokogawamxethernet");

    [Theory]
    [MemberData(nameof(Drivers))]
    public void Validate_DeviceId_ShouldBeValid(string driver)
    {
        // Act
        var result = Create(driver, "192.168.1.1")
            .Validate();

        // Assert
        result.Successful.Should().BeTrue();
    }

    [Theory]
    [MemberData(nameof(Drivers))]
    public void Validate_NoDeviceId_ShouldBeAnError(string driver)
    {
        // Act
        var result = Create(driver, string.Empty)
            .Validate();

        // Assert
        result.Message.Should().Be("--device-id is required.");
    }

    private static DeviceCreateCommandBaseSettings Create(
        string driver,
        string deviceId)
        => driver switch
        {
            "geethernet" => new DeviceCreateGeEthernetCommandSettings { ServerUrl = ServerUrl, ChannelName = "MyChannel", DeviceName = "MyDevice", DeviceId = deviceId },
            "omronnjethernet" => new DeviceCreateOmronNjEthernetCommandSettings { ServerUrl = ServerUrl, ChannelName = "MyChannel", DeviceName = "MyDevice", DeviceId = deviceId },
            "simaticti505ethernet" => new DeviceCreateSimaticTi505EthernetCommandSettings { ServerUrl = ServerUrl, ChannelName = "MyChannel", DeviceName = "MyDevice", DeviceId = deviceId },
            "snmp" => new DeviceCreateSnmpCommandSettings { ServerUrl = ServerUrl, ChannelName = "MyChannel", DeviceName = "MyDevice", DeviceId = deviceId, Port = 161, ItemsPerRequest = 25 },
            "yokogawacxethernet" => new DeviceCreateYokogawaCxEthernetCommandSettings { ServerUrl = ServerUrl, ChannelName = "MyChannel", DeviceName = "MyDevice", DeviceId = deviceId },
            "yokogawadarwinethernet" => new DeviceCreateYokogawaDarwinEthernetCommandSettings { ServerUrl = ServerUrl, ChannelName = "MyChannel", DeviceName = "MyDevice", DeviceId = deviceId },
            "yokogawadxethernet" => new DeviceCreateYokogawaDxEthernetCommandSettings { ServerUrl = ServerUrl, ChannelName = "MyChannel", DeviceName = "MyDevice", DeviceId = deviceId },
            "yokogawadxpethernet" => new DeviceCreateYokogawaDxpEthernetCommandSettings { ServerUrl = ServerUrl, ChannelName = "MyChannel", DeviceName = "MyDevice", DeviceId = deviceId },
            "yokogawagxethernet" => new DeviceCreateYokogawaGxEthernetCommandSettings { ServerUrl = ServerUrl, ChannelName = "MyChannel", DeviceName = "MyDevice", DeviceId = deviceId },
            "yokogawamwethernet" => new DeviceCreateYokogawaMwEthernetCommandSettings { ServerUrl = ServerUrl, ChannelName = "MyChannel", DeviceName = "MyDevice", DeviceId = deviceId },
            "yokogawamxethernet" => new DeviceCreateYokogawaMxEthernetCommandSettings { ServerUrl = ServerUrl, ChannelName = "MyChannel", DeviceName = "MyDevice", DeviceId = deviceId },
            _ => throw new ArgumentOutOfRangeException(nameof(driver), driver, message: null),
        };
}