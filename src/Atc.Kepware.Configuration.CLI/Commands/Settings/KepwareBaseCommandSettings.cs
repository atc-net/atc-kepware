namespace Atc.Kepware.Configuration.CLI.Commands.Settings;

public class KepwareBaseCommandSettings : BaseCommandSettings
{
    [CommandOption("-s|--server-url <SERVER-URL>")]
    [Description("Server Url for Kepserver configuration endpoint")]
    public string ServerUrl { get; init; } = string.Empty;

    [CommandOption("-u|--username [USERNAME]")]
    [Description("UserName for Kepware server configuration endpoint")]
    public FlagValue<string>? UserName { get; init; }

    [CommandOption("-p|--password [PASSWORD]")]
    [Description("Password for Kepware server configuration endpoint")]
    public FlagValue<string>? Password { get; init; }

    public override ValidationResult Validate()
    {
        var validationResult = base.Validate();
        if (!validationResult.Successful)
        {
            return validationResult;
        }

        if (string.IsNullOrEmpty(ServerUrl))
        {
            return ValidationResult.Error("--server-url is not set.");
        }

        if (Uri.TryCreate(ServerUrl, UriKind.Relative, out _))
        {
            return ValidationResult.Error("--server-url is invalid.");
        }

        if ((UserName is not null && UserName.IsSet && Password is not null && !Password.IsSet) ||
            (UserName is not null && !UserName.IsSet && Password is not null && Password.IsSet))
        {
            return ValidationResult.Error("--username and --password must be given together.");
        }

        return ValidationResult.Success();
    }

    /// <summary>
    /// Validates a Kepware name, e.g. a channel or device name.
    /// </summary>
    /// <param name="option">The option, as it's typed, e.g. <c>--channel-name</c>.</param>
    /// <param name="value">The option's value.</param>
    /// <returns>Success, or an error that names the option.</returns>
    public static ValidationResult IsValidName(
        string option,
        string value)
        => System.ComponentModel.DataAnnotations.KeyStringAttribute.TryIsValid(
            value,
            KepwareConfigurationClient.NameKeyStringAttribute,
            out var errorMessage)
                ? ValidationResult.Success()
                : ValidationResult.Error($"{option}: {errorMessage}");
}