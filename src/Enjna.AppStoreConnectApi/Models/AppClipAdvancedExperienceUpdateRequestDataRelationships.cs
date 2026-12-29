using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that changes or removes an advanced App Clip experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperienceupdaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppClipAdvancedExperienceUpdateRequestDataRelationships
{
    /// <summary>
    /// The App Clip of the experience, of type <c>appClips</c>.
    /// </summary>
    [JsonPropertyName("appClip")]
    public RelationshipDeclaration? AppClip { get; set; }

    /// <summary>
    /// The image of the card, of type <c>appClipAdvancedExperienceImages</c>, in place of the one
    /// it has.
    /// </summary>
    [JsonPropertyName("headerImage")]
    public RelationshipDeclaration? HeaderImage { get; set; }

    /// <summary>
    /// The text of the card in each language, of type
    /// <c>appClipAdvancedExperienceLocalizations</c>. Each of its entries points at an
    /// <see cref="AppClipAdvancedExperienceLocalizationInlineCreate"/> in the request's
    /// <c>included</c> array. Apple doesn't say what happens to the languages you leave out. A
    /// relationship in an update usually stands for the whole list, so send every language the card
    /// should have.
    /// </summary>
    [JsonPropertyName("localizations")]
    public RelationshipDeclarationList? Localizations { get; set; }
}
