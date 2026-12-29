using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The address of the place of an advanced App Clip experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperiencecreaterequest/data-data.dictionary/attributes-data.dictionary/place-data.dictionary/mainaddress-data.dictionary"/>
public sealed class AppClipAdvancedExperienceCreateRequestDataAttributesPlaceMainAddress
{
    /// <summary>
    /// The whole address as one text.
    /// </summary>
    [JsonPropertyName("fullAddress")]
    public string? FullAddress { get; set; }

    /// <summary>
    /// The address in parts.
    /// </summary>
    [JsonPropertyName("structuredAddress")]
    public AppClipAdvancedExperienceCreateRequestDataAttributesPlaceMainAddressStructuredAddress? StructuredAddress { get; set; }
}
