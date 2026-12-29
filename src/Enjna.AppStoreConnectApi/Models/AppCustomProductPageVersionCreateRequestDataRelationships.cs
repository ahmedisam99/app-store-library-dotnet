using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a custom product page version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appcustomproductpageversioncreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppCustomProductPageVersionCreateRequestDataRelationships
{
    /// <summary>
    /// The page to create the version for, of type <c>appCustomProductPages</c>. This relationship
    /// is required.
    /// </summary>
    [JsonPropertyName("appCustomProductPage")]
    public required RelationshipDeclaration AppCustomProductPage { get; set; }

    /// <summary>
    /// The localizations of the version, of type <c>appCustomProductPageLocalizations</c>. Apple
    /// doesn't say what this takes for a new version. Its localizations are easier to add
    /// afterwards.
    /// </summary>
    [JsonPropertyName("appCustomProductPageLocalizations")]
    public RelationshipDeclarationList? AppCustomProductPageLocalizations { get; set; }
}
