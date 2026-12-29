using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that previews a price change.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/subscriptionpricechangepreviewcreaterequest/data-data.dictionary"/>
public sealed class SubscriptionPriceChangePreviewCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>subscriptionPriceChangePreviews</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "subscriptionPriceChangePreviews";

    /// <summary>
    /// The attributes that describe the request.
    /// </summary>
    [JsonPropertyName("attributes")]
    public SubscriptionPriceChangePreviewCreateRequestDataAttributes? Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required SubscriptionPriceChangePreviewCreateRequestDataRelationships Relationships { get; set; }
}
