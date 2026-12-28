using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a Game Center activity.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenteractivitycreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterActivityCreateRequestDataRelationships
{
    /// <summary>
    /// The game the activity belongs to, of type <c>gameCenterDetails</c>. Set this or
    /// <see cref="GameCenterGroup"/>.
    /// </summary>
    [JsonPropertyName("gameCenterDetail")]
    public RelationshipDeclaration? GameCenterDetail { get; set; }

    /// <summary>
    /// The group of games that share the activity, of type <c>gameCenterGroups</c>. Set this or
    /// <see cref="GameCenterDetail"/>. If the activity's leaderboard belongs to a group, set this.
    /// </summary>
    [JsonPropertyName("gameCenterGroup")]
    public RelationshipDeclaration? GameCenterGroup { get; set; }

    /// <summary>
    /// The first version of the activity. Point at the ID you gave it in the request's
    /// <c>included</c> array.
    /// </summary>
    [JsonPropertyName("versions")]
    public RelationshipDeclarationList? Versions { get; set; }
}
