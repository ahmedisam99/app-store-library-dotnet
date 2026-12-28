using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that places a library image or video on an App Store
/// surface.
/// </summary>
/// <remarks>
/// Set exactly one of <see cref="Image"/> and <see cref="Video"/>, and exactly one of the others,
/// which are the surfaces. The surface has to be editable: Apple refuses a placement on one that is
/// already approved. For a retention message, Apple's guide instead passes the placement to the
/// version when it creates the version, and doesn't say what the placement itself names.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryplacementcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppAssetLibraryPlacementCreateRequestDataRelationships
{
    /// <summary>
    /// The image to show, of type <c>appAssetLibraryImages</c>.
    /// </summary>
    [JsonPropertyName("image")]
    public RelationshipDeclaration? Image { get; set; }

    /// <summary>
    /// The video to show, of type <c>appAssetLibraryVideos</c>.
    /// </summary>
    [JsonPropertyName("video")]
    public RelationshipDeclaration? Video { get; set; }

    /// <summary>
    /// The App Store version localization to show the asset on, of type
    /// <c>appStoreVersionLocalizations</c>.
    /// </summary>
    [JsonPropertyName("appStoreVersionLocalization")]
    public RelationshipDeclaration? AppStoreVersionLocalization { get; set; }

    /// <summary>
    /// The custom product page localization to show the asset on, of type
    /// <c>appCustomProductPageLocalizations</c>.
    /// </summary>
    [JsonPropertyName("appCustomProductPageLocalization")]
    public RelationshipDeclaration? AppCustomProductPageLocalization { get; set; }

    /// <summary>
    /// The product page optimization treatment localization to show the asset on, of type
    /// <c>appStoreVersionExperimentTreatmentLocalizations</c>.
    /// </summary>
    [JsonPropertyName("appStoreVersionExperimentTreatmentLocalization")]
    public RelationshipDeclaration? AppStoreVersionExperimentTreatmentLocalization { get; set; }

    /// <summary>
    /// The in-app event localization to show the asset on, of type <c>appEventLocalizations</c>.
    /// </summary>
    [JsonPropertyName("appEventLocalization")]
    public RelationshipDeclaration? AppEventLocalization { get; set; }

    /// <summary>
    /// The retention message version to show the image with, of type
    /// <c>retentionMessageVersions</c>. It takes an image, not a video.
    /// </summary>
    [JsonPropertyName("retentionMessageVersion")]
    public RelationshipDeclaration? RetentionMessageVersion { get; set; }
}
