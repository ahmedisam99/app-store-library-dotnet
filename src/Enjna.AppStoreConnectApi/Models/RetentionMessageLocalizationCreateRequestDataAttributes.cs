using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that adds a retention message's text in one locale.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/retentionmessagelocalizationcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class RetentionMessageLocalizationCreateRequestDataAttributes
{
    /// <summary>
    /// The locale of the text, such as <c>en-US</c>. You can't change it later. This attribute is
    /// required.
    /// </summary>
    [JsonPropertyName("locale")]
    public required string Locale { get; set; }

    /// <summary>
    /// The heading of the message, up to 66 characters.
    /// </summary>
    [JsonPropertyName("header")]
    public string? Header { get; set; }

    /// <summary>
    /// The body text of the message, up to 144 characters.
    /// </summary>
    [JsonPropertyName("body")]
    public string? Body { get; set; }
}
