using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to reserve an App Asset Library Images resource before you upload the
/// image file.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryimagecreaterequest"/>
public sealed class AppAssetLibraryImageCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppAssetLibraryImageCreateRequestData Data { get; set; }
}
