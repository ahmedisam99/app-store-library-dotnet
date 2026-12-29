using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The place of an advanced App Clip experience on Apple Maps.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperience/attributes-data.dictionary/place-data.dictionary"/>
public sealed class AppClipAdvancedExperienceAttributesPlace
{
    /// <summary>
    /// The ID of the place in Apple Maps.
    /// </summary>
    [JsonPropertyName("placeId")]
    public string? PlaceId { get; set; }

    /// <summary>
    /// The names of the place.
    /// </summary>
    [JsonPropertyName("names")]
    public string[]? Names { get; set; }

    /// <summary>
    /// The address of the place.
    /// </summary>
    [JsonPropertyName("mainAddress")]
    public AppClipAdvancedExperienceAttributesPlaceMainAddress? MainAddress { get; set; }

    /// <summary>
    /// The coordinates of the place.
    /// </summary>
    [JsonPropertyName("displayPoint")]
    public AppClipAdvancedExperienceAttributesPlaceDisplayPoint? DisplayPoint { get; set; }

    /// <summary>
    /// What the App Clip offers there, which Apple Maps shows on the button of the place.
    /// </summary>
    [JsonPropertyName("mapAction")]
    public AppClipAdvancedExperiencePlaceMapAction? MapAction { get; set; }

    /// <summary>
    /// How your app relates to the place, which decides whether Apple Maps shows the App Clip
    /// there.
    /// </summary>
    [JsonPropertyName("relationship")]
    public AppClipAdvancedExperiencePlaceRelationship? Relationship { get; set; }

    /// <summary>
    /// The phone number of the place.
    /// </summary>
    [JsonPropertyName("phoneNumber")]
    public AppClipAdvancedExperienceAttributesPlacePhoneNumber? PhoneNumber { get; set; }

    /// <summary>
    /// The website of the place.
    /// </summary>
    [JsonPropertyName("homePage")]
    public string? HomePage { get; set; }

    /// <summary>
    /// The categories of the place in Apple Maps. Apple doesn't list them.
    /// </summary>
    [JsonPropertyName("categories")]
    public string[]? Categories { get; set; }
}
