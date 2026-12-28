using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The metrics that changed between versions of an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/xcodemetrics/insights-data.dictionary"/>
public sealed class XcodeMetricsInsights
{
    /// <summary>
    /// The metrics that increased moderately between versions.
    /// </summary>
    [JsonPropertyName("trendingUp")]
    public MetricsInsight[]? TrendingUp { get; set; }

    /// <summary>
    /// The metrics that increased significantly between versions.
    /// </summary>
    [JsonPropertyName("regressions")]
    public MetricsInsight[]? Regressions { get; set; }
}
