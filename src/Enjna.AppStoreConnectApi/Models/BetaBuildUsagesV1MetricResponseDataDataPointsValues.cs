using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The values of one measurement of how testers use a build.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betabuildusagesv1metricresponse/data-data.dictionary/datapoints-data.dictionary/values-data.dictionary"/>
public sealed class BetaBuildUsagesV1MetricResponseDataDataPointsValues
{
    /// <summary>
    /// How many testers were invited.
    /// </summary>
    [JsonPropertyName("inviteCount")]
    public int? InviteCount { get; set; }

    /// <summary>
    /// How many times the build was installed.
    /// </summary>
    [JsonPropertyName("installCount")]
    public int? InstallCount { get; set; }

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
    /// How many times feedback was sent.
    /// </summary>
    [JsonPropertyName("feedbackCount")]
    public int? FeedbackCount { get; set; }
}
