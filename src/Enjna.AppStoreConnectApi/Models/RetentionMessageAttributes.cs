using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Retention Messages resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/retentionmessage/attributes-data.dictionary"/>
public sealed class RetentionMessageAttributes
{
    /// <summary>
    /// The name of the message in App Store Connect. Customers never see it.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public string? ReferenceName { get; set; }
}
