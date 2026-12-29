using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that renames a merchant ID.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/merchantidupdaterequest/data-data.dictionary"/>
public sealed class MerchantIdUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>merchantIds</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "merchantIds";

    /// <summary>
    /// The opaque resource ID of the merchant ID to rename. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required MerchantIdUpdateRequestDataAttributes Attributes { get; set; }
}
