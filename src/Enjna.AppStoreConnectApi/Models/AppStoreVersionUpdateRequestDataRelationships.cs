using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that changes an App Store version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionupdaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppStoreVersionUpdateRequestDataRelationships
{
    /// <summary>
    /// The build to attach to the version, of type <c>builds</c>. To remove the one it has, use
    /// <see cref="AppStoreConnectAPIClient.ReplaceBuildForAppStoreVersionAsync"/>.
    /// </summary>
    [JsonPropertyName("build")]
    public RelationshipDeclaration? Build { get; set; }

    /// <summary>
    /// The default App Clip experience to release with the version, of type
    /// <c>appClipDefaultExperiences</c>.
    /// </summary>
    [JsonPropertyName("appClipDefaultExperience")]
    public RelationshipDeclaration? AppClipDefaultExperience { get; set; }
}
