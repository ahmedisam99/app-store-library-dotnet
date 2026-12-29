using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The phone number of the place of an advanced App Clip experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperience/attributes-data.dictionary/place-data.dictionary/phonenumber-data.dictionary"/>
public sealed class AppClipAdvancedExperienceAttributesPlacePhoneNumber
{
    /// <summary>
    /// The phone number.
    /// </summary>
    [JsonPropertyName("number")]
    public string? Number { get; set; }

    /// <summary>
    /// The kind of the phone number.
    /// </summary>
    [JsonPropertyName("type")]
    public AppClipAdvancedExperiencePlacePhoneNumberType? Type { get; set; }

    /// <summary>
    /// What the number is for, such as <c>Customer Service</c>.
    /// </summary>
    [JsonPropertyName("intent")]
    public string? Intent { get; set; }
}
