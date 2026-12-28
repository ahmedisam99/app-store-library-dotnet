using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that submits a player's score to a leaderboard.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardentrysubmissioncreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterLeaderboardEntrySubmissionCreateRequestDataAttributes
{
    /// <summary>
    /// The bundle ID of the game. This attribute is required.
    /// </summary>
    [JsonPropertyName("bundleId")]
    public required string BundleId { get; set; }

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
    /// The player's game-scoped ID, which GameKit calls <c>gamePlayerID</c>. This attribute is
    /// required.
    /// </summary>
    [JsonPropertyName("scopedPlayerId")]
    public required string ScopedPlayerId { get; set; }

    /// <summary>
    /// The score, a 64-bit integer as a string such as <c>123</c>. This attribute is required.
    /// </summary>
    [JsonPropertyName("score")]
    public required string Score { get; set; }

    /// <summary>
    /// When the player got the score.
    /// </summary>
    [JsonPropertyName("submittedDate")]
    public DateTimeOffset? SubmittedDate { get; set; }

    /// <summary>
    /// The identifier your game uses for the leaderboard: the <c>vendorIdentifier</c> of the
    /// leaderboard. This attribute is required.
    /// </summary>
    [JsonPropertyName("vendorIdentifier")]
    public required string VendorIdentifier { get; set; }

    /// <summary>
    /// Whether the score is for the prerelease version of the game, rather than the released one.
    /// </summary>
    [JsonPropertyName("preReleased")]
    public bool? PreReleased { get; set; }
}
