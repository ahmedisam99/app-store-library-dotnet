using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the availability in one territory that you create inline.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/territoryavailabilityinlinecreate/attributes-data.dictionary"/>
public sealed class TerritoryAvailabilityInlineCreateAttributes
{
    /// <summary>
    /// Whether the app is available in the territory, or for pre-order there. This attribute is
    /// required.
    /// </summary>
    [JsonPropertyName("available")]
    public required bool Available { get; set; }

    /// <summary>
    /// The date to release the app in the territory. A pre-order needs one at least 2 days ahead,
    /// and at most 180 days. When the app is already out in another territory, that is 365 days.
    /// </summary>
    [JsonPropertyName("releaseDate")]
    public DateOnly? ReleaseDate { get; set; }

    /// <summary>
    /// Whether people can order the app in the territory before it is released there. Set
    /// <see cref="Available"/> to <c>true</c> and give a <see cref="ReleaseDate"/> as well. You
    /// can't turn this on where the app has been released before.
    /// </summary>
    [JsonPropertyName("preOrderEnabled")]
    public bool? PreOrderEnabled { get; set; }
}
