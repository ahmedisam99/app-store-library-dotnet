using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Game Center Matchmaking Queues resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingqueue/attributes-data.dictionary"/>
public sealed class GameCenterMatchmakingQueueAttributes
{
    /// <summary>
    /// The name of the queue, unique within your development team.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public string? ReferenceName { get; set; }

    /// <summary>
    /// The bundle IDs of the games whose match requests without matchmaking rules join the queue
    /// too, for backward compatibility.
    /// </summary>
    [JsonPropertyName("classicMatchmakingBundleIds")]
    public string[]? ClassicMatchmakingBundleIds { get; set; }
}
