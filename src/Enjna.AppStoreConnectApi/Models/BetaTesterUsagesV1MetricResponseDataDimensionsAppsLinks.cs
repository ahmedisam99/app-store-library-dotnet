using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The links of one dimension of a series of measurements of how a beta tester uses the beta builds
/// of an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betatesterusagesv1metricresponse/data-data.dictionary/dimensions-data.dictionary/apps-data.dictionary/links-data.dictionary"/>
public sealed class BetaTesterUsagesV1MetricResponseDataDimensionsAppsLinks
{
    /// <summary>
    /// The link that reads the metric with one series for each app. The endpoint measures one app
    /// at a time, and Apple's example leaves this out.
    /// </summary>
    [JsonPropertyName("groupBy")]
    public string? GroupBy { get; set; }

    /// <summary>
    /// The link to the app.
    /// </summary>
    [JsonPropertyName("related")]
    public string? Related { get; set; }
}
