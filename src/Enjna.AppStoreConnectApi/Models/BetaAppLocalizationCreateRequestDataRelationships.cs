using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that adds a language to what testers read about an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaapplocalizationcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class BetaAppLocalizationCreateRequestDataRelationships
{
    /// <summary>
    /// The app to write the text for, of type <c>apps</c>. This relationship is required.
    /// </summary>
    [JsonPropertyName("app")]
    public required RelationshipDeclaration App { get; set; }
}
