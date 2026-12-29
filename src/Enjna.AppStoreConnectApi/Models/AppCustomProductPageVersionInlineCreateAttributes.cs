using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of a custom product page version that you create together with its page.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appcustomproductpageversioninlinecreate/attributes-data.dictionary"/>
public sealed class AppCustomProductPageVersionInlineCreateAttributes
{
    /// <summary>
    /// The link that opens the matching place in the app, for people who tap Open on the page. It
    /// needs iOS 18 or iPadOS 18, and works once App Review approved it. A universal link or a
    /// custom URL.
    /// </summary>
    [JsonPropertyName("deepLink")]
    public string? DeepLink { get; set; }
}
