using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to change an App Asset Library Videos resource, or to commit its
/// upload.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryvideoupdaterequest"/>
public sealed class AppAssetLibraryVideoUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppAssetLibraryVideoUpdateRequestData Data { get; set; }
}
