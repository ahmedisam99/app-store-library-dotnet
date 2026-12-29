using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that reserves a Game Center leaderboard set image.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardsetimagev2createrequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterLeaderboardSetImageV2CreateRequestDataRelationships
{
    /// <summary>
    /// The localization the image belongs to, of type <c>gameCenterLeaderboardSetLocalizations</c>.
    /// This relationship is required.
    /// </summary>
    [JsonPropertyName("localization")]
    public required RelationshipDeclaration Localization { get; set; }
}
