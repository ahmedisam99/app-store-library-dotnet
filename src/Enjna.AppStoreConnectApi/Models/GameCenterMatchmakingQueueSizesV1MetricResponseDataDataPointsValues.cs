using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The values of one measurement of the size of a queue.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingqueuesizesv1metricresponse/data-data.dictionary/datapoints-data.dictionary/values-data.dictionary"/>
public sealed class GameCenterMatchmakingQueueSizesV1MetricResponseDataDataPointsValues
{
    /// <summary>
    /// Apple describes this as the number of match requests in the queue, but its example has 99
    /// here beside an average of about 2, so it looks like the number of samples. For the size of
    /// the queue, read <see cref="AverageNumberOfRequests"/>.
    /// </summary>
    [JsonPropertyName("count")]
    public int? Count { get; set; }

    /// <summary>
    /// The average number of match requests in the queue.
    /// </summary>
    [JsonPropertyName("averageNumberOfRequests")]
    public double? AverageNumberOfRequests { get; set; }

    /// <summary>
    /// The median number of match requests in the queue.
    /// </summary>
    [JsonPropertyName("p50NumberOfRequests")]
    public double? P50NumberOfRequests { get; set; }

    /// <summary>
    /// The 95th percentile of the number of match requests in the queue.
    /// </summary>
    [JsonPropertyName("p95NumberOfRequests")]
    public double? P95NumberOfRequests { get; set; }
}
