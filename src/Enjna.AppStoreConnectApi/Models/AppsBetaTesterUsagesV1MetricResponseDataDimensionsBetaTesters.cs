using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// One dimension of a series of measurements of how testers use the beta builds of an app or a beta
/// group: the tester.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appsbetatesterusagesv1metricresponse/data-data.dictionary/dimensions-data.dictionary/betatesters-data.dictionary"/>
public sealed class AppsBetaTesterUsagesV1MetricResponseDataDimensionsBetaTesters
{
    /// <summary>
    /// The links to more of the metric.
    /// </summary>
    [JsonPropertyName("links")]
    public AppsBetaTesterUsagesV1MetricResponseDataDimensionsBetaTestersLinks? Links { get; set; }

    /// <summary>
    /// The resource ID of the tester.
    /// </summary>
    [JsonConverter(typeof(ResourceIdOrStringConverter))]
    [JsonPropertyName("data")]
    public string? Data { get; set; }
}
