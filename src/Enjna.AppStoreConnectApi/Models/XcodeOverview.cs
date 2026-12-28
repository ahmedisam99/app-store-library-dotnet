using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The performance overview Xcode shows for an app: its metrics, what changed in them, and the code
/// behind the worst problems. This response isn't a JSON:API document, so it has no resources,
/// links, or paging.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/xcodeoverview"/>
public sealed class XcodeOverview
{
    /// <summary>
    /// The version of the app the overview describes, according to Apple. <see cref="AppMetadata"/>
    /// has the latest version of the app.
    /// </summary>
    [JsonPropertyName("version")]
    public string? Version { get; set; }

    /// <summary>
    /// The app the overview describes.
    /// </summary>
    [JsonPropertyName("appMetadata")]
    public XcodeOverviewAppMetadata? AppMetadata { get; set; }

    /// <summary>
    /// What Apple found when it compared the latest version of the app with previous ones.
    /// </summary>
    [JsonPropertyName("insights")]
    public XcodeOverviewInsights? Insights { get; set; }

    /// <summary>
    /// The metrics, one entry per category.
    /// </summary>
    [JsonPropertyName("categories")]
    public XcodeOverviewCategories[]? Categories { get; set; }

    /// <summary>
    /// The code behind the worst problems, grouped by kind.
    /// </summary>
    [JsonPropertyName("signatures")]
    public XcodeOverviewSignatures? Signatures { get; set; }

    /// <summary>
    /// A unique identifier that ties the overview to telemetry data.
    /// </summary>
    [JsonPropertyName("telemetryIdentifier")]
    public string? TelemetryIdentifier { get; set; }
}
