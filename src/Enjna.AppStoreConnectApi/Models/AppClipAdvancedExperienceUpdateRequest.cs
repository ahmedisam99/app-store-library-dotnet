using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to change or remove an advanced App Clip experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperienceupdaterequest"/>
public sealed class AppClipAdvancedExperienceUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppClipAdvancedExperienceUpdateRequestData Data { get; set; }

    /// <summary>
    /// The new text of the card in each language, with the placeholder ID that
    /// <see cref="AppClipAdvancedExperienceUpdateRequestDataRelationships.Localizations"/> refers
    /// to it by. Set that one too, or nothing points at these. Apple doesn't say what happens to
    /// the languages you leave out. A relationship in an update usually stands for the whole list,
    /// so send every language the card should have.
    /// </summary>
    [JsonPropertyName("included")]
    public AppClipAdvancedExperienceLocalizationInlineCreate[]? Included { get; set; }
}
