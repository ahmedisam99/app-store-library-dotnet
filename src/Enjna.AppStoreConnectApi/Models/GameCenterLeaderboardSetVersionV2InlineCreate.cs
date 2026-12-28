using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The first version of a Game Center leaderboard set, sent in the <c>included</c> array of the
/// request that creates the leaderboard set, so that its <c>versions</c> relationship can point at
/// it. Give it an ID of your own, such as <c>${version1}</c>, and reference that ID from the
/// relationship.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardsetversionv2inlinecreate"/>
public sealed class GameCenterLeaderboardSetVersionV2InlineCreate
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterLeaderboardSetVersions</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterLeaderboardSetVersions";

    /// <summary>
    /// The ID that the <c>versions</c> relationship of the request uses to refer to this version.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// The leaderboard set the version belongs to.
    /// </summary>
    [JsonPropertyName("relationships")]
    public GameCenterLeaderboardSetVersionV2InlineCreateRelationships? Relationships { get; set; }
}
