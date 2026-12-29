using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that adds a language to a custom product page version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appcustomproductpagelocalizationcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppCustomProductPageLocalizationCreateRequestDataRelationships
{
    /// <summary>
    /// The version to add the language to, of type <c>appCustomProductPageVersions</c>. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("appCustomProductPageVersion")]
    public required RelationshipDeclaration AppCustomProductPageVersion { get; set; }

    /// <summary>
    /// The App Asset Library placements to show in the localization, of type
    /// <c>appAssetLibraryPlacements</c>.
    /// </summary>
    [JsonPropertyName("placements")]
    public RelationshipDeclarationList? Placements { get; set; }
}
