using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates an App Store version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversioncreaterequest/data-data.dictionary"/>
public sealed class AppStoreVersionCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appStoreVersions</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appStoreVersions";

    /// <summary>
    /// The attributes that describe the App Store version to create. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppStoreVersionCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppStoreVersionCreateRequestDataRelationships Relationships { get; set; }
}
