using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a version of a retention message.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/retentionmessageversioncreaterequest/data-data.dictionary"/>
public sealed class RetentionMessageVersionCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>retentionMessageVersions</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "retentionMessageVersions";

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required RetentionMessageVersionCreateRequestDataRelationships Relationships { get; set; }
}
