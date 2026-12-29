using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that releases an approved App Store version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionreleaserequestcreaterequest/data-data.dictionary"/>
public sealed class AppStoreVersionReleaseRequestCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appStoreVersionReleaseRequests</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appStoreVersionReleaseRequests";

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppStoreVersionReleaseRequestCreateRequestDataRelationships Relationships { get; set; }
}
