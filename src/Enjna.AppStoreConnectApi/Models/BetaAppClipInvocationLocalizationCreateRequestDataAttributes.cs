using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that adds a language to a link that testers open an App Clip
/// with.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaappclipinvocationlocalizationcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class BetaAppClipInvocationLocalizationCreateRequestDataAttributes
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
