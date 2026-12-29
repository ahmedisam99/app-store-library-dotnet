using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The place of an advanced App Clip experience on Apple Maps. Give the address or the coordinates.
/// </summary>
/// <remarks>
/// Apple Maps uses it only to find the place among the ones it has, and ignores it when it finds
/// none. Even with a match, Apple doesn't promise that the App Clip appears in Maps.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperienceupdaterequest/data-data.dictionary/attributes-data.dictionary/place-data.dictionary"/>
public sealed class AppClipAdvancedExperienceUpdateRequestDataAttributesPlace
{
    /// <summary>
    /// The ID of the place in Apple Maps. Set it when you have one from an earlier experience,
    /// instead of having the place looked up again.
    /// </summary>
    [JsonPropertyName("placeId")]
    public string? PlaceId { get; set; }

    /// <summary>
    /// The names of the place.
    /// </summary>
    [JsonPropertyName("names")]
    public string[]? Names { get; set; }

    /// <summary>
    /// The address of the place. Apple requires it when there are no coordinates in
    /// <see cref="DisplayPoint"/>.
    /// </summary>
    [JsonPropertyName("mainAddress")]
    public AppClipAdvancedExperienceUpdateRequestDataAttributesPlaceMainAddress? MainAddress { get; set; }

    /// <summary>
    /// The coordinates of the place.
    /// </summary>
    [JsonPropertyName("displayPoint")]
    public AppClipAdvancedExperienceUpdateRequestDataAttributesPlaceDisplayPoint? DisplayPoint { get; set; }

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
    public AppClipAdvancedExperienceUpdateRequestDataAttributesPlacePhoneNumber? PhoneNumber { get; set; }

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
