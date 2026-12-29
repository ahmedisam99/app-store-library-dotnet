using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that gives testers a link that opens an App Clip.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaappclipinvocationcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class BetaAppClipInvocationCreateRequestDataRelationships
{
    /// <summary>
    /// The App Clip in the build, of type <c>buildBundles</c>. Find it by reading the build with
    /// <c>buildBundles</c> in its <c>include</c>. This relationship is required.
    /// </summary>
    [JsonPropertyName("buildBundle")]
    public required RelationshipDeclaration BuildBundle { get; set; }

    /// <summary>
    /// The title in each language, of type <c>betaAppClipInvocationLocalizations</c>. Each of its
    /// entries points at a <see cref="BetaAppClipInvocationLocalizationInlineCreate"/> in the
    /// request's <c>included</c> array. This relationship is required.
    /// </summary>
    [JsonPropertyName("betaAppClipInvocationLocalizations")]
    public required RelationshipDeclarationList BetaAppClipInvocationLocalizations { get; set; }
}
