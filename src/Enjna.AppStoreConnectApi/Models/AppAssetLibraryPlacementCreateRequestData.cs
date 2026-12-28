using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that places a library image or video on an App Store
/// surface.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryplacementcreaterequest/data-data.dictionary"/>
public sealed class AppAssetLibraryPlacementCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appAssetLibraryPlacements</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appAssetLibraryPlacements";

    /// <summary>
    /// The attributes that describe the placement. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppAssetLibraryPlacementCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppAssetLibraryPlacementCreateRequestDataRelationships Relationships { get; set; }
}
