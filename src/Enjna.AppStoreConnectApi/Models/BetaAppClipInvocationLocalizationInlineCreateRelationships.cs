using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of a localization that you create together with a link for testers.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaappclipinvocationlocalizationinlinecreate/relationships-data.dictionary"/>
public sealed class BetaAppClipInvocationLocalizationInlineCreateRelationships
{
    /// <summary>
    /// The invocation the localization belongs to, of type <c>betaAppClipInvocations</c>. The
    /// invocation already names its localizations, so you can leave this out.
    /// </summary>
    [JsonPropertyName("betaAppClipInvocation")]
    public RelationshipDeclaration? BetaAppClipInvocation { get; set; }
}
