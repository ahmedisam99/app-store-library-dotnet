using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates an advanced App Clip experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperiencecreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppClipAdvancedExperienceCreateRequestDataRelationships
{
    /// <summary>
    /// The App Clip to create the experience for, of type <c>appClips</c>. This relationship is
    /// required.
    /// </summary>
    [JsonPropertyName("appClip")]
    public required RelationshipDeclaration AppClip { get; set; }

    /// <summary>
    /// The image of the card, of type <c>appClipAdvancedExperienceImages</c>. Upload it first. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("headerImage")]
    public required RelationshipDeclaration HeaderImage { get; set; }

    /// <summary>
    /// The text of the card in each language, of type
    /// <c>appClipAdvancedExperienceLocalizations</c>. Each of its entries points at an
    /// <see cref="AppClipAdvancedExperienceLocalizationInlineCreate"/> in the request's
    /// <c>included</c> array. The primary language of the app has to be one of them, and Apple asks
    /// for every language the app has. This relationship is required.
    /// </summary>
    [JsonPropertyName("localizations")]
    public required RelationshipDeclarationList Localizations { get; set; }
}
