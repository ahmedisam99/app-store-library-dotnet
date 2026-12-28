using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that reserves an App Asset Library Videos resource before
/// you upload the video file.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryvideocreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppAssetLibraryVideoCreateRequestDataRelationships
{
    /// <summary>
    /// The library the video belongs to, of type <c>appAssetLibraries</c>. This relationship is
    /// required.
    /// </summary>
    [JsonPropertyName("assetLibrary")]
    public required RelationshipDeclaration AssetLibrary { get; set; }

    /// <summary>
    /// The placements that show the video, of type <c>appAssetLibraryPlacements</c>.
    /// </summary>
    [JsonPropertyName("placements")]
    public RelationshipDeclarationList? Placements { get; set; }
}
