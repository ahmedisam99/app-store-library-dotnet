using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// When an in-app event you change appears on the App Store, starts and ends in some territories.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appeventupdaterequest/data-data.dictionary/attributes-data.dictionary/territoryschedules-data.dictionary"/>
public sealed class AppEventUpdateRequestDataAttributesTerritorySchedules
{
    /// <summary>
    /// The IDs of the territories the schedule is for, such as <c>USA</c>.
    /// <see cref="AppStoreConnectAPIClient.ListTerritoriesAsync"/> has them all. The event appears
    /// in the ones where the app is available. This member is required.
    /// </summary>
    [JsonPropertyName("territories")]
    public required string[] Territories { get; set; }

    /// <summary>
    /// When the event appears on the App Store, at most 14 days before it starts. Apple has been
    /// seen refusing a schedule without it, with an error that doesn't say so. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("publishStart")]
    public required DateTimeOffset PublishStart { get; set; }

    /// <summary>
    /// When the event starts. This member is required.
    /// </summary>
    [JsonPropertyName("eventStart")]
    public required DateTimeOffset EventStart { get; set; }

    /// <summary>
    /// When the event ends, from 15 minutes to 31 days after it starts. This member is required.
    /// </summary>
    [JsonPropertyName("eventEnd")]
    public required DateTimeOffset EventEnd { get; set; }
}
