using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes the mapping of an Android app to an iOS app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/androidtoiosappmappingdetailupdaterequest/data-data.dictionary"/>
public sealed class AndroidToIosAppMappingDetailUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>androidToIosAppMappingDetails</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "androidToIosAppMappingDetails";

    /// <summary>
    /// The opaque resource ID of the mapping to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AndroidToIosAppMappingDetailUpdateRequestDataAttributes Attributes { get; set; }
}
