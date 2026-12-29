using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A series of measurements of how testers use the beta builds of an app or a beta group. You get
/// one series for each tester.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appsbetatesterusagesv1metricresponse/data-data.dictionary"/>
public sealed class AppsBetaTesterUsagesV1MetricResponseData
{
    /// <summary>
    /// The measurements, one for each stretch of time.
    /// </summary>
    [JsonPropertyName("dataPoints")]
    public AppsBetaTesterUsagesV1MetricResponseDataDataPoints[]? DataPoints { get; set; }

    /// <summary>
    /// Which tester the series is about.
    /// </summary>
    [JsonPropertyName("dimensions")]
    public AppsBetaTesterUsagesV1MetricResponseDataDimensions? Dimensions { get; set; }
}
