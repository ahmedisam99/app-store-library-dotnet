using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of a version sent in the <c>included</c> array of the request that creates a
/// Game Center leaderboard.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardversionv2inlinecreate/relationships-data.dictionary"/>
public sealed class GameCenterLeaderboardVersionV2InlineCreateRelationships
{
    /// <summary>
    /// The leaderboard the version belongs to, of type <c>gameCenterLeaderboards</c>. It has no ID
    /// until the request succeeds, so you normally leave this out.
    /// </summary>
    [JsonPropertyName("leaderboard")]
    public RelationshipDeclaration? Leaderboard { get; set; }
}
