using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a Game Center achievement.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterachievementv2createrequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterAchievementV2CreateRequestDataRelationships
{
    /// <summary>
    /// The game the achievement belongs to, of type <c>gameCenterDetails</c>. Set this or
    /// <see cref="GameCenterGroup"/>.
    /// </summary>
    [JsonPropertyName("gameCenterDetail")]
    public RelationshipDeclaration? GameCenterDetail { get; set; }

    /// <summary>
    /// The group of games that share the achievement, of type <c>gameCenterGroups</c>. Set this or
    /// <see cref="GameCenterDetail"/>.
    /// </summary>
    [JsonPropertyName("gameCenterGroup")]
    public RelationshipDeclaration? GameCenterGroup { get; set; }

    /// <summary>
    /// The first version of the achievement. Point at the ID you gave it in the request's
    /// <c>included</c> array. This relationship is required.
    /// </summary>
    [JsonPropertyName("versions")]
    public required RelationshipDeclarationList Versions { get; set; }
}
