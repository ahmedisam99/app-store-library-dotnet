using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The specifications one placement group accepts.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryrefdatum/attributes-data.dictionary/placementtypes-data.dictionary/specmappings-data.dictionary"/>
public sealed class AppAssetLibraryRefDatumAttributesPlacementTypesSpecMappings
{
    /// <summary>
    /// The ID of the placement group.
    /// </summary>
    [JsonPropertyName("placementGroupId")]
    public string? PlacementGroupId { get; set; }

    /// <summary>
    /// The IDs of the specifications the group accepts. Look each up in
    /// <see cref="AppAssetLibraryRefDatumAttributes.ImageSpecs"/> or
    /// <see cref="AppAssetLibraryRefDatumAttributes.VideoSpecs"/>.
    /// </summary>
    [JsonPropertyName("specs")]
    public string[]? Specs { get; set; }
}
