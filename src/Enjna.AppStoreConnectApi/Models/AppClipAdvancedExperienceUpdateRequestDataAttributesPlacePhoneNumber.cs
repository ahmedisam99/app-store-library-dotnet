using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The phone number of the place of an advanced App Clip experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperienceupdaterequest/data-data.dictionary/attributes-data.dictionary/place-data.dictionary/phonenumber-data.dictionary"/>
public sealed class AppClipAdvancedExperienceUpdateRequestDataAttributesPlacePhoneNumber
{
    /// <summary>
    /// The phone number. This member is required.
    /// </summary>
    [JsonPropertyName("number")]
    public required string Number { get; set; }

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
