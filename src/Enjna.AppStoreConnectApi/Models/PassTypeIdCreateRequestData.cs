using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a pass type ID.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/passtypeidcreaterequest/data-data.dictionary"/>
public sealed class PassTypeIdCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>passTypeIds</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "passTypeIds";

    /// <summary>
    /// The attributes to set. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required PassTypeIdCreateRequestDataAttributes Attributes { get; set; }
}
