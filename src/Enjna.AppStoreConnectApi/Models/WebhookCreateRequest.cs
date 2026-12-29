using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to create a webhook.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/webhookcreaterequest"/>
public sealed class WebhookCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required WebhookCreateRequestData Data { get; set; }
}
