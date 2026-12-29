using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a Game Center matchmaking queue.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingqueueupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterMatchmakingQueueUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The bundle IDs of the games whose match requests without matchmaking rules join the queue
    /// too, for backward compatibility.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("classicMatchmakingBundleIds")]
    public string[]? ClassicMatchmakingBundleIds { get => Get<string[]?>(); set => Set(value); }
}
