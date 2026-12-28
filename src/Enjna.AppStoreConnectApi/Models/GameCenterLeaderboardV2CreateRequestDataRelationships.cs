using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a Game Center leaderboard.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardv2createrequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterLeaderboardV2CreateRequestDataRelationships
{
    /// <summary>
    /// The game the leaderboard belongs to, of type <c>gameCenterDetails</c>. Set this or
    /// <see cref="GameCenterGroup"/>.
    /// </summary>
    [JsonPropertyName("gameCenterDetail")]
    public RelationshipDeclaration? GameCenterDetail { get; set; }

    /// <summary>
    /// The group of games that share the leaderboard, of type <c>gameCenterGroups</c>. Set this or
    /// <see cref="GameCenterDetail"/>.
    /// </summary>
    [JsonPropertyName("gameCenterGroup")]
    public RelationshipDeclaration? GameCenterGroup { get; set; }

    /// <summary>
    /// The leaderboard sets to add the leaderboard to, of type <c>gameCenterLeaderboardSets</c>.
    /// Once an app has a leaderboard set, Apple requires every new leaderboard to be in one.
    /// </summary>
    [JsonPropertyName("gameCenterLeaderboardSets")]
    public RelationshipDeclarationList? GameCenterLeaderboardSets { get; set; }

    /// <summary>
    /// The first version of the leaderboard. Point at the ID you gave it in the request's
    /// <c>included</c> array. This relationship is required.
    /// </summary>
    [JsonPropertyName("versions")]
    public required RelationshipDeclarationList Versions { get; set; }
}
