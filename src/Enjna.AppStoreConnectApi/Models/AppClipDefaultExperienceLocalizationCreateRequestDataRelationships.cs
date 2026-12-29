using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that adds a language to a default App Clip experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipdefaultexperiencelocalizationcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppClipDefaultExperienceLocalizationCreateRequestDataRelationships
{
    /// <summary>
    /// The experience to add the language to, of type <c>appClipDefaultExperiences</c>. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("appClipDefaultExperience")]
    public required RelationshipDeclaration AppClipDefaultExperience { get; set; }
}
