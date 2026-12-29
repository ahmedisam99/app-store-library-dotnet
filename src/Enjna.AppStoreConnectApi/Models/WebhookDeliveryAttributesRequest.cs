using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// What App Store Connect called for a webhook delivery.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/webhookdelivery/attributes-data.dictionary/request-data.dictionary"/>
public sealed class WebhookDeliveryAttributesRequest
{
    /// <summary>
    /// The URL of the call.
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }
}
