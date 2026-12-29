using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to give testers a link that opens an App Clip, together with its title
/// in each language.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaappclipinvocationcreaterequest"/>
public sealed class BetaAppClipInvocationCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required BetaAppClipInvocationCreateRequestData Data { get; set; }

    /// <summary>
    /// The title of the link in each language, with the placeholder ID that
    /// <c>betaAppClipInvocationLocalizations</c> refers to it by. This member is required, since
    /// Apple refuses a link without a title.
    /// </summary>
    [JsonPropertyName("included")]
    public required BetaAppClipInvocationLocalizationInlineCreate[] Included { get; set; }
}
