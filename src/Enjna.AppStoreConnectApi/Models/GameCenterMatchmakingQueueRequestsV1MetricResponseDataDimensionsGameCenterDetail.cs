using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// One dimension of a series of measurements of the match requests of a queue: the game the match
/// requests come from.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingqueuerequestsv1metricresponse/data-data.dictionary/dimensions-data.dictionary/gamecenterdetail-data.dictionary"/>
public sealed class GameCenterMatchmakingQueueRequestsV1MetricResponseDataDimensionsGameCenterDetail
{
    /// <summary>
    /// The links to more of the metric.
    /// </summary>
    [JsonPropertyName("links")]
    public GameCenterMatchmakingQueueRequestsV1MetricResponseDataDimensionsGameCenterDetailLinks? Links { get; set; }

    /// <summary>
    /// The resource ID of the Game Center detail of the game.
    /// </summary>
    [JsonConverter(typeof(ResourceIdOrStringConverter))]
    [JsonPropertyName("data")]
    public string? Data { get; set; }
}
