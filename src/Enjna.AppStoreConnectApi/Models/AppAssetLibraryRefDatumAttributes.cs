using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an App Asset Library Reference Data resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryrefdatum/attributes-data.dictionary"/>
public sealed class AppAssetLibraryRefDatumAttributes
{
    /// <summary>
    /// What each App Store feature accepts. Apple returns fewer features than
    /// <see cref="Enums.AppAssetLibraryFeature"/> has, and one that is absent isn't available to
    /// your app.
    /// </summary>
    [JsonPropertyName("features")]
    public AppAssetLibraryRefDatumAttributesFeatures[]? Features { get; set; }

    /// <summary>
    /// Every placement group, with the platform and display class it is for.
    /// </summary>
    [JsonPropertyName("placementProfileGroups")]
    public AppAssetLibraryRefDatumAttributesPlacementProfileGroups[]? PlacementProfileGroups { get; set; }

    /// <summary>
    /// The image files the library accepts.
    /// </summary>
    [JsonPropertyName("imageSpecs")]
    public AppAssetLibraryRefDatumAttributesImageSpecs[]? ImageSpecs { get; set; }

    /// <summary>
    /// The video files the library accepts.
    /// </summary>
    [JsonPropertyName("videoSpecs")]
    public AppAssetLibraryRefDatumAttributesVideoSpecs[]? VideoSpecs { get; set; }

    /// <summary>
    /// The asset categories each placement type accepts, and the specifications each of its groups
    /// accepts.
    /// </summary>
    [JsonPropertyName("placementTypes")]
    public AppAssetLibraryRefDatumAttributesPlacementTypes[]? PlacementTypes { get; set; }

    /// <summary>
    /// The devices each display class covers.
    /// </summary>
    [JsonPropertyName("displayClasses")]
    public AppAssetLibraryRefDatumAttributesDisplayClasses[]? DisplayClasses { get; set; }
}
