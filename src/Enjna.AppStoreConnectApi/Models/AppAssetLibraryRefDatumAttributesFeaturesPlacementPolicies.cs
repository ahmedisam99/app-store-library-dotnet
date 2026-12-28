using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The limits of one placement type within an App Store feature.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryrefdatum/attributes-data.dictionary/features-data.dictionary/placementpolicies-data.dictionary"/>
public sealed class AppAssetLibraryRefDatumAttributesFeaturesPlacementPolicies
{
    /// <summary>
    /// The placement type.
    /// </summary>
    [JsonPropertyName("placementType")]
    public AppAssetLibraryPlacementType? PlacementType { get; set; }

    /// <summary>
    /// The most placements each group can hold. The limits differ between features.
    /// </summary>
    [JsonPropertyName("groupLimits")]
    public AppAssetLibraryRefDatumAttributesFeaturesPlacementPoliciesGroupLimits[]? GroupLimits { get; set; }
}
