using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that adds a language to an in-app event.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appeventlocalizationcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppEventLocalizationCreateRequestDataRelationships
{
    /// <summary>
    /// The event to add the language to, of type <c>appEvents</c>. This relationship is required.
    /// </summary>
    [JsonPropertyName("appEvent")]
    public required RelationshipDeclaration AppEvent { get; set; }

    /// <summary>
    /// The App Asset Library placements to show in the localization, of type
    /// <c>appAssetLibraryPlacements</c>.
    /// </summary>
    [JsonPropertyName("placements")]
    public RelationshipDeclarationList? Placements { get; set; }
}
