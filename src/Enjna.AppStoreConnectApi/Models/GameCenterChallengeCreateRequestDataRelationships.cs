using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a Game Center challenge.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterchallengecreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterChallengeCreateRequestDataRelationships
{
    /// <summary>
    /// The game the challenge belongs to, of type <c>gameCenterDetails</c>. Set this or
    /// <see cref="GameCenterGroup"/>.
    /// </summary>
    [JsonPropertyName("gameCenterDetail")]
    public RelationshipDeclaration? GameCenterDetail { get; set; }

    /// <summary>
    /// The group of games that share the challenge, of type <c>gameCenterGroups</c>. Set this or
    /// <see cref="GameCenterDetail"/>. If the challenge's leaderboard belongs to a group, set this.
    /// </summary>
    [JsonPropertyName("gameCenterGroup")]
    public RelationshipDeclaration? GameCenterGroup { get; set; }

    /// <summary>
    /// The first version of the challenge. Point at the ID you gave it in the request's
    /// <c>included</c> array.
    /// </summary>
    [JsonPropertyName("versions")]
    public RelationshipDeclarationList? Versions { get; set; }

    /// <summary>
    /// The leaderboard the challenge is built on, of type <c>gameCenterLeaderboards</c>. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("leaderboardV2")]
    public required RelationshipDeclaration LeaderboardV2 { get; set; }
}
