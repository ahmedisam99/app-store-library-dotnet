using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates a webhook.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/webhookcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class WebhookCreateRequestDataAttributes
{
    /// <summary>
    /// Your own name for the webhook. This attribute is required.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// The URL on your server that App Store Connect calls. This attribute is required.
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url { get; set; }

    /// <summary>
    /// A string that is hard to guess, which proves to your server that a call comes from App Store
    /// Connect. This attribute is required.
    /// </summary>
    /// <remarks>
    /// <para>
    /// App Store Connect signs each call with it, and <see cref="WebhookNotification.Read"/> checks
    /// that signature on your server.
    /// </para>
    /// <para>
    /// Anyone who has the secret can send your server fake events. Keep it out of logs and source
    /// code, and keep your own copy, since the API never returns it.
    /// </para>
    /// </remarks>
    [JsonPropertyName("secret")]
    public required string Secret { get; set; }

    /// <summary>
    /// The events to call the URL for. This attribute is required.
    /// </summary>
    [JsonPropertyName("eventTypes")]
    public required WebhookEventType[] EventTypes { get; set; }

    /// <summary>
    /// Whether to call the URL. This attribute is required.
    /// </summary>
    [JsonPropertyName("enabled")]
    public required bool Enabled { get; set; }
}
