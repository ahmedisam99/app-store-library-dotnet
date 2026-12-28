using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The links of one dimension of a series of measurements of the match requests of a queue.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingqueuerequestsv1metricresponse/data-data.dictionary/dimensions-data.dictionary/gamecenterdetail-data.dictionary/links-data.dictionary"/>
public sealed class GameCenterMatchmakingQueueRequestsV1MetricResponseDataDimensionsGameCenterDetailLinks
{
    /// <summary>
    /// The link that reads the metric split by <c>gameCenterDetail</c>. Apple's example leaves out
    /// the granularity that the endpoint requires, so call the method again with <c>groupBy</c> in
    /// the query instead of following it.
    /// </summary>
    [JsonPropertyName("groupBy")]
    public string? GroupBy { get; set; }

    /// <summary>
    /// The link to the Game Center detail.
    /// </summary>
    [JsonPropertyName("related")]
    public string? Related { get; set; }
}
