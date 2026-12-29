using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an App Clips resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclip/attributes-data.dictionary"/>
public sealed class AppClipAttributes
{
    /// <summary>
    /// The bundle ID of the App Clip, such as <c>com.example.app.Clip</c>.
    /// </summary>
    [JsonPropertyName("bundleId")]
    public string? BundleId { get; set; }
}
