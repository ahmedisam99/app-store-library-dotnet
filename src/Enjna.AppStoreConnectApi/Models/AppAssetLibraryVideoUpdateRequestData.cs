using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes an App Asset Library Videos resource or
/// commits its upload.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryvideoupdaterequest/data-data.dictionary"/>
public sealed class AppAssetLibraryVideoUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appAssetLibraryVideos</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appAssetLibraryVideos";

    /// <summary>
    /// The opaque resource ID of the video to update. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change.
    /// </summary>
    [JsonPropertyName("attributes")]
    public AppAssetLibraryVideoUpdateRequestDataAttributes? Attributes { get; set; }
}
