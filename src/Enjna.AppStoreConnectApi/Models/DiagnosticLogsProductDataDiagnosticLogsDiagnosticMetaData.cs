using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The app, the device, and the event a diagnostic log comes from.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/diagnosticlogs/productdata-data.dictionary/diagnosticlogs-data.dictionary/diagnosticmetadata-data.dictionary"/>
public sealed class DiagnosticLogsProductDataDiagnosticLogsDiagnosticMetaData
{
    /// <summary>
    /// The bundle ID of the app.
    /// </summary>
    [JsonPropertyName("bundleId")]
    public string? BundleId { get; set; }

    /// <summary>
    /// The event that caused the log, such as <c>disk writes</c>.
    /// </summary>
    [JsonPropertyName("event")]
    public string? Event { get; set; }

    /// <summary>
    /// The version of the operating system, such as <c>iPhone OS 14.6 (18F72)</c>.
    /// </summary>
    [JsonPropertyName("osVersion")]
    public string? OsVersion { get; set; }

    /// <summary>
    /// The version of the app.
    /// </summary>
    [JsonPropertyName("appVersion")]
    public string? AppVersion { get; set; }

    /// <summary>
    /// How much the app wrote to disk, such as <c>1073.76 MB</c>. Only a
    /// <see cref="Enums.DiagnosticType.DiskWrites"/> log has it.
    /// </summary>
    [JsonPropertyName("writesCaused")]
    public string? WritesCaused { get; set; }

    /// <summary>
    /// The device type, such as <c>iPhone13_3</c>.
    /// </summary>
    [JsonPropertyName("deviceType")]
    public string? DeviceType { get; set; }

    /// <summary>
    /// The architecture of the device, such as <c>arm64</c>.
    /// </summary>
    [JsonPropertyName("platformArchitecture")]
    public string? PlatformArchitecture { get; set; }

    /// <summary>
    /// A summary of the log that the system wrote.
    /// </summary>
    [JsonPropertyName("eventDetail")]
    public string? EventDetail { get; set; }

    /// <summary>
    /// The build number of the app.
    /// </summary>
    [JsonPropertyName("buildVersion")]
    public string? BuildVersion { get; set; }
}
