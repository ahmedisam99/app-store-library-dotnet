using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates an App Store version phased release.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionphasedreleasecreaterequest/data-data.dictionary"/>
public sealed class AppStoreVersionPhasedReleaseCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appStoreVersionPhasedReleases</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appStoreVersionPhasedReleases";

    /// <summary>
    /// The attributes that describe the App Store version phased release to create.
    /// </summary>
    [JsonPropertyName("attributes")]
    public AppStoreVersionPhasedReleaseCreateRequestDataAttributes? Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppStoreVersionPhasedReleaseCreateRequestDataRelationships Relationships { get; set; }
}
