using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// One measurement of how testers use a build.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betabuildusagesv1metricresponse/data-data.dictionary/datapoints-data.dictionary"/>
public sealed class BetaBuildUsagesV1MetricResponseDataDataPoints
{
    /// <summary>
    /// When the measurement starts. Apple's examples send a day without a time, which reads as
    /// midnight UTC.
    /// </summary>
    [JsonConverter(typeof(DateOrDateTimeOffsetConverter))]
    [JsonPropertyName("start")]
    public DateTimeOffset? Start { get; set; }

    /// <summary>
    /// When the measurement ends. Apple's examples send a day without a time, which reads as
    /// midnight UTC.
    /// </summary>
    [JsonConverter(typeof(DateOrDateTimeOffsetConverter))]
    [JsonPropertyName("end")]
    public DateTimeOffset? End { get; set; }

    /// <summary>
    /// The measured values.
    /// </summary>
    [JsonPropertyName("values")]
    public BetaBuildUsagesV1MetricResponseDataDataPointsValues? Values { get; set; }
}
