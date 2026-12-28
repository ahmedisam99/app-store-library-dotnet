using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes a player.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterdetailplayerupdaterequest/data-data.dictionary"/>
public sealed class GameCenterDetailPlayerUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterDetailPlayers</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterDetailPlayers";

    /// <summary>
    /// The game-scoped ID of the player to change, which is the <c>gamePlayerID</c> of GameKit. This
    /// member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value.
    /// </summary>
    [JsonPropertyName("attributes")]
    public GameCenterDetailPlayerUpdateRequestDataAttributes? Attributes { get; set; }
}
