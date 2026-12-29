using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes the title of a link that testers open an App
/// Clip with.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaappclipinvocationlocalizationupdaterequest/data-data.dictionary"/>
public sealed class BetaAppClipInvocationLocalizationUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>betaAppClipInvocationLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "betaAppClipInvocationLocalizations";

    /// <summary>
    /// The opaque resource ID of the localization to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required BetaAppClipInvocationLocalizationUpdateRequestDataAttributes Attributes { get; set; }
}
