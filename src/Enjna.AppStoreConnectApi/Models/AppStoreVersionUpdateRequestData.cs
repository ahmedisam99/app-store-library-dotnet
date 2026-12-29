using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes an App Store version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionupdaterequest/data-data.dictionary"/>
public sealed class AppStoreVersionUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appStoreVersions</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appStoreVersions";

    /// <summary>
    /// The opaque resource ID of the App Store version to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value.
    /// </summary>
    [JsonPropertyName("attributes")]
    public AppStoreVersionUpdateRequestDataAttributes? Attributes { get; set; }

    /// <summary>
    /// The relationships to change. Leave one unset to keep it as it is.
    /// </summary>
    [JsonPropertyName("relationships")]
    public AppStoreVersionUpdateRequestDataRelationships? Relationships { get; set; }
}
