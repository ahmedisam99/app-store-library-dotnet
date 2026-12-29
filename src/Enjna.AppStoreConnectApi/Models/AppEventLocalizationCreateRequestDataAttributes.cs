using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that adds a language to an in-app event.
/// </summary>
/// <remarks>
/// App Review needs the name and both descriptions, so set them before you submit the event.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appeventlocalizationcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppEventLocalizationCreateRequestDataAttributes
{
    /// <summary>
    /// The locale to write the localization for, such as <c>en-US</c>. This attribute is required.
    /// </summary>
    [JsonPropertyName("locale")]
    public required string Locale { get; set; }

    /// <summary>
    /// The name of the event on the App Store, up to 30 characters.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// What the card of the event says about it, up to 50 characters.
    /// </summary>
    [JsonPropertyName("shortDescription")]
    public string? ShortDescription { get; set; }

    /// <summary>
    /// What the page of the event says about it, up to 120 characters.
    /// </summary>
    [JsonPropertyName("longDescription")]
    public string? LongDescription { get; set; }
}
