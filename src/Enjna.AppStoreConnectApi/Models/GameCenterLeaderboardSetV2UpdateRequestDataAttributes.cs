using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that renames a Game Center leaderboard set.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardsetv2updaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterLeaderboardSetV2UpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The new name of the leaderboard set in App Store Connect. Players never see it.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public string? ReferenceName { get => Get<string?>(); set => Set(value); }
}
