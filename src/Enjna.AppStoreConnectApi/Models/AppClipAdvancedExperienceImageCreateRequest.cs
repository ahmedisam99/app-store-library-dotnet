using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to reserve the image of an advanced App Clip experience before you
/// upload the file.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperienceimagecreaterequest"/>
public sealed class AppClipAdvancedExperienceImageCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppClipAdvancedExperienceImageCreateRequestData Data { get; set; }
}
