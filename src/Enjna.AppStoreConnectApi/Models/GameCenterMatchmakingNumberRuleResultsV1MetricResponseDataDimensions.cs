using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The dimensions of a series of measurements of the results of a rule that returns a number.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingnumberruleresultsv1metricresponse/data-data.dictionary/dimensions-data.dictionary"/>
public sealed class GameCenterMatchmakingNumberRuleResultsV1MetricResponseDataDimensions
{
    /// <summary>
    /// The queue the rule ran in.
    /// </summary>
    [JsonPropertyName("gameCenterMatchmakingQueue")]
    public GameCenterMatchmakingNumberRuleResultsV1MetricResponseDataDimensionsGameCenterMatchmakingQueue? GameCenterMatchmakingQueue { get; set; }
}
