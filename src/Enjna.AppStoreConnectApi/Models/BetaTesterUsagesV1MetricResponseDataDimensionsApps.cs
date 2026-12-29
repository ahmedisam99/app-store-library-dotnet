using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// One dimension of a series of measurements of how a beta tester uses the beta builds of an app:
/// the app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betatesterusagesv1metricresponse/data-data.dictionary/dimensions-data.dictionary/apps-data.dictionary"/>
public sealed class BetaTesterUsagesV1MetricResponseDataDimensionsApps
{
    /// <summary>
    /// The links to more of the metric.
    /// </summary>
    [JsonPropertyName("links")]
    public BetaTesterUsagesV1MetricResponseDataDimensionsAppsLinks? Links { get; set; }

    /// <summary>
    /// The resource ID of the app.
    /// </summary>
    [JsonConverter(typeof(ResourceIdOrStringConverter))]
    [JsonPropertyName("data")]
    public string? Data { get; set; }
}
