using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The metrics that changed between versions of an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/xcodeoverview/insights-data.dictionary"/>
public sealed class XcodeOverviewInsights
{
    /// <summary>
    /// The metrics that got worse since a previous version.
    /// </summary>
    [JsonPropertyName("regressions")]
    public MetricsInsight[]? Regressions { get; set; }

    /// <summary>
    /// The metrics that are trending up. Apple describes these as improving here, and as moderately
    /// increased in <see cref="XcodeMetricsInsights.TrendingUp"/>, so read the direction from
    /// <see cref="MetricsInsight.Populations"/>.
    /// </summary>
    [JsonPropertyName("trendingUp")]
    public MetricsInsight[]? TrendingUp { get; set; }
}
