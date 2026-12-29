using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates an advanced App Clip experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperiencecreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppClipAdvancedExperienceCreateRequestDataAttributes
{
    /// <summary>
    /// The link that opens the App Clip with this card. It can't change later. This attribute is
    /// required.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Its domain has to be in the Associated Domains entitlement of the app and the App Clip, as
    /// <c>appclips:example.com</c>, and has to host an <c>apple-app-site-association</c> file that
    /// names the App Clip. Links on <c>appclip.apple.com</c> don't need that.
    /// </para>
    /// <para>
    /// The link also covers every link that starts with it, and the experience that matches the
    /// most of a link wins. So one experience for <c>https://example.com</c> covers the whole site.
    /// </para>
    /// </remarks>
    [JsonPropertyName("link")]
    public required string Link { get; set; }

    /// <summary>
    /// The language people see when the card isn't localized in theirs. The experience needs a
    /// localization in it. This attribute is required.
    /// </summary>
    [JsonPropertyName("defaultLanguage")]
    public required AppClipAdvancedExperienceLanguage DefaultLanguage { get; set; }

    /// <summary>
    /// Whether the experience is for another business that your app serves, and not for your own.
    /// This attribute is required.
    /// </summary>
    [JsonPropertyName("isPoweredBy")]
    public required bool IsPoweredBy { get; set; }

    /// <summary>
    /// The verb on the button of the App Clip card. Apple's help requires one. This attribute is
    /// required.
    /// </summary>
    [JsonPropertyName("action")]
    public required AppClipAction Action { get; set; }

    /// <summary>
    /// The kind of business the experience is for. Apple's help asks for one when the experience is
    /// for another business.
    /// </summary>
    [JsonPropertyName("businessCategory")]
    public AppClipAdvancedExperienceBusinessCategory? BusinessCategory { get; set; }

    /// <summary>
    /// The place of the experience, for people to find the App Clip in Apple Maps and in Siri
    /// Suggestions nearby.
    /// </summary>
    [JsonPropertyName("place")]
    public AppClipAdvancedExperienceCreateRequestDataAttributesPlace? Place { get; set; }
}
