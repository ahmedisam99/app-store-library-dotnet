using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Retention Message Localizations resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/retentionmessagelocalization/attributes-data.dictionary"/>
public sealed class RetentionMessageLocalizationAttributes
{
    /// <summary>
    /// The locale of the text, such as <c>en-US</c>.
    /// </summary>
    [JsonPropertyName("locale")]
    public string? Locale { get; set; }

    /// <summary>
    /// The heading of the message.
    /// </summary>
    [JsonPropertyName("header")]
    public string? Header { get; set; }

    /// <summary>
    /// The body text of the message.
    /// </summary>
    [JsonPropertyName("body")]
    public string? Body { get; set; }
}
