using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Territory Availabilities resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/territoryavailability/attributes-data.dictionary"/>
public sealed class TerritoryAvailabilityAttributes
{
    /// <summary>
    /// Whether the app is available in the territory, or for pre-order there.
    /// </summary>
    [JsonPropertyName("available")]
    public bool? Available { get; set; }

    /// <summary>
    /// The date the app is released in the territory. For a pre-order, this is when people get the
    /// app.
    /// </summary>
    [JsonPropertyName("releaseDate")]
    public DateOnly? ReleaseDate { get; set; }

    /// <summary>
    /// Whether people can order the app in the territory before it is released there.
    /// </summary>
    [JsonPropertyName("preOrderEnabled")]
    public bool? PreOrderEnabled { get; set; }

    /// <summary>
    /// The date the pre-order was published in the territory.
    /// </summary>
    [JsonPropertyName("preOrderPublishDate")]
    public DateOnly? PreOrderPublishDate { get; set; }

    /// <summary>
    /// Whether people can get the app in the territory, and everything that stops them if not.
    /// </summary>
    [JsonPropertyName("contentStatuses")]
    public TerritoryAvailabilityContentStatus[]? ContentStatuses { get; set; }
}
