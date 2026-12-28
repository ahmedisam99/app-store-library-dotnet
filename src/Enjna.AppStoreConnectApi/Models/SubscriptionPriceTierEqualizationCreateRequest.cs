using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to convert the price tiers of one territory to every other one.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/subscriptionpricetierequalizationcreaterequest"/>
public sealed class SubscriptionPriceTierEqualizationCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required SubscriptionPriceTierEqualizationCreateRequestData Data { get; set; }
}
