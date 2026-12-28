using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A series of measurements of the results of a rule that returns a Boolean. You get one series, or
/// one for each value of what you group by.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingbooleanruleresultsv1metricresponse/data-data.dictionary"/>
public sealed class GameCenterMatchmakingBooleanRuleResultsV1MetricResponseData
{
    /// <summary>
    /// The measurements, one for each stretch of time.
    /// </summary>
    [JsonPropertyName("dataPoints")]
    public GameCenterMatchmakingBooleanRuleResultsV1MetricResponseDataDataPoints[]? DataPoints { get; set; }

    /// <summary>
    /// What the series is about. A dimension has a value only when you group by it, with
    /// <c>groupBy</c> set to <c>result</c> or <c>gameCenterMatchmakingQueue</c>.
    /// </summary>
    [JsonPropertyName("dimensions")]
    public GameCenterMatchmakingBooleanRuleResultsV1MetricResponseDataDimensions? Dimensions { get; set; }

    /// <summary>
    /// How much time each measurement covers.
    /// </summary>
    [JsonPropertyName("granularity")]
    public GameCenterMatchmakingMetricGranularity? Granularity { get; set; }
}
