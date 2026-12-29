using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A series of measurements of how testers use a build.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betabuildusagesv1metricresponse/data-data.dictionary"/>
public sealed class BetaBuildUsagesV1MetricResponseData
{
    /// <summary>
    /// The measurements, one for each stretch of time.
    /// </summary>
    [JsonPropertyName("dataPoints")]
    public BetaBuildUsagesV1MetricResponseDataDataPoints[]? DataPoints { get; set; }
}
