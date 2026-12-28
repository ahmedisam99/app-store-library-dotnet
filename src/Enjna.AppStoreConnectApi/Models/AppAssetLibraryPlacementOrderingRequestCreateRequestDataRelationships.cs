using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that sets the order of the placements in one group.
/// </summary>
/// <remarks>
/// Set exactly one of the localizations. In-app events and retention messages have no order to set.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryplacementorderingrequestcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppAssetLibraryPlacementOrderingRequestCreateRequestDataRelationships
{
    /// <summary>
    /// The placements, of type <c>appAssetLibraryPlacements</c>, in the order to show them. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("orderedPlacements")]
    public required RelationshipDeclarationList OrderedPlacements { get; set; }

    /// <summary>
    /// The App Store version localization whose placements to order, of type
    /// <c>appStoreVersionLocalizations</c>.
    /// </summary>
    [JsonPropertyName("appStoreVersionLocalization")]
    public RelationshipDeclaration? AppStoreVersionLocalization { get; set; }

    /// <summary>
    /// The custom product page localization whose placements to order, of type
    /// <c>appCustomProductPageLocalizations</c>.
    /// </summary>
    [JsonPropertyName("appCustomProductPageLocalization")]
    public RelationshipDeclaration? AppCustomProductPageLocalization { get; set; }

    /// <summary>
    /// The product page optimization treatment localization whose placements to order, of type
    /// <c>appStoreVersionExperimentTreatmentLocalizations</c>.
    /// </summary>
    [JsonPropertyName("appStoreVersionExperimentTreatmentLocalization")]
    public RelationshipDeclaration? AppStoreVersionExperimentTreatmentLocalization { get; set; }
}
