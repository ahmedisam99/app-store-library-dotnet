using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The links of one dimension of a series of measurements of how testers use the beta builds of an
/// app or a beta group.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appsbetatesterusagesv1metricresponse/data-data.dictionary/dimensions-data.dictionary/betatesters-data.dictionary/links-data.dictionary"/>
public sealed class AppsBetaTesterUsagesV1MetricResponseDataDimensionsBetaTestersLinks
{
    /// <summary>
    /// The link that reads the metric with one series for each tester.
    /// </summary>
    [JsonPropertyName("groupBy")]
    public string? GroupBy { get; set; }

    /// <summary>
    /// The link to the tester.
    /// </summary>
    [JsonPropertyName("related")]
    public string? Related { get; set; }
}
