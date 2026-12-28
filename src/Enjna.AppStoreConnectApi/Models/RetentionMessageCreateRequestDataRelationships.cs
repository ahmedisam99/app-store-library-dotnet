using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a retention message.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/retentionmessagecreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class RetentionMessageCreateRequestDataRelationships
{
    /// <summary>
    /// The app the message belongs to, of type <c>apps</c>. An app can have up to 10 retention
    /// messages. This relationship is required.
    /// </summary>
    [JsonPropertyName("app")]
    public required RelationshipDeclaration App { get; set; }
}
