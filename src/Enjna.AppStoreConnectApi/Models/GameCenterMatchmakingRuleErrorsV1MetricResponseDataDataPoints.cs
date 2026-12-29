using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// One measurement of the errors of a rule.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingruleerrorsv1metricresponse/data-data.dictionary/datapoints-data.dictionary"/>
public sealed class GameCenterMatchmakingRuleErrorsV1MetricResponseDataDataPoints
{
    /// <summary>
    /// When the measurement starts.
    /// </summary>
    [JsonPropertyName("start")]
    public DateTimeOffset? Start { get; set; }

    /// <summary>
    /// When the measurement ends.
    /// </summary>
    [JsonPropertyName("end")]
    public DateTimeOffset? End { get; set; }

    /// <summary>
    /// The measured values.
    /// </summary>
    [JsonPropertyName("values")]
    public GameCenterMatchmakingRuleErrorsV1MetricResponseDataDataPointsValues? Values { get; set; }
}
