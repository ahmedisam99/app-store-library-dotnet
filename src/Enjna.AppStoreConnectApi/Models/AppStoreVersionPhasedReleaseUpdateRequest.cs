using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to change an App Store version phased release.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionphasedreleaseupdaterequest"/>
public sealed class AppStoreVersionPhasedReleaseUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppStoreVersionPhasedReleaseUpdateRequestData Data { get; set; }
}
