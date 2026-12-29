using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The values of one measurement of how testers use the beta builds of an app or a beta group.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appsbetatesterusagesv1metricresponse/data-data.dictionary/datapoints-data.dictionary/values-data.dictionary"/>
public sealed class AppsBetaTesterUsagesV1MetricResponseDataDataPointsValues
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
