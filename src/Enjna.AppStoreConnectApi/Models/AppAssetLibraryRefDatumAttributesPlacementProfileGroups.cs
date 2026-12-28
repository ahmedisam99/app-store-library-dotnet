using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A placement group: the device family a placement is for.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryrefdatum/attributes-data.dictionary/placementprofilegroups-data.dictionary"/>
public sealed class AppAssetLibraryRefDatumAttributesPlacementProfileGroups
{
    /// <summary>
    /// The ID to send as the <c>placementGroup</c> of a placement, such as
    /// <c>IPHONE_DYNAMIC_ISLAND_LARGE_PROFILE</c>.
    /// </summary>
    [JsonPropertyName("placementProfileGroupId")]
    public string? PlacementProfileGroupId { get; set; }

    /// <summary>
    /// The App Store the group is for.
    /// </summary>
    [JsonPropertyName("platform")]
    public AppAssetLibraryPlacementPlatform? Platform { get; set; }

    /// <summary>
    /// The display class of the group.
    /// </summary>
    [JsonPropertyName("displayClassId")]
    public AppAssetLibraryDisplayClass? DisplayClassId { get; set; }
}
