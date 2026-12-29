using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a retention message.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/retentionmessagecreaterequest/data-data.dictionary"/>
public sealed class RetentionMessageCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>retentionMessages</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "retentionMessages";

    /// <summary>
    /// The attributes that describe the request. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required RetentionMessageCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required RetentionMessageCreateRequestDataRelationships Relationships { get; set; }
}
