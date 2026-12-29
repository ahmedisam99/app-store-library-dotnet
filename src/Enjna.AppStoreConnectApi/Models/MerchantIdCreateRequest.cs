using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to create a merchant ID.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/merchantidcreaterequest"/>
public sealed class MerchantIdCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required MerchantIdCreateRequestData Data { get; set; }
}
