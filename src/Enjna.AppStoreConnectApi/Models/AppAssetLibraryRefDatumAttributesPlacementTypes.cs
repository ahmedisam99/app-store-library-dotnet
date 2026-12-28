using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// What one placement type accepts.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryrefdatum/attributes-data.dictionary/placementtypes-data.dictionary"/>
public sealed class AppAssetLibraryRefDatumAttributesPlacementTypes
{
    /// <summary>
    /// The placement type.
    /// </summary>
    [JsonPropertyName("placementTypeId")]
    public AppAssetLibraryPlacementType? PlacementTypeId { get; set; }

    /// <summary>
    /// The categories of asset the type accepts. Apple refuses a placement of any other.
    /// </summary>
    [JsonPropertyName("acceptsAssetCategories")]
    public AppAssetLibraryAssetCategory[]? AcceptsAssetCategories { get; set; }

    /// <summary>
    /// The placement groups of the type, and the specifications each one accepts.
    /// </summary>
    [JsonPropertyName("specMappings")]
    public AppAssetLibraryRefDatumAttributesPlacementTypesSpecMappings[]? SpecMappings { get; set; }
}
