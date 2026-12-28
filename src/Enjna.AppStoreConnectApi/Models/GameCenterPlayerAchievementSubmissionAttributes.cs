using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Game Center Player Achievement Submissions resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterplayerachievementsubmission/attributes-data.dictionary"/>
public sealed class GameCenterPlayerAchievementSubmissionAttributes
{
    /// <summary>
    /// The bundle ID of the game.
    /// </summary>
    [JsonPropertyName("bundleId")]
    public string? BundleId { get; set; }

    /// <summary>
    /// The identifiers of the challenges the progress counts toward.
    /// </summary>
    [JsonPropertyName("challengeIds")]
    public string[]? ChallengeIds { get; set; }

    /// <summary>
    /// How much of the achievement the player completed, as a percentage such as <c>30</c>.
    /// </summary>
    [JsonPropertyName("percentageAchieved")]
    public int? PercentageAchieved { get; set; }

    /// <summary>
    /// The player's game-scoped ID, which GameKit calls <c>gamePlayerID</c>.
    /// </summary>
    [JsonPropertyName("scopedPlayerId")]
    public string? ScopedPlayerId { get; set; }

    /// <summary>
    /// When the player made the progress.
    /// </summary>
    [JsonPropertyName("submittedDate")]
    public DateTimeOffset? SubmittedDate { get; set; }

    /// <summary>
    /// The identifier your game uses for the achievement: the <c>vendorIdentifier</c> of the
    /// achievement.
    /// </summary>
    [JsonPropertyName("vendorIdentifier")]
    public string? VendorIdentifier { get; set; }

    /// <summary>
    /// Whether the progress is for the prerelease version of the game, rather than the released
    /// one.
    /// </summary>
    [JsonPropertyName("preReleased")]
    public bool? PreReleased { get; set; }
}
