using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that submits a player's progress on an achievement.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterplayerachievementsubmissioncreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterPlayerAchievementSubmissionCreateRequestDataAttributes
{
    /// <summary>
    /// The bundle ID of the game. This attribute is required.
    /// </summary>
    [JsonPropertyName("bundleId")]
    public required string BundleId { get; set; }

    /// <summary>
    /// The identifiers of the challenges the progress counts toward.
    /// </summary>
    [JsonPropertyName("challengeIds")]
    public string[]? ChallengeIds { get; set; }

    /// <summary>
    /// How much of the achievement the player completed, as a percentage such as <c>30</c>. This
    /// attribute is required.
    /// </summary>
    [JsonPropertyName("percentageAchieved")]
    public required int PercentageAchieved { get; set; }

    /// <summary>
    /// The player's game-scoped ID, which GameKit calls <c>gamePlayerID</c>. This attribute is
    /// required.
    /// </summary>
    [JsonPropertyName("scopedPlayerId")]
    public required string ScopedPlayerId { get; set; }

    /// <summary>
    /// When the player made the progress.
    /// </summary>
    [JsonPropertyName("submittedDate")]
    public DateTimeOffset? SubmittedDate { get; set; }

    /// <summary>
    /// The identifier your game uses for the achievement: the <c>vendorIdentifier</c> of the
    /// achievement. This attribute is required.
    /// </summary>
    [JsonPropertyName("vendorIdentifier")]
    public required string VendorIdentifier { get; set; }

    /// <summary>
    /// Whether the progress is for the prerelease version of the game, rather than the released
    /// one.
    /// </summary>
    [JsonPropertyName("preReleased")]
    public bool? PreReleased { get; set; }
}
