using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The availability in one territory, which you create inline in the <c>included</c> array of the
/// request, and refer to from its <c>territoryAvailabilities</c> relationship by the placeholder ID
/// you give it here.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/territoryavailabilityinlinecreate"/>
public sealed class TerritoryAvailabilityInlineCreate
{
    /// <summary>
    /// The resource type. The value is always <c>territoryAvailabilities</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "territoryAvailabilities";

    /// <summary>
    /// The placeholder ID that ties this entry to the one that refers to it, such as <c>${USA}</c>.
    /// Use each one once. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// Whether the app is available in the territory, and from when. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required TerritoryAvailabilityInlineCreateAttributes Attributes { get; set; }

    /// <summary>
    /// The territory this is for. This member is required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required TerritoryAvailabilityInlineCreateRelationships Relationships { get; set; }
}
