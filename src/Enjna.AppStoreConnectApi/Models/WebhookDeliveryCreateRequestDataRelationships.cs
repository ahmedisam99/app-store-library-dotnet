using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that sends a webhook delivery again.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/webhookdeliverycreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class WebhookDeliveryCreateRequestDataRelationships
{
    /// <summary>
    /// The delivery to send again, of type <c>webhookDeliveries</c>. This relationship is required.
    /// </summary>
    [JsonPropertyName("template")]
    public required RelationshipDeclaration Template { get; set; }
}
