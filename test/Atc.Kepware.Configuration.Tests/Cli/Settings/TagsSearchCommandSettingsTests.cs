namespace Atc.Kepware.Configuration.Tests.Cli.Settings;

/// <summary>
/// "tags search" searches every channel when --channel-name is not given.
/// </summary>
public sealed class TagsSearchCommandSettingsTests
{
    private const string ServerUrl = "https://localhost:57412/config/v1/";

    [Fact]
    public void Validate_OnlyQuery_ShouldBeValid()
    {
        // Act
        var result = new TagsSearchCommandSettings { ServerUrl = ServerUrl, Query = "*Temperature*" }
            .Validate();

        // Assert
        result.Successful.Should().BeTrue();
    }

    [Fact]
    public void Validate_ChannelNameStar_ShouldBeValid()
    {
        // Act
        var result = new TagsSearchCommandSettings { ServerUrl = ServerUrl, ChannelName = "*", Query = "MyTag" }
            .Validate();

        // Assert
        result.Successful.Should().BeTrue();
    }

    [Fact]
    public void Validate_ChannelName_ShouldBeValid()
    {
        // Act
        var result = new TagsSearchCommandSettings { ServerUrl = ServerUrl, ChannelName = "MyChannel", Query = "MyTag" }
            .Validate();

        // Assert
        result.Successful.Should().BeTrue();
    }

    [Fact]
    public void Validate_ChannelNameAndDeviceNameStar_ShouldBeValid()
    {
        // Act
        var result = new TagsSearchCommandSettings { ServerUrl = ServerUrl, ChannelName = "MyChannel", DeviceName = "*", Query = "MyTag" }
            .Validate();

        // Assert
        result.Successful.Should().BeTrue();
    }

    [Fact]
    public void Validate_ChannelNameAndDeviceName_ShouldBeValid()
    {
        // Act
        var result = new TagsSearchCommandSettings { ServerUrl = ServerUrl, ChannelName = "MyChannel", DeviceName = "MyDevice", Query = "MyTag" }
            .Validate();

        // Assert
        result.Successful.Should().BeTrue();
    }

    [Fact]
    public void Validate_InvalidChannelName_ShouldNameChannelName()
    {
        // Act
        var result = new TagsSearchCommandSettings { ServerUrl = ServerUrl, ChannelName = "My.Channel", Query = "MyTag" }
            .Validate();

        // Assert
        result.Message.Should().StartWith("--channel-name: ");
    }

    [Fact]
    public void Validate_InvalidDeviceName_ShouldNameDeviceName()
    {
        // Act
        var result = new TagsSearchCommandSettings { ServerUrl = ServerUrl, ChannelName = "MyChannel", DeviceName = "My.Device", Query = "MyTag" }
            .Validate();

        // Assert
        result.Message.Should().StartWith("--device-name: ");
    }

    [Fact]
    public void Validate_DeviceNameWithoutChannelName_ShouldBeAnError()
    {
        // Act
        var result = new TagsSearchCommandSettings { ServerUrl = ServerUrl, DeviceName = "MyDevice", Query = "MyTag" }
            .Validate();

        // Assert
        result.Message.Should().Be("--device-name needs --channel-name.");
    }

    [Fact]
    public void Validate_NoQuery_ShouldBeAnError()
    {
        // Act
        var result = new TagsSearchCommandSettings { ServerUrl = ServerUrl }
            .Validate();

        // Assert
        result.Message.Should().Be("--query is not set.");
    }
}