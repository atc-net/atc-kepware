namespace Atc.Kepware.Configuration.CLI.Commands.Settings.Connectivity.Devices.Create;

public class DeviceCreateYokogawaMwEthernetCommandSettings : DeviceCreateCommandBaseSettings
{
    [CommandOption("--device-id <DEVICE-ID>")]
    [Description("Device ID (IP address of the device, e.g., 192.168.1.1)")]
    public string DeviceId { get; init; } = string.Empty;

    [CommandOption("--model")]
    [Description("Device model")]
    [DefaultValue(YokogawaMwEthernetModel.Mw100)]
    public YokogawaMwEthernetModel Model { get; init; } = YokogawaMwEthernetModel.Mw100;

    [CommandOption("--data-handling")]
    [Description("Data handling for out of range and error conditions")]
    [DefaultValue(YokogawaMwEthernetDataHandling.None)]
    public YokogawaMwEthernetDataHandling DataHandling { get; init; } = YokogawaMwEthernetDataHandling.None;

    [CommandOption("--start-math")]
    [Description("Start math computation on communication startup")]
    [DefaultValue(false)]
    public bool StartMath { get; init; }

    [CommandOption("--start-measuring")]
    [Description("Start measuring on communication startup")]
    [DefaultValue(false)]
    public bool StartMeasuring { get; init; }

    [CommandOption("--date-and-time")]
    [Description("Source of the date and time data")]
    [DefaultValue(YokogawaMwEthernetDateTimeSource.DeviceTime)]
    public YokogawaMwEthernetDateTimeSource DateAndTime { get; init; } = YokogawaMwEthernetDateTimeSource.DeviceTime;

    [CommandOption("--date-format")]
    [Description("Date format for the return string")]
    [DefaultValue(YokogawaMwEthernetDateFormat.MmDdYy)]
    public YokogawaMwEthernetDateFormat DateFormat { get; init; } = YokogawaMwEthernetDateFormat.MmDdYy;

    [CommandOption("--set-clock")]
    [Description("Set device clock on communication startup")]
    [DefaultValue(false)]
    public bool SetClock { get; init; }

    [CommandOption("--tag-database-source")]
    [Description("Tag database generation source")]
    [DefaultValue(YokogawaMwEthernetTagDatabaseSource.PhysicalChannelNumber)]
    public YokogawaMwEthernetTagDatabaseSource TagDatabaseSource { get; init; } = YokogawaMwEthernetTagDatabaseSource.PhysicalChannelNumber;

    [CommandOption("--device-username")]
    [Description("Username (max 16 characters)")]
    [DefaultValue("admin")]
    public string Username { get; init; } = "admin";

    [CommandOption("--device-password")]
    [Description("Password (max 8 characters)")]
    [DefaultValue("")]
    public string DevicePassword { get; init; } = string.Empty;

    public override ValidationResult Validate()
    {
        var validationResult = base.Validate();
        if (!validationResult.Successful)
        {
            return validationResult;
        }

        if (string.IsNullOrEmpty(DeviceId))
        {
            return ValidationResult.Error("--device-id is required.");
        }

        return ValidationResult.Success();
    }
}