using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes a webhook.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/webhookupdaterequest/data-data.dictionary"/>
public sealed class WebhookUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>webhooks</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "webhooks";

    /// <summary>
    /// The opaque resource ID of the webhook to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required WebhookUpdateRequestDataAttributes Attributes { get; set; }
}
