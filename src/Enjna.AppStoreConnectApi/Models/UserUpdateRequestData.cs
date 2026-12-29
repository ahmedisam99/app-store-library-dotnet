using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes what a person on your team can see and do.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/userupdaterequest/data-data.dictionary"/>
public sealed class UserUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>users</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "users";

    /// <summary>
    /// The opaque resource ID of the user to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required UserUpdateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to change. Leave this out to keep the list of apps as it is.
    /// </summary>
    [JsonPropertyName("relationships")]
    public UserUpdateRequestDataRelationships? Relationships { get; set; }
}
