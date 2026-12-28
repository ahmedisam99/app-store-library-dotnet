using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Game Center Leaderboard Entry Submissions resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardentrysubmission/attributes-data.dictionary"/>
public sealed class GameCenterLeaderboardEntrySubmissionAttributes
{
    /// <summary>
    /// The bundle ID of the game.
    /// </summary>
    [JsonPropertyName("bundleId")]
    public string? BundleId { get; set; }

    /// <summary>
    /// The identifiers of the challenges the score counts toward.
    /// </summary>
    [JsonPropertyName("challengeIds")]
    public string[]? ChallengeIds { get; set; }

    /// <summary>
    /// A 64-bit integer of your own to store with the score, as a string. It doesn't affect the
    /// ranking.
    /// </summary>
    [JsonPropertyName("context")]
    public string? Context { get; set; }

    /// <summary>
    /// The player's game-scoped ID, which GameKit calls <c>gamePlayerID</c>.
    /// </summary>
    [JsonPropertyName("scopedPlayerId")]
    public string? ScopedPlayerId { get; set; }

    /// <summary>
    /// The score, a 64-bit integer as a string such as <c>123</c>.
    /// </summary>
    [JsonPropertyName("score")]
    public string? Score { get; set; }

    /// <summary>
    /// When the player got the score.
    /// </summary>
    [JsonPropertyName("submittedDate")]
    public DateTimeOffset? SubmittedDate { get; set; }

    /// <summary>
    /// The identifier your game uses for the leaderboard: the <c>vendorIdentifier</c> of the
    /// leaderboard.
    /// </summary>
    [JsonPropertyName("vendorIdentifier")]
    public string? VendorIdentifier { get; set; }

    /// <summary>
    /// Whether the score is for the prerelease version of the game, rather than the released one.
    /// </summary>
    [JsonPropertyName("preReleased")]
    public bool? PreReleased { get; set; }
}
