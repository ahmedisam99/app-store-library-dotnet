using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a webhook.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/webhookcreaterequest/data-data.dictionary"/>
public sealed class WebhookCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>webhooks</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "webhooks";

    /// <summary>
    /// The attributes to set. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required WebhookCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required WebhookCreateRequestDataRelationships Relationships { get; set; }
}
