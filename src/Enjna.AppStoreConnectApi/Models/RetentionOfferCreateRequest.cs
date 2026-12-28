using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to create a retention offer, together with the prices it charges in
/// each territory.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/retentionoffercreaterequest"/>
public sealed class RetentionOfferCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required RetentionOfferCreateRequestData Data { get; set; }

    /// <summary>
    /// The prices the <c>prices</c> relationship of this request points at.
    /// </summary>
    [JsonPropertyName("included")]
    public RetentionOfferPriceInlineCreate[]? Included { get; set; }
}
