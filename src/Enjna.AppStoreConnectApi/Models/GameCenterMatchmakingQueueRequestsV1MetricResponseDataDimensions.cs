using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The dimensions of a series of measurements of the match requests of a queue.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingqueuerequestsv1metricresponse/data-data.dictionary/dimensions-data.dictionary"/>
public sealed class GameCenterMatchmakingQueueRequestsV1MetricResponseDataDimensions
{
    /// <summary>
    /// How the match requests ended.
    /// </summary>
    [JsonPropertyName("result")]
    public GameCenterMatchmakingQueueRequestsV1MetricResponseDataDimensionsResult? Result { get; set; }

    /// <summary>
    /// The game the match requests come from.
    /// </summary>
    [JsonPropertyName("gameCenterDetail")]
    public GameCenterMatchmakingQueueRequestsV1MetricResponseDataDimensionsGameCenterDetail? GameCenterDetail { get; set; }
}
