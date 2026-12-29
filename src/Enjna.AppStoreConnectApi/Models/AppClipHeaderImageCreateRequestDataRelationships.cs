using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that reserves the header image of a default App Clip
/// experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipheaderimagecreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppClipHeaderImageCreateRequestDataRelationships
{
    /// <summary>
    /// The localization to show the image in, of type <c>appClipDefaultExperienceLocalizations</c>.
    /// This relationship is required.
    /// </summary>
    [JsonPropertyName("appClipDefaultExperienceLocalization")]
    public required RelationshipDeclaration AppClipDefaultExperienceLocalization { get; set; }
}
