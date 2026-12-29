using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of a player in a sample match request.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingtestplayerpropertyinlinecreate/attributes-data.dictionary"/>
public sealed class GameCenterMatchmakingTestPlayerPropertyInlineCreateAttributes
{
    /// <summary>
    /// The ID of the player, unique within the test. The results use it.
    /// </summary>
    [JsonPropertyName("playerId")]
    public string? PlayerId { get; set; }

    /// <summary>
    /// The properties of the player that the rules compare.
    /// </summary>
    [JsonPropertyName("properties")]
    public GameCenterMatchmakingProperty[]? Properties { get; set; }
}
