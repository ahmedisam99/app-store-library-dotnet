using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a custom product page.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appcustomproductpagecreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppCustomProductPageCreateRequestDataRelationships
{
    /// <summary>
    /// The app to create the page for, of type <c>apps</c>. This relationship is required.
    /// </summary>
    [JsonPropertyName("app")]
    public required RelationshipDeclaration App { get; set; }

    /// <summary>
    /// The first version of the page, of type <c>appCustomProductPageVersions</c>, by the
    /// placeholder ID of its entry in <c>included</c>. This relationship is required: Apple's
    /// reference leaves it optional, but Apple has been seen refusing a page without it.
    /// </summary>
    [JsonPropertyName("appCustomProductPageVersions")]
    public required RelationshipDeclarationList AppCustomProductPageVersions { get; set; }

    /// <summary>
    /// The App Store version to copy the product page of, of type <c>appStoreVersions</c>. App
    /// Store Connect Help says it has to be ready for distribution or still being prepared, and
    /// that only the primary language is copied. Apple doesn't say how the copy combines with the
    /// localizations you send.
    /// </summary>
    [JsonPropertyName("appStoreVersionTemplate")]
    public RelationshipDeclaration? AppStoreVersionTemplate { get; set; }

    /// <summary>
    /// The custom product page to start from, of type <c>appCustomProductPages</c>. Apple doesn't
    /// say how the copy combines with the localizations you send.
    /// </summary>
    [JsonPropertyName("customProductPageTemplate")]
    public RelationshipDeclaration? CustomProductPageTemplate { get; set; }
}
