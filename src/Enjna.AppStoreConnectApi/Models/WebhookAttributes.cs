using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Webhooks resource. The secret isn't one of them, so you can't
/// read it back.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/webhook/attributes-data.dictionary"/>
public sealed class WebhookAttributes
{
    /// <summary>
    /// Your own name for the webhook.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The URL that App Store Connect calls.
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>
    /// Whether App Store Connect calls the URL.
    /// </summary>
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; set; }

    /// <summary>
    /// The events that App Store Connect calls the URL for.
    /// </summary>
    [JsonPropertyName("eventTypes")]
    public WebhookEventType[]? EventTypes { get; set; }
}
