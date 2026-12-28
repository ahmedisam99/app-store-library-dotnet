using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that places a library image or video on an App Store surface.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryplacementcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppAssetLibraryPlacementCreateRequestDataAttributes
{
    /// <summary>
    /// Where on the surface the asset appears. This attribute is required.
    /// </summary>
    [JsonPropertyName("placementType")]
    public required AppAssetLibraryPlacementType PlacementType { get; set; }

    /// <summary>
    /// The ID of the device family the placement is for, such as
    /// <c>IPHONE_DYNAMIC_ISLAND_LARGE_PROFILE</c>. Read the IDs from
    /// <see cref="AppAssetLibraryRefDatumAttributesPlacementTypes.SpecMappings"/> rather than
    /// hard-coding them, since Apple adds one with each new device family.
    /// </summary>
    [JsonPropertyName("placementGroup")]
    public string? PlacementGroup { get; set; }
}
