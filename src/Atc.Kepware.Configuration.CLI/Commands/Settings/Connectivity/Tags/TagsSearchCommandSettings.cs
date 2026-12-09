namespace Atc.Kepware.Configuration.CLI.Commands.Settings.Connectivity.Tags;

public class TagsSearchCommandSettings : KepwareBaseCommandSettings
{
    [CommandOption("-c|--channel-name")]
    [Description("Channel to search (all channels when not set or *)")]
    public string ChannelName { get; init; } = string.Empty;

    [CommandOption("-d|--device-name")]
    [Description("Device to search (all devices in the channel when not set or *; needs --channel-name)")]
    public string DeviceName { get; init; } = string.Empty;

    [CommandOption("-q|--query <QUERY>")]
    [Description("Query")]
    public string Query { get; init; } = string.Empty;

    public override ValidationResult Validate()
    {
        var validationResult = base.Validate();
        if (!validationResult.Successful)
        {
            return validationResult;
        }

        if (IsNameGiven(ChannelName))
        {
            var isValidChannelName = IsValidName("--channel-name", ChannelName);
            if (!isValidChannelName.Successful)
            {
                return isValidChannelName;
            }
        }

        if (IsNameGiven(DeviceName))
        {
            if (!IsNameGiven(ChannelName))
            {
                return ValidationResult.Error("--device-name needs --channel-name.");
            }

            var isValidDeviceName = IsValidName("--device-name", DeviceName);
            if (!isValidDeviceName.Successful)
            {
                return isValidDeviceName;
            }
        }

        if (string.IsNullOrEmpty(Query))
        {
            return ValidationResult.Error("--query is not set.");
        }

        return ValidationResult.Success();
    }

    /// <summary>
    /// Tells whether a channel or device name is given. Not set, or <c>*</c>, means every channel (or every device
    /// in the channel), and such a value is not checked as a name.
    /// </summary>
    /// <param name="value">The value of <c>--channel-name</c> or <c>--device-name</c>.</param>
    /// <returns><see langword="true"/> when the value names one channel or device; otherwise <see langword="false"/>.</returns>
    private static bool IsNameGiven(string value)
        => !string.IsNullOrEmpty(value) &&
           !"*".Equals(value, StringComparison.Ordinal);
}