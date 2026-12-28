using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The app a performance overview describes.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/xcodeoverview/appmetadata-data.dictionary"/>
public sealed class XcodeOverviewAppMetadata
{
    /// <summary>
    /// The bundle ID of the app.
    /// </summary>
    [JsonPropertyName("bundleId")]
    public string? BundleId { get; set; }

    /// <summary>
    /// The App Store identifier of the app.
    /// </summary>
    [JsonPropertyName("appId")]
    public string? AppId { get; set; }

    /// <summary>
    /// The latest version of the app.
    /// </summary>
    [JsonPropertyName("latestVersion")]
    public string? LatestVersion { get; set; }

    /// <summary>
    /// The platform the performance data applies to.
    /// </summary>
    [JsonPropertyName("platform")]
    public string? Platform { get; set; }
}
