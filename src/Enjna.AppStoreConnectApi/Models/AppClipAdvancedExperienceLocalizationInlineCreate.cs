using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A localization of an advanced App Clip experience, which you create in the <c>included</c> array
/// of the request that creates or changes the experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperiencelocalizationinlinecreate"/>
public sealed class AppClipAdvancedExperienceLocalizationInlineCreate
{
    /// <summary>
    /// The resource type. The value is always <c>appClipAdvancedExperienceLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appClipAdvancedExperienceLocalizations";

    /// <summary>
    /// The placeholder ID that ties this localization to the entry that refers to it. Write it as a
    /// dollar sign and a name in braces, such as <c>${EN}</c>, and use each one once. Apple refuses
    /// one without them. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The language and its text. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppClipAdvancedExperienceLocalizationInlineCreateAttributes Attributes { get; set; }
}
