using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes a retention message's text in one locale.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/retentionmessagelocalizationupdaterequest/data-data.dictionary"/>
public sealed class RetentionMessageLocalizationUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>retentionMessageLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "retentionMessageLocalizations";

    /// <summary>
    /// The opaque resource ID of the localization to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave one out to keep its current value.
    /// </summary>
    [JsonPropertyName("attributes")]
    public RetentionMessageLocalizationUpdateRequestDataAttributes? Attributes { get; set; }
}
