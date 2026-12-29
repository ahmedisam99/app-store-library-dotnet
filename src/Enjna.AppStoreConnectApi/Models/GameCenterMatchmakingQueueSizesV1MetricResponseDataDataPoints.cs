using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// One measurement of the size of a queue.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingqueuesizesv1metricresponse/data-data.dictionary/datapoints-data.dictionary"/>
public sealed class GameCenterMatchmakingQueueSizesV1MetricResponseDataDataPoints
{
    /// <summary>
    /// When the measurement starts.
    /// </summary>
    [JsonPropertyName("start")]
    public DateTimeOffset? Start { get; set; }

    /// <summary>
    /// When the measurement ends.
    /// </summary>
    [JsonPropertyName("end")]
    public DateTimeOffset? End { get; set; }

    /// <summary>
    /// The measured values.
    /// </summary>
    [JsonPropertyName("values")]
    public GameCenterMatchmakingQueueSizesV1MetricResponseDataDataPointsValues? Values { get; set; }
}
