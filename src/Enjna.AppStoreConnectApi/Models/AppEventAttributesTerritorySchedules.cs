using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// When an in-app event appears on the App Store, starts and ends in some territories.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appevent/attributes-data.dictionary/territoryschedules-data.dictionary"/>
public sealed class AppEventAttributesTerritorySchedules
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
