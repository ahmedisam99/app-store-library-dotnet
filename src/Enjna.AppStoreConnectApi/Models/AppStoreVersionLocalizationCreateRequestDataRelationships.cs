using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates an App Store version localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionlocalizationcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppStoreVersionLocalizationCreateRequestDataRelationships
{
    /// <summary>
    /// The App Store version the localization belongs to, of type <c>appStoreVersions</c>. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("appStoreVersion")]
    public required RelationshipDeclaration AppStoreVersion { get; set; }

    /// <summary>
    /// The App Asset Library placements to show in the localization, of type
    /// <c>appAssetLibraryPlacements</c>.
    /// </summary>
    [JsonPropertyName("placements")]
    public RelationshipDeclarationList? Placements { get; set; }
}
