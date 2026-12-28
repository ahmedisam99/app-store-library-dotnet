using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates a retention message.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/retentionmessagecreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class RetentionMessageCreateRequestDataAttributes
{
    /// <summary>
    /// The name of the message in App Store Connect, up to 64 characters. Customers never see it,
    /// and you can't change it later. This attribute is required.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public required string ReferenceName { get; set; }
}
