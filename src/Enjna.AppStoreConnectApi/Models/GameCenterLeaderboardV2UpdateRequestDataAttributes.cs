using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a Game Center leaderboard.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardv2updaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterLeaderboardV2UpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The format scores appear in. A localization can use another one through its
    /// <c>formatterOverride</c>.
    /// </summary>
    [JsonPropertyName("defaultFormatter")]
    public GameCenterLeaderboardFormatter? DefaultFormatter { get => Get<GameCenterLeaderboardFormatter?>(); set => Set(value); }

    /// <summary>
    /// The name of the leaderboard in App Store Connect. Players never see it.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public string? ReferenceName { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// Which of a player's scores the leaderboard keeps.
    /// </summary>
    [JsonPropertyName("submissionType")]
    public GameCenterLeaderboardSubmissionType? SubmissionType { get => Get<GameCenterLeaderboardSubmissionType?>(); set => Set(value); }

    /// <summary>
    /// The order the leaderboard ranks scores in.
    /// </summary>
    [JsonPropertyName("scoreSortType")]
    public GameCenterLeaderboardScoreSortType? ScoreSortType { get => Get<GameCenterLeaderboardScoreSortType?>(); set => Set(value); }

    /// <summary>
    /// The lowest score the leaderboard accepts, as a string such as <c>0</c>.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("scoreRangeStart")]
    public string? ScoreRangeStart { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The highest score the leaderboard accepts, as a string such as <c>100</c>.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("scoreRangeEnd")]
    public string? ScoreRangeEnd { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// When a recurring leaderboard first starts.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("recurrenceStartDate")]
    public DateTimeOffset? RecurrenceStartDate { get => Get<DateTimeOffset?>(); set => Set(value); }

    /// <summary>
    /// How long each occurrence of a recurring leaderboard lasts, as an ISO 8601 duration such as
    /// <c>PT168H</c>.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("recurrenceDuration")]
    public string? RecurrenceDuration { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// How often a recurring leaderboard starts over, as an iCalendar rule such as
    /// <c>FREQ=DAILY;INTERVAL=7</c>.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("recurrenceRule")]
    public string? RecurrenceRule { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// Whether the leaderboard is archived.
    /// </summary>
    [JsonPropertyName("archived")]
    public bool? Archived { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// The key-value pairs that go with the leaderboard when it is associated with an activity.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("activityProperties")]
    public Dictionary<string, string>? ActivityProperties { get => Get<Dictionary<string, string>?>(); set => Set(value); }

    /// <summary>
    /// Whether players see the leaderboard.
    /// </summary>
    [JsonPropertyName("visibility")]
    public GameCenterLeaderboardVisibility? Visibility { get => Get<GameCenterLeaderboardVisibility?>(); set => Set(value); }
}
