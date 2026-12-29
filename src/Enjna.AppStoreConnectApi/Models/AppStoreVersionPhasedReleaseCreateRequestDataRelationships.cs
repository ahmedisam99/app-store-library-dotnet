using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates an App Store version phased release.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionphasedreleasecreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppStoreVersionPhasedReleaseCreateRequestDataRelationships
{
    /// <summary>
    /// The App Store version to release in phases, of type <c>appStoreVersions</c>. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("appStoreVersion")]
    public required RelationshipDeclaration AppStoreVersion { get; set; }
}
