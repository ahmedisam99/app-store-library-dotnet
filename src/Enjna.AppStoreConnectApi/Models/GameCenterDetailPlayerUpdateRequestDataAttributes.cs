using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a player.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterdetailplayerupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterDetailPlayerUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// Whether to block the player from playing the game.
    /// </summary>
    [JsonPropertyName("blocked")]
    public bool? Blocked { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// The bundle ID of the game.
    /// </summary>
    [JsonPropertyName("bundleId")]
    public string? BundleId { get => Get<string?>(); set => Set(value); }
}
