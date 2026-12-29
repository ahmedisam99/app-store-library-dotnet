using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates a Game Center leaderboard set.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardsetv2createrequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterLeaderboardSetV2CreateRequestDataAttributes
{
    /// <summary>
    /// The name of the leaderboard set in App Store Connect. Players never see it. This attribute
    /// is required.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public required string ReferenceName { get; set; }

    /// <summary>
    /// The identifier your game uses for the leaderboard set. This attribute is required.
    /// </summary>
    [JsonPropertyName("vendorIdentifier")]
    public required string VendorIdentifier { get; set; }
}
