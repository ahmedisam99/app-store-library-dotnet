using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates an in-app event.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appeventcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppEventCreateRequestDataRelationships
{
    /// <summary>
    /// The app to create the event for, of type <c>apps</c>. This relationship is required.
    /// </summary>
    [JsonPropertyName("app")]
    public required RelationshipDeclaration App { get; set; }
}
