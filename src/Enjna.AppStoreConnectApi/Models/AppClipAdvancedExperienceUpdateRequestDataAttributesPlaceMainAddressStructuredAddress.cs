using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The parts of the address of the place of an advanced App Clip experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperienceupdaterequest/data-data.dictionary/attributes-data.dictionary/place-data.dictionary/mainaddress-data.dictionary/structuredaddress-data.dictionary"/>
public sealed class AppClipAdvancedExperienceUpdateRequestDataAttributesPlaceMainAddressStructuredAddress
{
    /// <summary>
    /// The street, with the building, house or suite.
    /// </summary>
    [JsonPropertyName("streetAddress")]
    public string[]? StreetAddress { get; set; }

    /// <summary>
    /// The floor in the building.
    /// </summary>
    [JsonPropertyName("floor")]
    public string? Floor { get; set; }

    /// <summary>
    /// The part of the city, such as a borough.
    /// </summary>
    [JsonPropertyName("neighborhood")]
    public string? Neighborhood { get; set; }

    /// <summary>
    /// The city or town.
    /// </summary>
    [JsonPropertyName("locality")]
    public string? Locality { get; set; }

    /// <summary>
    /// The state or province.
    /// </summary>
    [JsonPropertyName("stateProvince")]
    public string? StateProvince { get; set; }

    /// <summary>
    /// The postal code.
    /// </summary>
    [JsonPropertyName("postalCode")]
    public string? PostalCode { get; set; }

    /// <summary>
    /// The code of the country. Apple doesn't say in which form.
    /// </summary>
    [JsonPropertyName("countryCode")]
    public string? CountryCode { get; set; }
}
