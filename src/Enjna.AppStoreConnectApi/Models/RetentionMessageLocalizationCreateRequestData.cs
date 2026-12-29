using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that adds a retention message's text in one locale.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/retentionmessagelocalizationcreaterequest/data-data.dictionary"/>
public sealed class RetentionMessageLocalizationCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>retentionMessageLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "retentionMessageLocalizations";

    /// <summary>
    /// The attributes that describe the request. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required RetentionMessageLocalizationCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required RetentionMessageLocalizationCreateRequestDataRelationships Relationships { get; set; }
}
