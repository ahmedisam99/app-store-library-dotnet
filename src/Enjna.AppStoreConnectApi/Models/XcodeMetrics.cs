using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The power and performance metrics of an app or a build, as Xcode shows them. This response isn't
/// a JSON:API document, so it has no resources, links, or paging.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/xcodemetrics"/>
public sealed class XcodeMetrics
{
    /// <summary>
    /// The version of the response. Apple describes it as the current App Store Connect API
    /// version, though its own examples show <c>1.0.0</c>.
    /// </summary>
    [JsonPropertyName("version")]
    public string? Version { get; set; }

    /// <summary>
    /// What Apple found when it compared the latest version of the app with previous ones.
    /// </summary>
    [JsonPropertyName("insights")]
    public XcodeMetricsInsights? Insights { get; set; }

    /// <summary>
    /// The metrics, one entry per platform. Apple reports none until the app has seen enough use,
    /// and each metric needs a different amount.
    /// </summary>
    [JsonPropertyName("productData")]
    public XcodeMetricsProductData[]? ProductData { get; set; }
}
