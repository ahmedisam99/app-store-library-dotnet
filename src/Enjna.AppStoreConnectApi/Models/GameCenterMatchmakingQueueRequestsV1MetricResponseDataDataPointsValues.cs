using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The values of one measurement of the match requests of a queue.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingqueuerequestsv1metricresponse/data-data.dictionary/datapoints-data.dictionary/values-data.dictionary"/>
public sealed class GameCenterMatchmakingQueueRequestsV1MetricResponseDataDataPointsValues
{
    /// <summary>
    /// The number of match requests.
    /// </summary>
    [JsonPropertyName("count")]
    public int? Count { get; set; }

    /// <summary>
    /// The average time match requests spent in the queue, in seconds.
    /// </summary>
    [JsonPropertyName("averageSecondsInQueue")]
    public double? AverageSecondsInQueue { get; set; }

    /// <summary>
    /// The median time match requests spent in the queue, in seconds.
    /// </summary>
    [JsonPropertyName("p50SecondsInQueue")]
    public double? P50SecondsInQueue { get; set; }

    /// <summary>
    /// The 95th percentile of the time match requests spent in the queue, in seconds.
    /// </summary>
    [JsonPropertyName("p95SecondsInQueue")]
    public double? P95SecondsInQueue { get; set; }
}
