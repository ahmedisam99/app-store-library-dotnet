using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Game Center Score Moderations resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterscoremoderation/attributes-data.dictionary"/>
public sealed class GameCenterScoreModerationAttributes
{
    /// <summary>
    /// The rank of the score on the leaderboard, a 64-bit integer as a string.
    /// </summary>
    [JsonPropertyName("rank")]
    public string? Rank { get; set; }

    /// <summary>
    /// The score, a 64-bit integer as a string.
    /// </summary>
    [JsonPropertyName("score")]
    public string? Score { get; set; }

    /// <summary>
    /// When the player submitted the score.
    /// </summary>
    [JsonPropertyName("submittedDate")]
    public DateTimeOffset? SubmittedDate { get; set; }

    /// <summary>
    /// Whether the score is blocked from the leaderboard.
    /// </summary>
    [JsonPropertyName("blocked")]
    public bool? Blocked { get; set; }

    /// <summary>
    /// Whether the player submitted the score to a prerelease version of the game.
    /// </summary>
    [JsonPropertyName("preReleased")]
    public bool? PreReleased { get; set; }

    /// <summary>
    /// A 64-bit integer your game stored with the score, as a string. It doesn't affect the
    /// ranking.
    /// </summary>
    [JsonPropertyName("context")]
    public string? Context { get; set; }

    /// <summary>
    /// The identifiers of the challenges the score completes.
    /// </summary>
    [JsonPropertyName("challengeIds")]
    public string[]? ChallengeIds { get; set; }
}
