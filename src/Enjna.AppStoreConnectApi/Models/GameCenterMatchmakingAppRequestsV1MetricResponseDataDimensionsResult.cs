using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// One dimension of a series of measurements of the match requests of a game: how the match
/// requests ended.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingapprequestsv1metricresponse/data-data.dictionary/dimensions-data.dictionary/result-data.dictionary"/>
public sealed class GameCenterMatchmakingAppRequestsV1MetricResponseDataDimensionsResult
{
    /// <summary>
    /// The links to more of the metric.
    /// </summary>
    [JsonPropertyName("links")]
    public GameCenterMatchmakingAppRequestsV1MetricResponseDataDimensionsResultLinks? Links { get; set; }

    /// <summary>
    /// How the match requests of the series ended.
    /// </summary>
    [JsonPropertyName("data")]
    public GameCenterMatchmakingRequestResult? Data { get; set; }
}
