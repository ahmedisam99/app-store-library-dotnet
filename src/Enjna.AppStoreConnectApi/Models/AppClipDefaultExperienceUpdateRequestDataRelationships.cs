using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that changes a default App Clip experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipdefaultexperienceupdaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppClipDefaultExperienceUpdateRequestDataRelationships
{
    /// <summary>
    /// The App Store version to release the experience with, of type <c>appStoreVersions</c>, in
    /// place of the one it has.
    /// </summary>
    [JsonPropertyName("releaseWithAppStoreVersion")]
    public RelationshipDeclaration? ReleaseWithAppStoreVersion { get; set; }
}
