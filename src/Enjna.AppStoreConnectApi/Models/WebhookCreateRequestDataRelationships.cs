using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a webhook.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/webhookcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class WebhookCreateRequestDataRelationships
{
    /// <summary>
    /// The app to receive events of, of type <c>apps</c>. You can't change it later. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("app")]
    public required RelationshipDeclaration App { get; set; }
}
