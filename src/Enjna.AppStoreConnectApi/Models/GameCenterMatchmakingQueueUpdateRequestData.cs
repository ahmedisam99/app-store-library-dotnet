using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes a Game Center matchmaking queue.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingqueueupdaterequest/data-data.dictionary"/>
public sealed class GameCenterMatchmakingQueueUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterMatchmakingQueues</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterMatchmakingQueues";

    /// <summary>
    /// The opaque resource ID of the Game Center matchmaking queue to change. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change.
    /// </summary>
    [JsonPropertyName("attributes")]
    public GameCenterMatchmakingQueueUpdateRequestDataAttributes? Attributes { get; set; }

    /// <summary>
    /// The relationships to change. Leave one out to keep it as it is.
    /// </summary>
    [JsonPropertyName("relationships")]
    public GameCenterMatchmakingQueueUpdateRequestDataRelationships? Relationships { get; set; }
}
