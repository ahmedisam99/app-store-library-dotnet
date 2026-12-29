using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an App Store Version Phased Releases resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionphasedrelease/attributes-data.dictionary"/>
public sealed class AppStoreVersionPhasedReleaseAttributes
{
    /// <summary>
    /// How far the phased release has got.
    /// </summary>
    [JsonPropertyName("phasedReleaseState")]
    public PhasedReleaseState? PhasedReleaseState { get; set; }

    /// <summary>
    /// When the phased release started.
    /// </summary>
    [JsonPropertyName("startDate")]
    public DateTimeOffset? StartDate { get; set; }

    /// <summary>
    /// How long the phased release has been paused for, over all its pauses. Apple doesn't say in
    /// which unit, though it gives the limit as 30 days.
    /// </summary>
    [JsonPropertyName("totalPauseDuration")]
    public int? TotalPauseDuration { get; set; }

    /// <summary>
    /// The day the phased release is on. The update reaches 1% of the people with automatic updates
    /// on day 1, then 2%, 5%, 10%, 20% and 50%, and all of them on day 7.
    /// </summary>
    [JsonPropertyName("currentDayNumber")]
    public int? CurrentDayNumber { get; set; }
}
