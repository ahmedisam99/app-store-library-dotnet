using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that renames a pass type ID.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/passtypeidupdaterequest/data-data.dictionary"/>
public sealed class PassTypeIdUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>passTypeIds</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "passTypeIds";

    /// <summary>
    /// The opaque resource ID of the pass type ID to rename. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required PassTypeIdUpdateRequestDataAttributes Attributes { get; set; }
}
