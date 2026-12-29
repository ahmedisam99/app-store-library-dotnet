using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that adds a language to a link that testers open an App
/// Clip with.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaappclipinvocationlocalizationcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class BetaAppClipInvocationLocalizationCreateRequestDataRelationships
{
    /// <summary>
    /// The invocation to add the language to, of type <c>betaAppClipInvocations</c>. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("betaAppClipInvocation")]
    public required RelationshipDeclaration BetaAppClipInvocation { get; set; }
}
