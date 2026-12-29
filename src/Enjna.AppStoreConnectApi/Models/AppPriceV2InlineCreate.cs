using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A price you create inline, in the <c>included</c> array of a price schedule request, and refer
/// to from the request's <c>manualPrices</c> relationship by the placeholder ID you give it here.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/apppricev2inlinecreate"/>
public sealed class AppPriceV2InlineCreate : IAppPriceScheduleCreateRequestIncludedResource
{
    /// <summary>
    /// The resource type. The value is always <c>appPrices</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appPrices";

    /// <summary>
    /// The placeholder ID that ties this price to the entry that refers to it. Write it as a dollar
    /// sign and a name in braces, such as <c>${price1}</c>, and use each one once. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The dates the price applies between. This member is required, since a price without dates
    /// still has to say so.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppPriceV2InlineCreateAttributes Attributes { get; set; }

    /// <summary>
    /// The price point the price charges. This member is required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppPriceV2InlineCreateRelationships Relationships { get; set; }
}
