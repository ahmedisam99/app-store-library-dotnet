using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that sets the order of the placements in one group.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryplacementorderingrequestcreaterequest/data-data.dictionary"/>
public sealed class AppAssetLibraryPlacementOrderingRequestCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appAssetLibraryPlacementOrderingRequests</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appAssetLibraryPlacementOrderingRequests";

    /// <summary>
    /// The attributes that describe the order. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppAssetLibraryPlacementOrderingRequestCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppAssetLibraryPlacementOrderingRequestCreateRequestDataRelationships Relationships { get; set; }
}
