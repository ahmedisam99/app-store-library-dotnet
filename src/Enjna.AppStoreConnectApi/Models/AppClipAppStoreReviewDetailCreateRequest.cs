using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to tell App Review how to try an App Clip.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipappstorereviewdetailcreaterequest"/>
public sealed class AppClipAppStoreReviewDetailCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppClipAppStoreReviewDetailCreateRequestData Data { get; set; }
}
