using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of a version sent in the <c>included</c> array of the request that creates a
/// Game Center leaderboard set.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardsetversionv2inlinecreate/relationships-data.dictionary"/>
public sealed class GameCenterLeaderboardSetVersionV2InlineCreateRelationships
{
    /// <summary>
    /// The leaderboard set the version belongs to, of type <c>gameCenterLeaderboardSets</c>. It has
    /// no ID until the request succeeds, so you normally leave this out.
    /// </summary>
    [JsonPropertyName("leaderboardSet")]
    public RelationshipDeclaration? LeaderboardSet { get; set; }
}
