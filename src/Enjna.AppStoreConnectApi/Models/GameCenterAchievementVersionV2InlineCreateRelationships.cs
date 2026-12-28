using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of a version sent in the <c>included</c> array of the request that creates a
/// Game Center achievement.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterachievementversionv2inlinecreate/relationships-data.dictionary"/>
public sealed class GameCenterAchievementVersionV2InlineCreateRelationships
{
    /// <summary>
    /// The achievement the version belongs to, of type <c>gameCenterAchievements</c>. It has no ID
    /// until the request succeeds, so you normally leave this out.
    /// </summary>
    [JsonPropertyName("achievement")]
    public RelationshipDeclaration? Achievement { get; set; }
}
