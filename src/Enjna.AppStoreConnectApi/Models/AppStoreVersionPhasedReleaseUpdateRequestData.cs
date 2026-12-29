using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes an App Store version phased release.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionphasedreleaseupdaterequest/data-data.dictionary"/>
public sealed class AppStoreVersionPhasedReleaseUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appStoreVersionPhasedReleases</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appStoreVersionPhasedReleases";

    /// <summary>
    /// The opaque resource ID of the App Store version phased release to change. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value.
    /// </summary>
    [JsonPropertyName("attributes")]
    public AppStoreVersionPhasedReleaseUpdateRequestDataAttributes? Attributes { get; set; }
}
