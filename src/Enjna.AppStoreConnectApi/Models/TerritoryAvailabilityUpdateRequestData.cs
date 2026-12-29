using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes the availability of an app in one territory.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/territoryavailabilityupdaterequest/data-data.dictionary"/>
public sealed class TerritoryAvailabilityUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>territoryAvailabilities</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "territoryAvailabilities";

    /// <summary>
    /// The opaque resource ID of the territory availability to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value.
    /// </summary>
    [JsonPropertyName("attributes")]
    public TerritoryAvailabilityUpdateRequestDataAttributes? Attributes { get; set; }
}
