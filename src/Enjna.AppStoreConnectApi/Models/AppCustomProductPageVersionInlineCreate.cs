using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The first version of a custom product page, which you create in the <c>included</c> array of the
/// request that creates the page.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appcustomproductpageversioninlinecreate"/>
public sealed class AppCustomProductPageVersionInlineCreate : IAppCustomProductPageCreateRequestIncludedResource
{
    /// <summary>
    /// The resource type. The value is always <c>appCustomProductPageVersions</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appCustomProductPageVersions";

    /// <summary>
    /// The placeholder ID that ties this version to the entry that refers to it. Write it as a
    /// dollar sign and a name in braces, such as <c>${version1}</c>, and use each one once. This
    /// member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes that describe the version.
    /// </summary>
    [JsonPropertyName("attributes")]
    public AppCustomProductPageVersionInlineCreateAttributes? Attributes { get; set; }

    /// <summary>
    /// The localizations of the version. This member is required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppCustomProductPageVersionInlineCreateRelationships Relationships { get; set; }
}
