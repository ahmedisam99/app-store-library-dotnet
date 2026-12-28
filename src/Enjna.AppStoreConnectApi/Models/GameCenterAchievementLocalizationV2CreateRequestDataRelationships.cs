using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a Game Center achievement localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterachievementlocalizationv2createrequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterAchievementLocalizationV2CreateRequestDataRelationships
{
    /// <summary>
    /// The version the localization belongs to, of type <c>gameCenterAchievementVersions</c>. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("version")]
    public required RelationshipDeclaration Version { get; set; }
}
