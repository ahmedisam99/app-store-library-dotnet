using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The dimensions of a series of measurements of the errors of a rule.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingruleerrorsv1metricresponse/data-data.dictionary/dimensions-data.dictionary"/>
public sealed class GameCenterMatchmakingRuleErrorsV1MetricResponseDataDimensions
{
    /// <summary>
    /// The queue the rule ran in.
    /// </summary>
    [JsonPropertyName("gameCenterMatchmakingQueue")]
    public GameCenterMatchmakingRuleErrorsV1MetricResponseDataDimensionsGameCenterMatchmakingQueue? GameCenterMatchmakingQueue { get; set; }
}
