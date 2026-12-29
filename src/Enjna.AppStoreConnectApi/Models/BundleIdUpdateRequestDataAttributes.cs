using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that renames a bundle ID.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/bundleidupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class BundleIdUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The new name of the bundle ID in your developer account. This attribute is required.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get => Get<string>()!; set => Set(value); }
}
