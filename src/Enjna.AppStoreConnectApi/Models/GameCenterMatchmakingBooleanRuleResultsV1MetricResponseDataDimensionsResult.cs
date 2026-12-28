using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// One dimension of a series of measurements of the results of a rule that returns a Boolean: the
/// result of the rule.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingbooleanruleresultsv1metricresponse/data-data.dictionary/dimensions-data.dictionary/result-data.dictionary"/>
public sealed class GameCenterMatchmakingBooleanRuleResultsV1MetricResponseDataDimensionsResult
{
    /// <summary>
    /// The links to more of the metric.
    /// </summary>
    [JsonPropertyName("links")]
    public GameCenterMatchmakingBooleanRuleResultsV1MetricResponseDataDimensionsResultLinks? Links { get; set; }

    /// <summary>
    /// The result the series counts, <c>true</c> or <c>false</c>.
    /// </summary>
    [JsonConverter(typeof(StringOrBooleanConverter))]
    [JsonPropertyName("data")]
    public string? Data { get; set; }
}
