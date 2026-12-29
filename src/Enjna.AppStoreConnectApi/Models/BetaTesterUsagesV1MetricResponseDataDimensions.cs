using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The dimensions of a series of measurements of how a beta tester uses the beta builds of an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betatesterusagesv1metricresponse/data-data.dictionary/dimensions-data.dictionary"/>
public sealed class BetaTesterUsagesV1MetricResponseDataDimensions
{
    /// <summary>
    /// The app the series is about.
    /// </summary>
    [JsonPropertyName("apps")]
    public BetaTesterUsagesV1MetricResponseDataDimensionsApps? Apps { get; set; }
}
