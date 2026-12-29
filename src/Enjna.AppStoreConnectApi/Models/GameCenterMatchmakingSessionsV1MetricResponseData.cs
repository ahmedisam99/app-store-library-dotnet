using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A series of measurements of the matchmaking sessions of a queue.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingsessionsv1metricresponse/data-data.dictionary"/>
public sealed class GameCenterMatchmakingSessionsV1MetricResponseData
{
    /// <summary>
    /// The measurements, one for each stretch of time.
    /// </summary>
    [JsonPropertyName("dataPoints")]
    public GameCenterMatchmakingSessionsV1MetricResponseDataDataPoints[]? DataPoints { get; set; }

    /// <summary>
    /// How much time each measurement covers.
    /// </summary>
    [JsonPropertyName("granularity")]
    public GameCenterMatchmakingMetricGranularity? Granularity { get; set; }
}
