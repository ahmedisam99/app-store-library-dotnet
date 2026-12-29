using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that registers a bundle ID.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/bundleidcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class BundleIdCreateRequestDataAttributes
{
    /// <summary>
    /// The name of the bundle ID in your developer account. This attribute is required.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// The platform the bundle ID is for: <see cref="BundleIdPlatform.Ios"/> or
    /// <see cref="BundleIdPlatform.MacOs"/>. Apple's reference also has
    /// <see cref="BundleIdPlatform.Universal"/>, but the API is reported to refuse it. The response
    /// can say it all the same. This attribute is required.
    /// </summary>
    [JsonPropertyName("platform")]
    public required BundleIdPlatform Platform { get; set; }

    /// <summary>
    /// The identifier, such as <c>com.example.trails</c>. It can have letters, digits, hyphens and
    /// periods, and an asterisk at the end makes it a wildcard, for a set of apps. You can't change
    /// it later. This attribute is required.
    /// </summary>
    [JsonPropertyName("identifier")]
    public required string Identifier { get; set; }

    /// <summary>
    /// The prefix that comes before the identifier in the App ID of a provisioning profile. Apple
    /// doesn't say when you need it.
    /// </summary>
    [JsonPropertyName("seedId")]
    public string? SeedId { get; set; }
}
