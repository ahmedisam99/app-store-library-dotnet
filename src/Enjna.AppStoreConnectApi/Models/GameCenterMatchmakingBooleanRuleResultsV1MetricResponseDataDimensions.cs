using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The dimensions of a series of measurements of the results of a rule that returns a Boolean.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingbooleanruleresultsv1metricresponse/data-data.dictionary/dimensions-data.dictionary"/>
public sealed class GameCenterMatchmakingBooleanRuleResultsV1MetricResponseDataDimensions
{
    /// <summary>
    /// The result of the rule.
    /// </summary>
    [JsonPropertyName("result")]
    public GameCenterMatchmakingBooleanRuleResultsV1MetricResponseDataDimensionsResult? Result { get; set; }

    /// <summary>
    /// The queue the rule ran in.
    /// </summary>
    [JsonPropertyName("gameCenterMatchmakingQueue")]
    public GameCenterMatchmakingBooleanRuleResultsV1MetricResponseDataDimensionsGameCenterMatchmakingQueue? GameCenterMatchmakingQueue { get; set; }
}
