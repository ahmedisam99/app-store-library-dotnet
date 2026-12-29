using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of a custom product page version that you create together with its page.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appcustomproductpageversioninlinecreate/relationships-data.dictionary"/>
public sealed class AppCustomProductPageVersionInlineCreateRelationships
{
    /// <summary>
    /// The page the version belongs to, of type <c>appCustomProductPages</c>. Leave it out, since
    /// the page you create has no ID yet.
    /// </summary>
    [JsonPropertyName("appCustomProductPage")]
    public RelationshipDeclaration? AppCustomProductPage { get; set; }

    /// <summary>
    /// The localizations of the version, of type <c>appCustomProductPageLocalizations</c>, by the
    /// placeholder IDs of their entries in <c>included</c>. This relationship is required: Apple's
    /// reference leaves it optional, but Apple has been seen refusing a version without it.
    /// </summary>
    [JsonPropertyName("appCustomProductPageLocalizations")]
    public required RelationshipDeclarationList AppCustomProductPageLocalizations { get; set; }
}
