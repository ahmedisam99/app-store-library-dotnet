using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// An earlier schedule of an in-app event.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appevent/attributes-data.dictionary/archivedterritoryschedules-data.dictionary"/>
public sealed class AppEventAttributesArchivedTerritorySchedules
{
    /// <summary>
    /// The IDs of the territories the schedule is for, such as <c>USA</c>.
    /// </summary>
    [JsonPropertyName("territories")]
    public string[]? Territories { get; set; }

    /// <summary>
    /// When the event appears on the App Store.
    /// </summary>
    [JsonPropertyName("publishStart")]
    public DateTimeOffset? PublishStart { get; set; }

    /// <summary>
    /// When the event starts.
    /// </summary>
    [JsonPropertyName("eventStart")]
    public DateTimeOffset? EventStart { get; set; }

    /// <summary>
    /// When the event ends.
    /// </summary>
    [JsonPropertyName("eventEnd")]
    public DateTimeOffset? EventEnd { get; set; }
}
