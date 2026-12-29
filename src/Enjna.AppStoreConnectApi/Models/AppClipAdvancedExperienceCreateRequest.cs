using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to create an advanced App Clip experience together with its languages.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperiencecreaterequest"/>
public sealed class AppClipAdvancedExperienceCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppClipAdvancedExperienceCreateRequestData Data { get; set; }

    /// <summary>
    /// The text of the card in each language, with the placeholder ID that <c>localizations</c>
    /// refers to it by. The primary language of the app has to be one of them, and Apple asks for
    /// every language the app has. This member is required.
    /// </summary>
    [JsonPropertyName("included")]
    public required AppClipAdvancedExperienceLocalizationInlineCreate[] Included { get; set; }
}
