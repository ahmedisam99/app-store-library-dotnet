using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// What one App Store feature accepts.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryrefdatum/attributes-data.dictionary/features-data.dictionary"/>
public sealed class AppAssetLibraryRefDatumAttributesFeatures
{
    /// <summary>
    /// The feature.
    /// </summary>
    [JsonPropertyName("featureId")]
    public AppAssetLibraryFeature? FeatureId { get; set; }

    /// <summary>
    /// The placement types the feature supports, and their limits.
    /// </summary>
    [JsonPropertyName("placementPolicies")]
    public AppAssetLibraryRefDatumAttributesFeaturesPlacementPolicies[]? PlacementPolicies { get; set; }
}
