using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a macOS Versions resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cimacosversion/attributes-data.dictionary"/>
public sealed class CiMacOsVersionAttributes
{
    /// <summary>
    /// The version, such as <c>20G95</c>. In Apple's examples it is also the resource ID.
    /// </summary>
    [JsonPropertyName("version")]
    public string? Version { get; set; }

    /// <summary>
    /// The name to show, such as <c>macOS Big Sur 11.5.2 (20G95)</c>.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }
}
