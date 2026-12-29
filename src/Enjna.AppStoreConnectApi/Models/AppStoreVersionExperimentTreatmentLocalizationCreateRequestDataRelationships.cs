using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that adds a language to a treatment.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionexperimenttreatmentlocalizationcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppStoreVersionExperimentTreatmentLocalizationCreateRequestDataRelationships
{
    /// <summary>
    /// The treatment to add the language to, of type <c>appStoreVersionExperimentTreatments</c>.
    /// This relationship is required.
    /// </summary>
    [JsonPropertyName("appStoreVersionExperimentTreatment")]
    public required RelationshipDeclaration AppStoreVersionExperimentTreatment { get; set; }

    /// <summary>
    /// The App Asset Library placements to show in the localization, of type
    /// <c>appAssetLibraryPlacements</c>.
    /// </summary>
    [JsonPropertyName("placements")]
    public RelationshipDeclarationList? Placements { get; set; }
}
