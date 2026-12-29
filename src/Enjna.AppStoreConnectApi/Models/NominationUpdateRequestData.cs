using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes, submits or archives a nomination.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/nominationupdaterequest/data-data.dictionary"/>
public sealed class NominationUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>nominations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "nominations";

    /// <summary>
    /// The opaque resource ID of the nomination to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value.
    /// </summary>
    [JsonPropertyName("attributes")]
    public NominationUpdateRequestDataAttributes? Attributes { get; set; }

    /// <summary>
    /// The relationships to change. Each one replaces the resources the nomination has there now.
    /// </summary>
    [JsonPropertyName("relationships")]
    public NominationUpdateRequestDataRelationships? Relationships { get; set; }
}
