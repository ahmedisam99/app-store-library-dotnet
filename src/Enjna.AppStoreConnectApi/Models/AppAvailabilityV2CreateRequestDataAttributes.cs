using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that sets where an app is available.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appavailabilityv2createrequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppAvailabilityV2CreateRequestDataAttributes
{
    /// <summary>
    /// Whether the app becomes available by itself in the territories that Apple adds to the App
    /// Store later. The API can't change it afterwards, only the App Store Connect website can.
    /// This attribute is required.
    /// </summary>
    [JsonPropertyName("availableInNewTerritories")]
    public required bool AvailableInNewTerritories { get; set; }
}
