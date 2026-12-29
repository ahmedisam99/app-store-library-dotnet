using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to change the title of a link that testers open an App Clip with, in
/// one language.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaappclipinvocationlocalizationupdaterequest"/>
public sealed class BetaAppClipInvocationLocalizationUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required BetaAppClipInvocationLocalizationUpdateRequestData Data { get; set; }
}
