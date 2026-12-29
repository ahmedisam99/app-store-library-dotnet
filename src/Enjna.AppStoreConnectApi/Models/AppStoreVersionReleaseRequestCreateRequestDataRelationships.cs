using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that releases an approved App Store version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionreleaserequestcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppStoreVersionReleaseRequestCreateRequestDataRelationships
{
    /// <summary>
    /// The App Store version to release, of type <c>appStoreVersions</c>. This relationship is
    /// required.
    /// </summary>
    [JsonPropertyName("appStoreVersion")]
    public required RelationshipDeclaration AppStoreVersion { get; set; }
}
