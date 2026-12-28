using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that equalizes price tiers.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/subscriptionpricetierequalizationcreaterequest/data-data.dictionary"/>
public sealed class SubscriptionPriceTierEqualizationCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>subscriptionPriceTierEqualizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "subscriptionPriceTierEqualizations";

    /// <summary>
    /// The attributes that describe the request.
    /// </summary>
    [JsonPropertyName("attributes")]
    public SubscriptionPriceTierEqualizationCreateRequestDataAttributes? Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required SubscriptionPriceTierEqualizationCreateRequestDataRelationships Relationships { get; set; }
}
