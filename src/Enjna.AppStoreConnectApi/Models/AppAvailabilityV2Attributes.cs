using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an App Availabilities resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appavailabilityv2/attributes-data.dictionary"/>
public sealed class AppAvailabilityV2Attributes
{
    /// <summary>
    /// Whether the app becomes available by itself in the territories that Apple adds to the App
    /// Store later.
    /// </summary>
    [JsonPropertyName("availableInNewTerritories")]
    public bool? AvailableInNewTerritories { get; set; }
}
