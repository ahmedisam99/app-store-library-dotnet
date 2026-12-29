using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that tests a webhook.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/webhookpingcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class WebhookPingCreateRequestDataRelationships
{
    /// <summary>
    /// The webhook to test, of type <c>webhooks</c>. This relationship is required.
    /// </summary>
    [JsonPropertyName("webhook")]
    public required RelationshipDeclaration Webhook { get; set; }
}
