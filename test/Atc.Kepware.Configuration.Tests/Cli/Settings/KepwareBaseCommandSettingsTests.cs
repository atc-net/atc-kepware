namespace Atc.Kepware.Configuration.Tests.Cli.Settings;

/// <summary>
/// The options every command has: the error names the option as it's typed.
/// </summary>
public sealed class KepwareBaseCommandSettingsTests
{
    private const string ServerUrl = "https://localhost:57412/config/v1/";

    [Fact]
    public void Validate_ServerUrlWithoutCredentials_ShouldBeValid()
    {
        // Act
        var result = new KepwareBaseCommandSettings { ServerUrl = ServerUrl }
            .Validate();

        // Assert
        result.Successful.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithoutServerUrl_ShouldSayServerUrlIsNotSet()
    {
        // Act
        var result = new KepwareBaseCommandSettings()
            .Validate();

        // Assert
        result.Message.Should().Be("--server-url is not set.");
    }

    [Fact]
    public void Validate_RelativeServerUrl_ShouldSayServerUrlIsInvalid()
    {
        // Act
        var result = new KepwareBaseCommandSettings { ServerUrl = "config/v1" }
            .Validate();

        // Assert
        result.Message.Should().Be("--server-url is invalid.");
    }

    [Fact]
    public void Validate_UserNameAndPassword_ShouldBeValid()
    {
        // Act
        var result = new KepwareBaseCommandSettings { ServerUrl = ServerUrl, UserName = Given("admin"), Password = Given("secret") }
            .Validate();

        // Assert
        result.Successful.Should().BeTrue();
    }

    [Fact]
    public void Validate_UserNameWithoutPassword_ShouldSayTheyMustBeGivenTogether()
    {
        // Act
        var result = new KepwareBaseCommandSettings { ServerUrl = ServerUrl, UserName = Given("admin"), Password = NotGiven() }
            .Validate();

        // Assert
        result.Message.Should().Be("--username and --password must be given together.");
    }

    [Fact]
    public void Validate_PasswordWithoutUserName_ShouldSayTheyMustBeGivenTogether()
    {
        // Act
        var result = new KepwareBaseCommandSettings { ServerUrl = ServerUrl, UserName = NotGiven(), Password = Given("secret") }
            .Validate();

        // Assert
        result.Message.Should().Be("--username and --password must be given together.");
    }

    [Fact]
    public void IsValidName_ValidName_ShouldBeValid()
    {
        // Act
        var result = KepwareBaseCommandSettings.IsValidName("--channel-name", "MyChannel");

        // Assert
        result.Successful.Should().BeTrue();
    }

    [Theory]
    [InlineData("--name", "My.Channel")]
    [InlineData("--channel-name", "_MyChannel")]
    [InlineData("--device-name", "")]
    public void IsValidName_InvalidName_ShouldNameTheOption(
        string option,
        string value)
    {
        // Act
        var result = KepwareBaseCommandSettings.IsValidName(option, value);

        // Assert
        result.Message.Should().StartWith(option + ": ");
    }

    /// <summary>
    /// An option given with a value, e.g. <c>-u admin</c>.
    /// </summary>
    private static FlagValue<string> Given(string value)
        => new() { IsSet = true, Value = value };

    /// <summary>
    /// An option that isn't given; the CLI still fills it in, as not set.
    /// </summary>
    private static FlagValue<string> NotGiven()
        => new();
}