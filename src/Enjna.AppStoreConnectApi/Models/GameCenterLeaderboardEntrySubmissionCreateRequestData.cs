using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that submits a player's score to a leaderboard.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardentrysubmissioncreaterequest/data-data.dictionary"/>
public sealed class GameCenterLeaderboardEntrySubmissionCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterLeaderboardEntrySubmissions</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterLeaderboardEntrySubmissions";

    /// <summary>
    /// The attributes that describe the player's score to submit. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required GameCenterLeaderboardEntrySubmissionCreateRequestDataAttributes Attributes { get; set; }
}
