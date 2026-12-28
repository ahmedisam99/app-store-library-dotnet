using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates a Game Center leaderboard.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardv2createrequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterLeaderboardV2CreateRequestDataAttributes
{
    /// <summary>
    /// The format scores appear in. A localization can use another one through its
    /// <c>formatterOverride</c>. This attribute is required.
    /// </summary>
    [JsonPropertyName("defaultFormatter")]
    public required GameCenterLeaderboardFormatter DefaultFormatter { get; set; }

    /// <summary>
    /// The name of the leaderboard in App Store Connect. Players never see it. This attribute is
    /// required.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public required string ReferenceName { get; set; }

    /// <summary>
    /// The identifier your game uses for the leaderboard, such as <c>CORTADOTEMP_LB</c>. This
    /// attribute is required.
    /// </summary>
    [JsonPropertyName("vendorIdentifier")]
    public required string VendorIdentifier { get; set; }

    /// <summary>
    /// Which of a player's scores the leaderboard keeps. This attribute is required.
    /// </summary>
    [JsonPropertyName("submissionType")]
    public required GameCenterLeaderboardSubmissionType SubmissionType { get; set; }

    /// <summary>
    /// The order the leaderboard ranks scores in. This attribute is required.
    /// </summary>
    [JsonPropertyName("scoreSortType")]
    public required GameCenterLeaderboardScoreSortType ScoreSortType { get; set; }

    /// <summary>
    /// The lowest score the leaderboard accepts, as a string such as <c>0</c>.
    /// </summary>
    [JsonPropertyName("scoreRangeStart")]
    public string? ScoreRangeStart { get; set; }

    /// <summary>
    /// The highest score the leaderboard accepts, as a string such as <c>100</c>.
    /// </summary>
    [JsonPropertyName("scoreRangeEnd")]
    public string? ScoreRangeEnd { get; set; }

    /// <summary>
    /// When a recurring leaderboard first starts.
    /// </summary>
    [JsonPropertyName("recurrenceStartDate")]
    public DateTimeOffset? RecurrenceStartDate { get; set; }

    /// <summary>
    /// How long each occurrence of a recurring leaderboard lasts, as an ISO 8601 duration such as
    /// <c>PT168H</c>.
    /// </summary>
    [JsonPropertyName("recurrenceDuration")]
    public string? RecurrenceDuration { get; set; }

    /// <summary>
    /// How often a recurring leaderboard starts over, as an iCalendar rule such as
    /// <c>FREQ=DAILY;INTERVAL=7</c>.
    /// </summary>
    [JsonPropertyName("recurrenceRule")]
    public string? RecurrenceRule { get; set; }

    /// <summary>
    /// The key-value pairs that go with the leaderboard when it is associated with an activity.
    /// </summary>
    [JsonPropertyName("activityProperties")]
    public Dictionary<string, string>? ActivityProperties { get; set; }

    /// <summary>
    /// Whether players see the leaderboard.
    /// </summary>
    [JsonPropertyName("visibility")]
    public GameCenterLeaderboardVisibility? Visibility { get; set; }
}
