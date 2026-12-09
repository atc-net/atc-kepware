namespace Atc.Kepware.Configuration.Tests.Cli.Settings;

/// <summary>
/// A sample of the commands' own validation: the error names the option as it's typed.
/// </summary>
public sealed class CommandSettingsOptionNameTests
{
    private const string ServerUrl = "https://localhost:57412/config/v1/";

    [Fact]
    public void ChannelCreate_InvalidName_ShouldNameName()
    {
        // Act
        var result = new ChannelCreateModbusTcpIpEthernetCommandSettings { ServerUrl = ServerUrl, Name = "My.Channel" }
            .Validate();

        // Assert
        result.Message.Should().StartWith("--name: ");
    }

    [Fact]
    public void ChannelCreateModbus_PortOutOfRange_ShouldNamePort()
    {
        // Act
        var result = new ChannelCreateModbusTcpIpEthernetCommandSettings { ServerUrl = ServerUrl, Name = "MyChannel", Port = 70000 }
            .Validate();

        // Assert
        result.Message.Should().Be("--port must be between 0 and 65535.");
    }

    [Fact]
    public void DevicesGet_InvalidChannelName_ShouldNameChannelName()
    {
        // Act
        var result = new DevicesGetCommandSettings { ServerUrl = ServerUrl, ChannelName = "My.Channel" }
            .Validate();

        // Assert
        result.Message.Should().StartWith("--channel-name: ");
    }

    [Fact]
    public void DeviceCreateMtConnect_PortNumberOutOfRange_ShouldNamePortNumber()
    {
        // Act
        var result = new DeviceCreateMtConnectClientCommandSettings { ServerUrl = ServerUrl, ChannelName = "MyChannel", DeviceName = "MyDevice", PortNumber = Given(70000) }
            .Validate();

        // Assert
        result.Message.Should().Be("--port-number must be between 0 and 65535.");
    }

    [Fact]
    public void DeviceCreateMtConnect_ItemsPerRequestOutOfRange_ShouldNameItemsPerRequest()
    {
        // Act
        var result = new DeviceCreateMtConnectClientCommandSettings { ServerUrl = ServerUrl, ChannelName = "MyChannel", DeviceName = "MyDevice", ItemsPerRequest = Given(0) }
            .Validate();

        // Assert
        result.Message.Should().Be("--items-per-request must be between 1 and 100.");
    }

    [Fact]
    public void ChannelCreateOpcUa_UserNameWithoutPasswordAndSecurityPolicy_ShouldNameTheOpcUaOptions()
    {
        // Act
        var result = new ChannelCreateOpcUaClientCommandSettings
            {
                ServerUrl = ServerUrl,
                Name = "MyChannel",
                EndpointUrl = "opc.tcp://plc:4840",
                ServerSecurityPolicy = Given(OpcUaServerSecurityPolicyType.Basic256Sha256),
                OpcUaUserName = Given("admin"),
                OpcUaPassword = new FlagValue<string>(),
            }
            .Validate();

        // Assert
        result.Message.Should().Be("--opc-ua-username and --opc-ua-password must be given together when --server-security-policy is not None.");
    }

    [Fact]
    public void IotAgentCreateMqtt_UserNameWithoutPassword_ShouldNameTheMqttOptions()
    {
        // Act
        var result = new IotAgentCreateMqttClientCommandSettings
            {
                ServerUrl = ServerUrl,
                Name = "MyAgent",
                Url = "tcp://broker:1883",
                Topic = "iotgateway",
                ClientId = "kepware",
                Rate = 10000,
                PublishFormat = IotAgentPublishFormatType.Wide,
                MqttUserName = Given("admin"),
                MqttPassword = new FlagValue<string>(),
            }
            .Validate();

        // Assert
        result.Message.Should().Be("--mqtt-username and --mqtt-password must be given together.");
    }

    [Fact]
    public void IotItem_InvalidIotAgentName_ShouldNameIotAgentName()
    {
        // Act
        var result = new IotItemCommandBaseSettings { ServerUrl = ServerUrl, IotAgentName = "My.Agent" }
            .Validate();

        // Assert
        result.Message.Should().StartWith("--iot-agent-name: ");
    }

    [Fact]
    public void IotItemUpdate_InvalidIotAgentName_ShouldNameIotAgentName()
    {
        // Act
        var result = new IotItemUpdateCommandBaseSettings { ServerUrl = ServerUrl, IotAgentName = "My.Agent" }
            .Validate();

        // Assert
        result.Message.Should().StartWith("--iot-agent-name: ");
    }

    /// <summary>
    /// An option given with a value.
    /// </summary>
    private static FlagValue<T> Given<T>(T value)
        => new() { IsSet = true, Value = value };
}