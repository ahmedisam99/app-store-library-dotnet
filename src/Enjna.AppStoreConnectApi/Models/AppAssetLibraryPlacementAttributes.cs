using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an App Asset Library Placements resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryplacement/attributes"/>
public sealed class AppAssetLibraryPlacementAttributes
{
    /// <summary>
    /// Whether the placement shows an image or a video, which is also the name of the relationship
    /// that points at it.
    /// </summary>
    [JsonPropertyName("mediaType")]
    public AppAssetLibraryMediaType? MediaType { get; set; }

    /// <summary>
    /// Where on the surface the asset appears.
    /// </summary>
    [JsonPropertyName("placementType")]
    public AppAssetLibraryPlacementType? PlacementType { get; set; }

    /// <summary>
    /// The ID of the device family the placement is for, such as
    /// <c>IPHONE_DYNAMIC_ISLAND_LARGE_PROFILE</c>.
    /// </summary>
    [JsonPropertyName("placementGroup")]
    public string? PlacementGroup { get; set; }

    /// <summary>
    /// When you created the placement.
    /// </summary>
    [JsonPropertyName("createdDate")]
    public DateTimeOffset? CreatedDate { get; set; }

    /// <summary>
    /// When the placement last changed.
    /// </summary>
    [JsonPropertyName("lastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; set; }

    /// <summary>
    /// Whether the asset is processed, and then the review state of the surface.
    /// </summary>
    [JsonPropertyName("state")]
    public AppAssetLibraryPlacementState? State { get; set; }

    /// <summary>
    /// More about the current state, such as validation errors.
    /// </summary>
    [JsonPropertyName("stateDetails")]
    public StateDetail[]? StateDetails { get; set; }
}
