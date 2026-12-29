using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The values of one measurement of the matchmaking sessions of a queue.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingsessionsv1metricresponse/data-data.dictionary/datapoints-data.dictionary/values-data.dictionary"/>
public sealed class GameCenterMatchmakingSessionsV1MetricResponseDataDataPointsValues
{
    /// <summary>
    /// Apple describes this as the number of players Game Center found for matches, but its example
    /// has 1 here beside an average of 2 players, so it looks like the number of matches. For the
    /// players, read <see cref="AveragePlayerCount"/>.
    /// </summary>
    [JsonPropertyName("count")]
    public int? Count { get; set; }

    /// <summary>
    /// The average number of players Game Center found for a match.
    /// </summary>
    [JsonPropertyName("averagePlayerCount")]
    public double? AveragePlayerCount { get; set; }

    /// <summary>
    /// The median number of players Game Center found for a match.
    /// </summary>
    [JsonPropertyName("p50PlayerCount")]
    public double? P50PlayerCount { get; set; }

    /// <summary>
    /// The 95th percentile of the number of players Game Center found for a match.
    /// </summary>
    [JsonPropertyName("p95PlayerCount")]
    public double? P95PlayerCount { get; set; }
}
