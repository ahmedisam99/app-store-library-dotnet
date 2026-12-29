using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to test a webhook.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/webhookpingcreaterequest"/>
public sealed class WebhookPingCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required WebhookPingCreateRequestData Data { get; set; }
}
