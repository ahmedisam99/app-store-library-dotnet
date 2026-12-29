using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that sends a webhook delivery again.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/webhookdeliverycreaterequest/data-data.dictionary"/>
public sealed class WebhookDeliveryCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>webhookDeliveries</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "webhookDeliveries";

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required WebhookDeliveryCreateRequestDataRelationships Relationships { get; set; }
}
