using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The dimensions of a series of measurements of how testers use the beta builds of an app or a
/// beta group.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appsbetatesterusagesv1metricresponse/data-data.dictionary/dimensions-data.dictionary"/>
public sealed class AppsBetaTesterUsagesV1MetricResponseDataDimensions
{
    /// <summary>
    /// The tester the series is about.
    /// </summary>
    [JsonPropertyName("betaTesters")]
    public AppsBetaTesterUsagesV1MetricResponseDataDimensionsBetaTesters? BetaTesters { get; set; }
}
