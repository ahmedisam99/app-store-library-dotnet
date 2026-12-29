using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The dimensions of a series of measurements of the match requests of a game.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingapprequestsv1metricresponse/data-data.dictionary/dimensions-data.dictionary"/>
public sealed class GameCenterMatchmakingAppRequestsV1MetricResponseDataDimensions
{
    /// <summary>
    /// How the match requests ended.
    /// </summary>
    [JsonPropertyName("result")]
    public GameCenterMatchmakingAppRequestsV1MetricResponseDataDimensionsResult? Result { get; set; }
}
