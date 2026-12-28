using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that reserves an App Asset Library Videos resource before
/// you upload the video file.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryvideocreaterequest/data-data.dictionary"/>
public sealed class AppAssetLibraryVideoCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appAssetLibraryVideos</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appAssetLibraryVideos";

    /// <summary>
    /// The attributes that describe the video. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppAssetLibraryVideoCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppAssetLibraryVideoCreateRequestDataRelationships Relationships { get; set; }
}
