using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that applies a treatment to an App Store version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionpromotioncreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppStoreVersionPromotionCreateRequestDataRelationships
{
    /// <summary>
    /// The App Store version to apply the treatment to, of type <c>appStoreVersions</c>. It has to
    /// be ready for distribution, which changes the product page that people see now, or still
    /// being prepared. This relationship is required.
    /// </summary>
    [JsonPropertyName("appStoreVersion")]
    public required RelationshipDeclaration AppStoreVersion { get; set; }

    /// <summary>
    /// The treatment to apply, of type <c>appStoreVersionExperimentTreatments</c>. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("appStoreVersionExperimentTreatment")]
    public required RelationshipDeclaration AppStoreVersionExperimentTreatment { get; set; }
}
