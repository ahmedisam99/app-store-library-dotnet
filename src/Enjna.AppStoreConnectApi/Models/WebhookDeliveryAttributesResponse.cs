using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// What your server answered to a webhook delivery.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/webhookdelivery/attributes-data.dictionary/response-data.dictionary"/>
public sealed class WebhookDeliveryAttributesResponse
{
    /// <summary>
    /// The HTTP status code of the answer.
    /// </summary>
    [JsonPropertyName("httpStatusCode")]
    public int? HttpStatusCode { get; set; }

    /// <summary>
    /// The body of the answer.
    /// </summary>
    [JsonPropertyName("body")]
    public string? Body { get; set; }
}
