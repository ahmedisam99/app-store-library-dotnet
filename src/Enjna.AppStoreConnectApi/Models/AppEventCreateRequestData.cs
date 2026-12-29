using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates an in-app event.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appeventcreaterequest/data-data.dictionary"/>
public sealed class AppEventCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appEvents</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appEvents";

    /// <summary>
    /// The attributes that describe the event to create. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppEventCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppEventCreateRequestDataRelationships Relationships { get; set; }
}
