using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The values of one measurement of the errors of a rule.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingruleerrorsv1metricresponse/data-data.dictionary/datapoints-data.dictionary/values-data.dictionary"/>
public sealed class GameCenterMatchmakingRuleErrorsV1MetricResponseDataDataPointsValues
{
    /// <summary>
    /// The number of errors.
    /// </summary>
    [JsonPropertyName("count")]
    public int? Count { get; set; }
}
