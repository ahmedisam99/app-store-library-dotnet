using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A series of measurements of the public link of a beta group.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betapubliclinkusagesv1metricresponse/data-data.dictionary"/>
public sealed class BetaPublicLinkUsagesV1MetricResponseData
{
    /// <summary>
    /// The measurements, one for each stretch of time.
    /// </summary>
    [JsonPropertyName("dataPoints")]
    public BetaPublicLinkUsagesV1MetricResponseDataDataPoints[]? DataPoints { get; set; }
}
