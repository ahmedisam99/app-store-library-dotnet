using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes an in-app event localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appeventlocalizationupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppEventLocalizationUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The name of the event on the App Store, up to 30 characters.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// What the card of the event says about it, up to 50 characters.
    /// </summary>
    [JsonPropertyName("shortDescription")]
    public string? ShortDescription { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// What the page of the event says about it, up to 120 characters.
    /// </summary>
    [JsonPropertyName("longDescription")]
    public string? LongDescription { get => Get<string?>(); set => Set(value); }
}
