using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a Game Center matchmaking team.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingteamupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterMatchmakingTeamUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The smallest number of players on the team.
    /// </summary>
    [JsonPropertyName("minPlayers")]
    public int? MinPlayers { get => Get<int?>(); set => Set(value); }

    /// <summary>
    /// The largest number of players on the team.
    /// </summary>
    [JsonPropertyName("maxPlayers")]
    public int? MaxPlayers { get => Get<int?>(); set => Set(value); }
}
