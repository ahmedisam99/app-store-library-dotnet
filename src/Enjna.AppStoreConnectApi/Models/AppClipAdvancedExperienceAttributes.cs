using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an Advanced App Clip Experiences resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperience/attributes-data.dictionary"/>
public sealed class AppClipAdvancedExperienceAttributes
{
    /// <summary>
    /// The link that opens the App Clip with this card. It also covers every link that starts with
    /// it, unless another experience matches more of that link.
    /// </summary>
    [JsonPropertyName("link")]
    public string? Link { get; set; }

    /// <summary>
    /// The version of the experience. Apple describes it as the build version of the App Clip, but
    /// the API has been reported to answer with a much larger number, such as <c>1793204321770</c>.
    /// </summary>
    [JsonPropertyName("version")]
    public long? Version { get; set; }

    /// <summary>
    /// Whether people can open the App Clip through the experience.
    /// </summary>
    [JsonPropertyName("status")]
    public AppClipAdvancedExperienceStatus? Status { get; set; }

    /// <summary>
    /// The verb on the button of the App Clip card.
    /// </summary>
    [JsonPropertyName("action")]
    public AppClipAction? Action { get; set; }

    /// <summary>
    /// Whether the experience is for another business that your app serves.
    /// </summary>
    [JsonPropertyName("isPoweredBy")]
    public bool? IsPoweredBy { get; set; }

    /// <summary>
    /// The place of the experience on Apple Maps.
    /// </summary>
    [JsonPropertyName("place")]
    public AppClipAdvancedExperienceAttributesPlace? Place { get; set; }

    /// <summary>
    /// Whether Apple Maps found the place.
    /// </summary>
    [JsonPropertyName("placeStatus")]
    public AppClipAdvancedExperiencePlaceStatus? PlaceStatus { get; set; }

    /// <summary>
    /// The kind of business the experience is for.
    /// </summary>
    [JsonPropertyName("businessCategory")]
    public AppClipAdvancedExperienceBusinessCategory? BusinessCategory { get; set; }

    /// <summary>
    /// The language people see when the card isn't localized in theirs.
    /// </summary>
    [JsonPropertyName("defaultLanguage")]
    public AppClipAdvancedExperienceLanguage? DefaultLanguage { get; set; }
}
