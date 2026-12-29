using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// One measurement of how a beta tester uses the beta builds of an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betatesterusagesv1metricresponse/data-data.dictionary/datapoints-data.dictionary"/>
public sealed class BetaTesterUsagesV1MetricResponseDataDataPoints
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
    public BetaTesterUsagesV1MetricResponseDataDataPointsValues? Values { get; set; }
}
