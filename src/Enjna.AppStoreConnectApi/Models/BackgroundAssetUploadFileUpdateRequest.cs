using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to commit a file of an asset pack version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/backgroundassetuploadfileupdaterequest"/>
public sealed class BackgroundAssetUploadFileUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required BackgroundAssetUploadFileUpdateRequestData Data { get; set; }
}
