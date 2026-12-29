using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a default App Clip experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipdefaultexperiencecreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppClipDefaultExperienceCreateRequestDataRelationships
{
    /// <summary>
    /// The App Clip to create the experience for, of type <c>appClips</c>. This relationship is
    /// required.
    /// </summary>
    [JsonPropertyName("appClip")]
    public required RelationshipDeclaration AppClip { get; set; }

    /// <summary>
    /// The App Store version to release the experience with, of type <c>appStoreVersions</c>.
    /// Without one, nobody sees the experience. You can attach it later with
    /// <see cref="AppStoreConnectAPIClient.ReplaceAppClipDefaultExperienceForAppStoreVersionAsync"/>.
    /// </summary>
    [JsonPropertyName("releaseWithAppStoreVersion")]
    public RelationshipDeclaration? ReleaseWithAppStoreVersion { get; set; }

    /// <summary>
    /// Another default experience to take the metadata from, of type
    /// <c>appClipDefaultExperiences</c>, such as the one that is live. Apple doesn't say which
    /// metadata that is, so read the localizations and the header images of the new experience
    /// before you add any.
    /// </summary>
    [JsonPropertyName("appClipDefaultExperienceTemplate")]
    public RelationshipDeclaration? AppClipDefaultExperienceTemplate { get; set; }
}
