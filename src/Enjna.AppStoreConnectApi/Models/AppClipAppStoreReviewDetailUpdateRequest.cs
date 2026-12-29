using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to change how App Review can try an App Clip.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipappstorereviewdetailupdaterequest"/>
public sealed class AppClipAppStoreReviewDetailUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppClipAppStoreReviewDetailUpdateRequestData Data { get; set; }
}
