using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an App Custom Product Pages resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appcustomproductpage/attributes-data.dictionary"/>
public sealed class AppCustomProductPageAttributes
{
    /// <summary>
    /// The name that you know the page by in App Store Connect and App Analytics.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The address of the page on the App Store, to share with people. It stays the same when a new
    /// version of the page goes live.
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>
    /// Whether people can see the page. If they can't, its address opens the app's default product
    /// page.
    /// </summary>
    [JsonPropertyName("visible")]
    public bool? Visible { get; set; }
}
