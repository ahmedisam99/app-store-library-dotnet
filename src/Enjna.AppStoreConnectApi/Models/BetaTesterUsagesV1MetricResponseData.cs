using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A series of measurements of how a beta tester uses the beta builds of an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betatesterusagesv1metricresponse/data-data.dictionary"/>
public sealed class BetaTesterUsagesV1MetricResponseData
{
    /// <summary>
    /// The measurements, one for each stretch of time.
    /// </summary>
    [JsonPropertyName("dataPoints")]
    public BetaTesterUsagesV1MetricResponseDataDataPoints[]? DataPoints { get; set; }

    /// <summary>
    /// Which app the series is about.
    /// </summary>
    [JsonPropertyName("dimensions")]
    public BetaTesterUsagesV1MetricResponseDataDimensions? Dimensions { get; set; }
}
