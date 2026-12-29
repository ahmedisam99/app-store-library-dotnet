using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an App Clip App Store Review Details resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipappstorereviewdetail/attributes-data.dictionary"/>
public sealed class AppClipAppStoreReviewDetailAttributes
{
    /// <summary>
    /// The links that App Review opens to try the App Clip.
    /// </summary>
    [JsonPropertyName("invocationUrls")]
    public string[]? InvocationUrls { get; set; }
}
