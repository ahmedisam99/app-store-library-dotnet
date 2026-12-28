using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a Game Center achievement version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterachievementversionv2createrequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterAchievementVersionV2CreateRequestDataRelationships
{
    /// <summary>
    /// The achievement the version belongs to, of type <c>gameCenterAchievements</c>. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("achievement")]
    public required RelationshipDeclaration Achievement { get; set; }
}
