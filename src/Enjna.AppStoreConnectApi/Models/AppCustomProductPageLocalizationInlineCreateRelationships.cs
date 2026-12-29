using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of a localization that you create together with a custom product page.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appcustomproductpagelocalizationinlinecreate/relationships-data.dictionary"/>
public sealed class AppCustomProductPageLocalizationInlineCreateRelationships
{
    /// <summary>
    /// The version the localization belongs to, of type <c>appCustomProductPageVersions</c>. The
    /// version already names its localizations, and Apple's example leaves this out.
    /// </summary>
    [JsonPropertyName("appCustomProductPageVersion")]
    public RelationshipDeclaration? AppCustomProductPageVersion { get; set; }

    /// <summary>
    /// The App Asset Library placements to show in the localization, of type
    /// <c>appAssetLibraryPlacements</c>.
    /// </summary>
    [JsonPropertyName("placements")]
    public RelationshipDeclarationList? Placements { get; set; }
}
