using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The values of one measurement of the results of a rule that returns a number.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingnumberruleresultsv1metricresponse/data-data.dictionary/datapoints-data.dictionary/values-data.dictionary"/>
public sealed class GameCenterMatchmakingNumberRuleResultsV1MetricResponseDataDataPointsValues
{
    /// <summary>
    /// The number of results.
    /// </summary>
    [JsonPropertyName("count")]
    public int? Count { get; set; }

    /// <summary>
    /// The average result.
    /// </summary>
    [JsonPropertyName("averageResult")]
    public double? AverageResult { get; set; }

    /// <summary>
    /// The median result.
    /// </summary>
    [JsonPropertyName("p50Result")]
    public double? P50Result { get; set; }

    /// <summary>
    /// The 95th percentile of the results.
    /// </summary>
    [JsonPropertyName("p95Result")]
    public double? P95Result { get; set; }
}
