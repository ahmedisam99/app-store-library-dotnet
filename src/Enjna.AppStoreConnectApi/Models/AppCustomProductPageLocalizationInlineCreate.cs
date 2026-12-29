using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A localization of the first version of a custom product page, which you create in the
/// <c>included</c> array of the request that creates the page.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appcustomproductpagelocalizationinlinecreate"/>
public sealed class AppCustomProductPageLocalizationInlineCreate : IAppCustomProductPageCreateRequestIncludedResource
{
    /// <summary>
    /// The resource type. The value is always <c>appCustomProductPageLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appCustomProductPageLocalizations";

    /// <summary>
    /// The placeholder ID that ties this localization to the entry that refers to it. Write it as a
    /// dollar sign and a name in braces, such as <c>${localization1}</c>, and use each one once.
    /// This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes that describe the localization. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppCustomProductPageLocalizationInlineCreateAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships of the localization.
    /// </summary>
    [JsonPropertyName("relationships")]
    public AppCustomProductPageLocalizationInlineCreateRelationships? Relationships { get; set; }
}
