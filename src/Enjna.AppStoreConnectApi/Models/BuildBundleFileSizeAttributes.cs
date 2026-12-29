using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Build Bundle File Sizes resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/buildbundlefilesize/attributes-data.dictionary"/>
public sealed class BuildBundleFileSizeAttributes
{
    /// <summary>
    /// The device model the sizes are for.
    /// </summary>
    [JsonPropertyName("deviceModel")]
    public string? DeviceModel { get; set; }

    /// <summary>
    /// The version of the operating system the sizes are for.
    /// </summary>
    [JsonPropertyName("osVersion")]
    public string? OsVersion { get; set; }

    /// <summary>
    /// How much the device downloads, in bytes.
    /// </summary>
    [JsonPropertyName("downloadBytes")]
    public long? DownloadBytes { get; set; }

    /// <summary>
    /// How much space the bundle takes up once it is installed, in bytes.
    /// </summary>
    [JsonPropertyName("installBytes")]
    public long? InstallBytes { get; set; }
}
