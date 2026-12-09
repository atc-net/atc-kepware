namespace Atc.Kepware.Configuration.Contracts.Connectivity.Drivers.OmronNjEthernet;

/// <summary>
/// Omron NJ Ethernet device request.
/// </summary>
public class OmronNjEthernetDeviceRequest : DeviceRequestBase, IOmronNjEthernetDeviceRequest
{
    /// <summary>
    /// Initializes a new instance of the <see cref="OmronNjEthernetDeviceRequest"/> class.
    /// </summary>
    public OmronNjEthernetDeviceRequest()
        : base(DriverType.OmronNjEthernet)
    {
    }

    /// <inheritdoc />
    public OmronNjEthernetModel Model { get; set; } = OmronNjEthernetModel.OmronNj;

    /// <inheritdoc />
    [Required]
    public string DeviceId { get; set; } = string.Empty;

    /// <inheritdoc />
    public int Port { get; set; } = 44818;

    /// <inheritdoc />
    public int ConnectionSize { get; set; } = 1996;

    /// <inheritdoc />
    public OmronNjEthernetInactivityWatchdog InactivityWatchdog { get; set; } = OmronNjEthernetInactivityWatchdog.Seconds32;

    /// <inheritdoc />
    public OmronNjEthernetArrayBlockSize ArrayBlockSize { get; set; } = OmronNjEthernetArrayBlockSize.Elements120;

    /// <inheritdoc />
    public bool PerformanceStatistics { get; set; }

    /// <inheritdoc />
    public OmronNjEthernetTagHierarchy TagHierarchy { get; set; } = OmronNjEthernetTagHierarchy.Expanded;
}