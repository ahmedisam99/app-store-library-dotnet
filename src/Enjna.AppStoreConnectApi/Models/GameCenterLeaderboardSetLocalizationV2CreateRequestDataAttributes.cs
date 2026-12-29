using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates a Game Center leaderboard set localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardsetlocalizationv2createrequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterLeaderboardSetLocalizationV2CreateRequestDataAttributes
{
    /// <summary>
    /// The locale to write the localization for, such as <c>en-US</c>. This attribute is required.
    /// </summary>
    [JsonPropertyName("locale")]
    public required string Locale { get; set; }

    /// <summary>
    /// The name players see for the leaderboard set. This attribute is required.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }
}
