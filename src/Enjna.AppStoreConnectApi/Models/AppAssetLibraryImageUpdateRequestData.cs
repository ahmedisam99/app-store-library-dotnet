using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes an App Asset Library Images resource or
/// commits its upload.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryimageupdaterequest/data-data.dictionary"/>
public sealed class AppAssetLibraryImageUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appAssetLibraryImages</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appAssetLibraryImages";

    /// <summary>
    /// The opaque resource ID of the image to update. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change.
    /// </summary>
    [JsonPropertyName("attributes")]
    public AppAssetLibraryImageUpdateRequestDataAttributes? Attributes { get; set; }
}
