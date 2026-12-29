using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to commit the image of an advanced App Clip experience once you finish
/// uploading the file.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperienceimageupdaterequest"/>
public sealed class AppClipAdvancedExperienceImageUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppClipAdvancedExperienceImageUpdateRequestData Data { get; set; }
}
