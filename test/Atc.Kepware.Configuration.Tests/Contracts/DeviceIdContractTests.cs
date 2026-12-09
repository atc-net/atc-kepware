namespace Atc.Kepware.Configuration.Tests.Contracts;

/// <summary>
/// The device ID of these drivers is sent to and read from Kepware as servermain.DEVICE_ID_STRING.
/// The client maps the public contracts to its internal Kepware contracts with Mapster, as done here.
/// </summary>
public sealed class DeviceIdContractTests
{
    private const string DeviceId = "192.168.1.1";
    private const string DeviceIdJson = "\"servermain.DEVICE_ID_STRING\":\"192.168.1.1\"";

    public static TheoryData<string> Drivers
        => new(
            "GeEthernet",
            "Iec61850MmsClient",
            "OmronNjEthernet",
            "SimaticTi505Ethernet",
            "Snmp",
            "YokogawaCxEthernet",
            "YokogawaDarwinEthernet",
            "YokogawaDxEthernet",
            "YokogawaDxpEthernet",
            "YokogawaGxEthernet",
            "YokogawaMwEthernet",
            "YokogawaMxEthernet");

    [Theory]
    [MemberData(nameof(Drivers))]
    public void DeviceRequest_DeviceId_IsSentAsDeviceIdString(string driver)
    {
        // Arrange
        var publicType = GetPublicType($"{driver}DeviceRequest", driver);
        var kepwareType = GetKepwareType($"{driver}DeviceRequest", driver);
        var request = Activator.CreateInstance(publicType);
        publicType.GetProperty(nameof(DeviceId)).SetValue(request, DeviceId);

        // Act
        var kepwareRequest = request.Adapt(publicType, kepwareType);
        var json = JsonSerializer.Serialize(kepwareRequest, kepwareType);

        // Assert
        json.Should().Contain(DeviceIdJson);
    }

    [Theory]
    [MemberData(nameof(Drivers))]
    public void Device_DeviceIdString_IsReadAsDeviceId(string driver)
    {
        // Arrange
        var publicType = GetPublicType($"{driver}Device", driver);
        var kepwareType = GetKepwareType($"{driver}Device", driver);

        // Act
        var kepwareDevice = JsonSerializer.Deserialize("{" + DeviceIdJson + "}", kepwareType);
        var device = kepwareDevice.Adapt(kepwareType, publicType);

        // Assert
        publicType.GetProperty(nameof(DeviceId)).GetValue(device).Should().Be(DeviceId);
    }

    private static Type GetPublicType(
        string typeName,
        string driver)
        => typeof(DeviceRequestBase).Assembly.GetType(
            $"Atc.Kepware.Configuration.Contracts.Connectivity.Drivers.{driver}.{typeName}",
            throwOnError: true);

    private static Type GetKepwareType(
        string typeName,
        string driver)
        => typeof(KepwareConfigurationClient).Assembly.GetType(
            $"Atc.Kepware.Configuration.KepwareContracts.Connectivity.{driver}.{typeName}",
            throwOnError: true);
}