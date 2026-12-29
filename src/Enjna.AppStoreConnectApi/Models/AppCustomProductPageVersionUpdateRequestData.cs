using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes a custom product page version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appcustomproductpageversionupdaterequest/data-data.dictionary"/>
public sealed class AppCustomProductPageVersionUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appCustomProductPageVersions</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appCustomProductPageVersions";

    /// <summary>
    /// The opaque resource ID of the version to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value.
    /// </summary>
    [JsonPropertyName("attributes")]
    public AppCustomProductPageVersionUpdateRequestDataAttributes? Attributes { get; set; }
}
