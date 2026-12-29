using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Territory Age Ratings resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/territoryagerating/attributes-data.dictionary"/>
public sealed class TerritoryAgeRatingAttributes
{
    /// <summary>
    /// The rating that the App Store shows in the territory.
    /// </summary>
    [JsonPropertyName("appStoreAgeRating")]
    public AppStoreAgeRating? AppStoreAgeRating { get; set; }
}
