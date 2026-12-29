using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that reserves the image of an advanced App Clip experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperienceimagecreaterequest/data-data.dictionary"/>
public sealed class AppClipAdvancedExperienceImageCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appClipAdvancedExperienceImages</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appClipAdvancedExperienceImages";

    /// <summary>
    /// The attributes that describe the image to reserve. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppClipAdvancedExperienceImageCreateRequestDataAttributes Attributes { get; set; }
}
