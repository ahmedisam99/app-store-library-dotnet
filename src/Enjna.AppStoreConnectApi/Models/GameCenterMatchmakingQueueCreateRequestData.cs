using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a Game Center matchmaking queue.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingqueuecreaterequest/data-data.dictionary"/>
public sealed class GameCenterMatchmakingQueueCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterMatchmakingQueues</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterMatchmakingQueues";

    /// <summary>
    /// The attributes that describe the Game Center matchmaking queue to create. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required GameCenterMatchmakingQueueCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required GameCenterMatchmakingQueueCreateRequestDataRelationships Relationships { get; set; }
}
