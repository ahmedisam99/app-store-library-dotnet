using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a webhook.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/webhookupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class WebhookUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// Your own name for the webhook.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The URL on your server that App Store Connect calls.
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// A new secret to sign the calls with. It takes effect immediately, so have your server accept
    /// both the old and the new one before you change it.
    /// </summary>
    /// <remarks>
    /// Anyone who has the secret can send your server fake events. Keep it out of logs and source
    /// code, and keep your own copy, since the API never returns it.
    /// </remarks>
    [JsonPropertyName("secret")]
    public string? Secret { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The events to call the URL for. Send every one you want to keep.
    /// </summary>
    [JsonPropertyName("eventTypes")]
    public WebhookEventType[]? EventTypes { get => Get<WebhookEventType[]?>(); set => Set(value); }

    /// <summary>
    /// Whether to call the URL. Set it to <c>false</c> to stop the calls until you set it to
    /// <c>true</c> again.
    /// </summary>
    [JsonPropertyName("enabled")]
    public bool? Enabled { get => Get<bool?>(); set => Set(value); }
}
