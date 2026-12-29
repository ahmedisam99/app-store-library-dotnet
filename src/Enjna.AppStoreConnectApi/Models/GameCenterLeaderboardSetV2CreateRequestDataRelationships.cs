using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a Game Center leaderboard set.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardsetv2createrequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterLeaderboardSetV2CreateRequestDataRelationships
{
    /// <summary>
    /// The game the leaderboard set belongs to, of type <c>gameCenterDetails</c>. Set this,
    /// <see cref="GameCenterGroup"/>, or <see cref="GameCenterLeaderboards"/>.
    /// </summary>
    [JsonPropertyName("gameCenterDetail")]
    public RelationshipDeclaration? GameCenterDetail { get; set; }

    /// <summary>
    /// The group of games that share the leaderboard set, of type <c>gameCenterGroups</c>. Set
    /// this, <see cref="GameCenterDetail"/>, or <see cref="GameCenterLeaderboards"/>. The
    /// leaderboards you add later have to be in the same group.
    /// </summary>
    [JsonPropertyName("gameCenterGroup")]
    public RelationshipDeclaration? GameCenterGroup { get; set; }

    /// <summary>
    /// The leaderboards in the set, of type <c>gameCenterLeaderboards</c>. You can set this instead
    /// of a game or a group. The leaderboards have to be in the same app.
    /// </summary>
    [JsonPropertyName("gameCenterLeaderboards")]
    public RelationshipDeclarationList? GameCenterLeaderboards { get; set; }

    /// <summary>
    /// The first version of the leaderboard set. Point at the ID you gave it in the request's
    /// <c>included</c> array. This relationship is required.
    /// </summary>
    [JsonPropertyName("versions")]
    public required RelationshipDeclarationList Versions { get; set; }
}
