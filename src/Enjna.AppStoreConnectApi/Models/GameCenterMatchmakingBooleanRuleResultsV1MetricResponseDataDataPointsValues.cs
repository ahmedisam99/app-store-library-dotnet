using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The values of one measurement of the results of a rule that returns a Boolean.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingbooleanruleresultsv1metricresponse/data-data.dictionary/datapoints-data.dictionary/values-data.dictionary"/>
public sealed class GameCenterMatchmakingBooleanRuleResultsV1MetricResponseDataDataPointsValues
{
    /// <summary>
    /// The number of results.
    /// </summary>
    [JsonPropertyName("count")]
    public int? Count { get; set; }
}
