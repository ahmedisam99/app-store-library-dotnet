using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes the App Store categories of an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appinfoupdaterequest/data-data.dictionary"/>
public sealed class AppInfoUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appInfos</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appInfos";

    /// <summary>
    /// The opaque resource ID of the app information to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The categories to change. Leave one unset to keep it as it is.
    /// </summary>
    [JsonPropertyName("relationships")]
    public AppInfoUpdateRequestDataRelationships? Relationships { get; set; }
}
