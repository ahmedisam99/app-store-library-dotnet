using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that reserves a Game Center leaderboard image.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardimagev2createrequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterLeaderboardImageV2CreateRequestDataRelationships
{
    /// <summary>
    /// The localization the image belongs to, of type <c>gameCenterLeaderboardLocalizations</c>.
    /// This relationship is required.
    /// </summary>
    [JsonPropertyName("localization")]
    public required RelationshipDeclaration Localization { get; set; }
}
