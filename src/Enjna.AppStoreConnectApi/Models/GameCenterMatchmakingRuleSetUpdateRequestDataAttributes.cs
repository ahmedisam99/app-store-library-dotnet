using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a Game Center matchmaking rule set.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingrulesetupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterMatchmakingRuleSetUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The smallest number of players in a match.
    /// </summary>
    [JsonPropertyName("minPlayers")]
    public int? MinPlayers { get => Get<int?>(); set => Set(value); }

    /// <summary>
    /// The largest number of players in a match.
    /// </summary>
    [JsonPropertyName("maxPlayers")]
    public int? MaxPlayers { get => Get<int?>(); set => Set(value); }
}
