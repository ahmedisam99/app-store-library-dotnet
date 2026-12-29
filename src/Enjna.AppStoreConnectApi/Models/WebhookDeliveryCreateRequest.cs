using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to send a webhook delivery again.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/webhookdeliverycreaterequest"/>
public sealed class WebhookDeliveryCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required WebhookDeliveryCreateRequestData Data { get; set; }
}
