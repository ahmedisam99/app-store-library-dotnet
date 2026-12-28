using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that sets the order of the placements in one group.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryplacementorderingrequestcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppAssetLibraryPlacementOrderingRequestCreateRequestDataAttributes
{
    /// <summary>
    /// The ID of the device family whose placements to order, such as
    /// <c>IPHONE_DYNAMIC_ISLAND_LARGE_PROFILE</c>. This attribute is required.
    /// </summary>
    [JsonPropertyName("placementGroup")]
    public required string PlacementGroup { get; set; }
}
