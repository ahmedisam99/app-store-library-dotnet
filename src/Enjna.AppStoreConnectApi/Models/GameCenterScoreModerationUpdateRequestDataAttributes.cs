using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a score.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterscoremoderationupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterScoreModerationUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// Whether to block the score. Blocking removes it from the leaderboard, and unblocking puts it
    /// back.
    /// </summary>
    [JsonPropertyName("blocked")]
    public bool? Blocked { get => Get<bool?>(); set => Set(value); }
}
