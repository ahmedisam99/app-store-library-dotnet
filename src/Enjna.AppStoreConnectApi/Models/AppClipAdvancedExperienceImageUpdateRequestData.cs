using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that commits the image of an advanced App Clip experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperienceimageupdaterequest/data-data.dictionary"/>
public sealed class AppClipAdvancedExperienceImageUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appClipAdvancedExperienceImages</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appClipAdvancedExperienceImages";

    /// <summary>
    /// The opaque resource ID of the image to commit. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The upload result to record. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppClipAdvancedExperienceImageUpdateRequestDataAttributes Attributes { get; set; }
}
