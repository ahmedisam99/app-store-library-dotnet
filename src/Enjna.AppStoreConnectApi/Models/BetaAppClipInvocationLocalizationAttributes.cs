using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Beta App Clip Invocation Localizations resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaappclipinvocationlocalization/attributes-data.dictionary"/>
public sealed class BetaAppClipInvocationLocalizationAttributes
{
    /// <summary>
    /// The locale of the title, such as <c>en-US</c>.
    /// </summary>
    [JsonPropertyName("locale")]
    public string? Locale { get; set; }

    /// <summary>
    /// The title that testers see in the App Clips section of the build in the TestFlight app.
    /// </summary>
    [JsonPropertyName("title")]
    public string? Title { get; set; }
}
