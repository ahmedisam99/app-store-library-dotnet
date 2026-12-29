using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to commit a file of a build upload.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/builduploadfileupdaterequest"/>
public sealed class BuildUploadFileUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required BuildUploadFileUpdateRequestData Data { get; set; }
}
