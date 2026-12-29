using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Beta App Clip Invocations resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaappclipinvocation/attributes-data.dictionary"/>
public sealed class BetaAppClipInvocationAttributes
{
    /// <summary>
    /// The link the App Clip opens with.
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }
}
