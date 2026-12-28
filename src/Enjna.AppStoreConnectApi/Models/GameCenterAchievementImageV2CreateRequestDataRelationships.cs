using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that reserves a Game Center achievement image.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterachievementimagev2createrequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterAchievementImageV2CreateRequestDataRelationships
{
    /// <summary>
    /// The localization the image belongs to, of type <c>gameCenterAchievementLocalizations</c>.
    /// This relationship is required.
    /// </summary>
    [JsonPropertyName("localization")]
    public required RelationshipDeclaration Localization { get; set; }
}
