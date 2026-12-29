using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The values of one measurement of the public link of a beta group.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betapubliclinkusagesv1metricresponse/data-data.dictionary/datapoints-data.dictionary/values-data.dictionary"/>
public sealed class BetaPublicLinkUsagesV1MetricResponseDataDataPointsValues
{
    /// <summary>
    /// How many people saw the link in TestFlight.
    /// </summary>
    [JsonPropertyName("viewCount")]
    public int? ViewCount { get; set; }

    /// <summary>
    /// How many people joined.
    /// </summary>
    [JsonPropertyName("acceptedCount")]
    public int? AcceptedCount { get; set; }

    /// <summary>
    /// How many people declined.
    /// </summary>
    [JsonPropertyName("didNotAcceptCount")]
    public int? DidNotAcceptCount { get; set; }

    /// <summary>
    /// How many people didn't meet the recruitment criteria.
    /// </summary>
    [JsonPropertyName("didNotMeetCriteriaCount")]
    public int? DidNotMeetCriteriaCount { get; set; }

    /// <summary>
    /// How often people who declined said that the app isn't relevant to them, as a ratio.
    /// </summary>
    [JsonPropertyName("notRelevantRatio")]
    public double? NotRelevantRatio { get; set; }

    /// <summary>
    /// How often people who declined said that it isn't clear what the app does, as a ratio.
    /// </summary>
    [JsonPropertyName("notClearRatio")]
    public double? NotClearRatio { get; set; }

    /// <summary>
    /// How often people who declined said that the app isn't interesting to them, as a ratio.
    /// </summary>
    [JsonPropertyName("notInterestingRatio")]
    public double? NotInterestingRatio { get; set; }
}
