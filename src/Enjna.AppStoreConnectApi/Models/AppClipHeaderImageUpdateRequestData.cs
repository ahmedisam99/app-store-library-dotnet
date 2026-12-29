using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that commits the header image of a default App Clip
/// experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipheaderimageupdaterequest/data-data.dictionary"/>
public sealed class AppClipHeaderImageUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appClipHeaderImages</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appClipHeaderImages";

    /// <summary>
    /// The opaque resource ID of the header image to commit. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The upload result to record. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppClipHeaderImageUpdateRequestDataAttributes Attributes { get; set; }
}
