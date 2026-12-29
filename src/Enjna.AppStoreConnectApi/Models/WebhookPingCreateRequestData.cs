using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that tests a webhook.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/webhookpingcreaterequest/data-data.dictionary"/>
public sealed class WebhookPingCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>webhookPings</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "webhookPings";

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required WebhookPingCreateRequestDataRelationships Relationships { get; set; }
}
