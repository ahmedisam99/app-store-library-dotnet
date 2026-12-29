using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Webhook Deliveries resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/webhookdelivery/attributes-data.dictionary"/>
public sealed class WebhookDeliveryAttributes
{
    /// <summary>
    /// Whether your server accepted the call.
    /// </summary>
    [JsonPropertyName("deliveryState")]
    public WebhookDeliveryState? DeliveryState { get; set; }

    /// <summary>
    /// Whether this sends an earlier delivery again.
    /// </summary>
    [JsonPropertyName("redelivery")]
    public bool? Redelivery { get; set; }

    /// <summary>
    /// Why the delivery failed.
    /// </summary>
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// What App Store Connect called.
    /// </summary>
    [JsonPropertyName("request")]
    public WebhookDeliveryAttributesRequest? Request { get; set; }

    /// <summary>
    /// What your server answered.
    /// </summary>
    [JsonPropertyName("response")]
    public WebhookDeliveryAttributesResponse? Response { get; set; }

    /// <summary>
    /// When the delivery was created.
    /// </summary>
    [JsonPropertyName("createdDate")]
    public DateTimeOffset? CreatedDate { get; set; }

    /// <summary>
    /// When App Store Connect called your server.
    /// </summary>
    [JsonPropertyName("sentDate")]
    public DateTimeOffset? SentDate { get; set; }
}
