using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to place a library image or video on an App Store surface.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryplacementcreaterequest"/>
public sealed class AppAssetLibraryPlacementCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppAssetLibraryPlacementCreateRequestData Data { get; set; }
}
