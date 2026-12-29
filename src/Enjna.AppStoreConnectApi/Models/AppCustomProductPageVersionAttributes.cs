using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an App Custom Product Page Versions resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appcustomproductpageversion/attributes-data.dictionary"/>
public sealed class AppCustomProductPageVersionAttributes
{
    /// <summary>
    /// The number of the version, which Apple counts from 1.
    /// </summary>
    [JsonPropertyName("version")]
    public string? Version { get; set; }

    /// <summary>
    /// Where the version sits in the App Review workflow.
    /// </summary>
    [JsonPropertyName("state")]
    public AppCustomProductPageVersionState? State { get; set; }

    /// <summary>
    /// The link that opens the matching place in the app, for people who tap Open on the page. It
    /// needs iOS 18 or iPadOS 18, and works once App Review approved it. A universal link or a
    /// custom URL.
    /// </summary>
    [JsonPropertyName("deepLink")]
    public string? DeepLink { get; set; }
}
