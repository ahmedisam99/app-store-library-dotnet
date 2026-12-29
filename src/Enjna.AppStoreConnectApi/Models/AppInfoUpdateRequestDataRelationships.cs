using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that changes the App Store categories of an app.
/// </summary>
/// <remarks>
/// Only the Games and Stickers categories have subcategories, and an app can have up to two in
/// each.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appinfoupdaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppInfoUpdateRequestDataRelationships
{
    /// <summary>
    /// The category that describes the app best, of type <c>appCategories</c>. The App Store needs
    /// one before you submit the app. For a macOS app, it should match the category you set in
    /// Xcode.
    /// </summary>
    [JsonPropertyName("primaryCategory")]
    public RelationshipDeclaration? PrimaryCategory { get; set; }

    /// <summary>
    /// The first subcategory of the primary category, of type <c>appCategories</c>.
    /// </summary>
    [JsonPropertyName("primarySubcategoryOne")]
    public RelationshipDeclaration? PrimarySubcategoryOne { get; set; }

    /// <summary>
    /// The second subcategory of the primary category, of type <c>appCategories</c>.
    /// </summary>
    [JsonPropertyName("primarySubcategoryTwo")]
    public RelationshipDeclaration? PrimarySubcategoryTwo { get; set; }

    /// <summary>
    /// Another category that describes the app, of type <c>appCategories</c>.
    /// </summary>
    [JsonPropertyName("secondaryCategory")]
    public RelationshipDeclaration? SecondaryCategory { get; set; }

    /// <summary>
    /// The first subcategory of the secondary category, of type <c>appCategories</c>.
    /// </summary>
    [JsonPropertyName("secondarySubcategoryOne")]
    public RelationshipDeclaration? SecondarySubcategoryOne { get; set; }

    /// <summary>
    /// The second subcategory of the secondary category, of type <c>appCategories</c>.
    /// </summary>
    [JsonPropertyName("secondarySubcategoryTwo")]
    public RelationshipDeclaration? SecondarySubcategoryTwo { get; set; }
}
