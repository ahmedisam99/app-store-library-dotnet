using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a draft of an accessibility declaration.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/accessibilitydeclarationcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AccessibilityDeclarationCreateRequestDataRelationships
{
    /// <summary>
    /// The app the declaration is about, of type <c>apps</c>. This relationship is required.
    /// </summary>
    [JsonPropertyName("app")]
    public required RelationshipDeclaration App { get; set; }
}
