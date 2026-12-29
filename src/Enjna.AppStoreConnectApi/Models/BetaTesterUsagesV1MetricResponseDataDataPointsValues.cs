using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The values of one measurement of how a beta tester uses the beta builds of an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betatesterusagesv1metricresponse/data-data.dictionary/datapoints-data.dictionary/values-data.dictionary"/>
public sealed class BetaTesterUsagesV1MetricResponseDataDataPointsValues
{
    /// <summary>
    /// How many times a build crashed.
    /// </summary>
    [JsonPropertyName("crashCount")]
    public int? CrashCount { get; set; }

    /// <summary>
    /// How many times the app was used.
    /// </summary>
    [JsonPropertyName("sessionCount")]
    public int? SessionCount { get; set; }

    /// <summary>
    /// How many times feedback was sent. App Store Connect Help describes this as screenshot
    /// feedback.
    /// </summary>
    [JsonPropertyName("feedbackCount")]
    public int? FeedbackCount { get; set; }
}
