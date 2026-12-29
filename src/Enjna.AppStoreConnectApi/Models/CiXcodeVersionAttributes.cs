using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an Xcode Versions resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cixcodeversion/attributes-data.dictionary"/>
public sealed class CiXcodeVersionAttributes
{
    /// <summary>
    /// The version, such as <c>Xcode12E507:stable</c>. In Apple's examples it is also the resource
    /// ID.
    /// </summary>
    [JsonPropertyName("version")]
    public string? Version { get; set; }

    /// <summary>
    /// The name to show, such as <c>Xcode 12.5.1 (12E507)</c>.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The devices that a test action can run on.
    /// </summary>
    [JsonPropertyName("testDestinations")]
    public CiXcodeVersionAttributesTestDestinations[]? TestDestinations { get; set; }
}
