using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of a localization that you create together with a link for testers.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaappclipinvocationlocalizationinlinecreate/attributes-data.dictionary"/>
public sealed class BetaAppClipInvocationLocalizationInlineCreateAttributes
{
    /// <summary>
    /// The locale to write the title for, such as <c>en-US</c>. Apple's help offers the ones that
    /// the build has in TestFlight. This attribute is required.
    /// </summary>
    [JsonPropertyName("locale")]
    public required string Locale { get; set; }

    /// <summary>
    /// The title that testers see in the App Clips section of the build in the TestFlight app. This
    /// attribute is required.
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title { get; set; }
}
