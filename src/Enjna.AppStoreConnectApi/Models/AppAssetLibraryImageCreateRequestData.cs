using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that reserves an App Asset Library Images resource before
/// you upload the image file.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryimagecreaterequest/data-data.dictionary"/>
public sealed class AppAssetLibraryImageCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appAssetLibraryImages</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appAssetLibraryImages";

    /// <summary>
    /// The attributes that describe the image. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppAssetLibraryImageCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppAssetLibraryImageCreateRequestDataRelationships Relationships { get; set; }
}
