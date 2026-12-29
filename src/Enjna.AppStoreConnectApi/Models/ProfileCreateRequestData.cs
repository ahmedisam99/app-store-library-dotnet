using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a provisioning profile.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/profilecreaterequest/data-data.dictionary"/>
public sealed class ProfileCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>profiles</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "profiles";

    /// <summary>
    /// The attributes to set. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required ProfileCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required ProfileCreateRequestDataRelationships Relationships { get; set; }
}
