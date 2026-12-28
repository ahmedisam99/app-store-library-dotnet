using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Game Center Leaderboard Sets resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardsetv2/attributes-data.dictionary"/>
public sealed class GameCenterLeaderboardSetV2Attributes
{
    /// <summary>
    /// The name of the leaderboard set in App Store Connect. Players never see it.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public string? ReferenceName { get; set; }

    /// <summary>
    /// The identifier your game uses for the leaderboard set.
    /// </summary>
    [JsonPropertyName("vendorIdentifier")]
    public string? VendorIdentifier { get; set; }
}
