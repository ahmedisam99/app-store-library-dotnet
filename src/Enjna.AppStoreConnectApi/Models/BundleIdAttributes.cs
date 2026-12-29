using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Bundle IDs resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/bundleid/attributes-data.dictionary"/>
public sealed class BundleIdAttributes
{
    /// <summary>
    /// The name of the bundle ID in your developer account.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The platform the bundle ID is for. Apple has been seen sending <c>SERVICES</c> too, which
    /// its reference doesn't have, and which reads as <see cref="BundleIdPlatform._Unmapped"/>.
    /// </summary>
    [JsonPropertyName("platform")]
    public BundleIdPlatform? Platform { get; set; }

    /// <summary>
    /// The identifier itself, such as <c>com.example.trails</c>. One that ends in an asterisk is a
    /// wildcard, for a set of apps.
    /// </summary>
    [JsonPropertyName("identifier")]
    public string? Identifier { get; set; }

    /// <summary>
    /// The prefix that comes before the identifier in the App ID of a provisioning profile. It is
    /// usually your team ID.
    /// </summary>
    [JsonPropertyName("seedId")]
    public string? SeedId { get; set; }
}
