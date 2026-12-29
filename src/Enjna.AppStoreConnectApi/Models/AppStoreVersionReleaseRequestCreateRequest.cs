using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to release an approved App Store version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionreleaserequestcreaterequest"/>
public sealed class AppStoreVersionReleaseRequestCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppStoreVersionReleaseRequestCreateRequestData Data { get; set; }
}
