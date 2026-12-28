using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to reserve an App Asset Library Videos resource before you upload the
/// video file.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryvideocreaterequest"/>
public sealed class AppAssetLibraryVideoCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppAssetLibraryVideoCreateRequestData Data { get; set; }
}
