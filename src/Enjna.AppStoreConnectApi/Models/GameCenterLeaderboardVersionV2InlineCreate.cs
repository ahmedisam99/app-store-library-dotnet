using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The first version of a Game Center leaderboard, sent in the <c>included</c> array of the request
/// that creates the leaderboard, so that its <c>versions</c> relationship can point at it. Give it
/// an ID of your own, such as <c>${version1}</c>, and reference that ID from the relationship.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardversionv2inlinecreate"/>
public sealed class GameCenterLeaderboardVersionV2InlineCreate
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterLeaderboardVersions</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterLeaderboardVersions";

    /// <summary>
    /// The ID that the <c>versions</c> relationship of the request uses to refer to this version.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// The leaderboard the version belongs to.
    /// </summary>
    [JsonPropertyName("relationships")]
    public GameCenterLeaderboardVersionV2InlineCreateRelationships? Relationships { get; set; }
}
