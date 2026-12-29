using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Webhook Events resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/webhookevent/attributes-data.dictionary"/>
public sealed class WebhookEventAttributes
{
    /// <summary>
    /// What happened.
    /// </summary>
    [JsonPropertyName("eventType")]
    public WebhookEventType? EventType { get; set; }

    /// <summary>
    /// The body that App Store Connect sends to your server, as JSON.
    /// </summary>
    [JsonPropertyName("payload")]
    public string? Payload { get; set; }

    /// <summary>
    /// Whether this is a test that <see cref="AppStoreConnectAPIClient.CreateWebhookPingAsync"/>
    /// sent.
    /// </summary>
    [JsonPropertyName("ping")]
    public bool? Ping { get; set; }

    /// <summary>
    /// When the event happened.
    /// </summary>
    [JsonPropertyName("createdDate")]
    public DateTimeOffset? CreatedDate { get; set; }
}
