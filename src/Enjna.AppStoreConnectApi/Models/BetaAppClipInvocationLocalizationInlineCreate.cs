using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The title of a link for testers in one language, which you create in the <c>included</c> array
/// of the request that creates the link.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaappclipinvocationlocalizationinlinecreate"/>
public sealed class BetaAppClipInvocationLocalizationInlineCreate
{
    /// <summary>
    /// The resource type. The value is always <c>betaAppClipInvocationLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "betaAppClipInvocationLocalizations";

    /// <summary>
    /// The placeholder ID that ties this localization to the entry that refers to it. Write it as a
    /// dollar sign and a name in braces, such as <c>${EN}</c>, and use each one once. Apple refuses
    /// one without them. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The language and its title. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required BetaAppClipInvocationLocalizationInlineCreateAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships of the localization.
    /// </summary>
    [JsonPropertyName("relationships")]
    public BetaAppClipInvocationLocalizationInlineCreateRelationships? Relationships { get; set; }
}
