using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to rename a merchant ID.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/merchantidupdaterequest"/>
public sealed class MerchantIdUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required MerchantIdUpdateRequestData Data { get; set; }
}
