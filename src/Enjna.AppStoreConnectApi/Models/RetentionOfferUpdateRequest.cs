using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to change a retention offer's eligibility rules.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/retentionofferupdaterequest"/>
public sealed class RetentionOfferUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required RetentionOfferUpdateRequestData Data { get; set; }
}
