using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a merchant ID.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/merchantidcreaterequest/data-data.dictionary"/>
public sealed class MerchantIdCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>merchantIds</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "merchantIds";

    /// <summary>
    /// The attributes to set. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required MerchantIdCreateRequestDataAttributes Attributes { get; set; }
}
