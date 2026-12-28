using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that reserves an App Asset Library Images resource before
/// you upload the image file.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryimagecreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppAssetLibraryImageCreateRequestDataRelationships
{
    /// <summary>
    /// The library the image belongs to, of type <c>appAssetLibraries</c>. This relationship is
    /// required.
    /// </summary>
    [JsonPropertyName("assetLibrary")]
    public required RelationshipDeclaration AssetLibrary { get; set; }

    /// <summary>
    /// The placements that show the image, of type <c>appAssetLibraryPlacements</c>.
    /// </summary>
    [JsonPropertyName("placements")]
    public RelationshipDeclarationList? Placements { get; set; }
}
