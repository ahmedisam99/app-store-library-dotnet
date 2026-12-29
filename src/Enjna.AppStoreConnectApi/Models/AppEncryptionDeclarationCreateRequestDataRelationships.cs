using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that declares the encryption in an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appencryptiondeclarationcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppEncryptionDeclarationCreateRequestDataRelationships
{
    /// <summary>
    /// The app the declaration is for, of type <c>apps</c>. This relationship is required.
    /// </summary>
    /// <remarks>
    /// Apple marks this relationship as deprecated, but still requires it and names nothing to use
    /// instead. So set it.
    /// </remarks>
    [JsonPropertyName("app")]
    public required RelationshipDeclaration App { get; set; }
}
