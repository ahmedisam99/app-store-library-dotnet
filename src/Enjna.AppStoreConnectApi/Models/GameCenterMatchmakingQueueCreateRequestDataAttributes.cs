using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates a Game Center matchmaking queue.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingqueuecreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterMatchmakingQueueCreateRequestDataAttributes
{
    /// <summary>
    /// The name of the queue, unique within your development team. This attribute is required.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public required string ReferenceName { get; set; }

    /// <summary>
    /// The bundle IDs of the games whose match requests without matchmaking rules join the queue
    /// too, for backward compatibility.
    /// </summary>
    [JsonPropertyName("classicMatchmakingBundleIds")]
    public string[]? ClassicMatchmakingBundleIds { get; set; }
}
