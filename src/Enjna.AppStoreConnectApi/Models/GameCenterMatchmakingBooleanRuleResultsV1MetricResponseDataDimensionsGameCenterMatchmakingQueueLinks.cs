using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The links of one dimension of a series of measurements of the results of a rule that returns a
/// Boolean.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingbooleanruleresultsv1metricresponse/data-data.dictionary/dimensions-data.dictionary/gamecentermatchmakingqueue-data.dictionary/links-data.dictionary"/>
public sealed class GameCenterMatchmakingBooleanRuleResultsV1MetricResponseDataDimensionsGameCenterMatchmakingQueueLinks
{
    /// <summary>
    /// The link that reads the metric split by <c>gameCenterMatchmakingQueue</c>. Apple's example
    /// leaves out the granularity that the endpoint requires, so call the method again with
    /// <c>groupBy</c> in the query instead of following it.
    /// </summary>
    [JsonPropertyName("groupBy")]
    public string? GroupBy { get; set; }

    /// <summary>
    /// The link to the queue.
    /// </summary>
    [JsonPropertyName("related")]
    public string? Related { get; set; }
}
