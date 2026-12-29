using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that adds a language to a link that testers open an App
/// Clip with.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaappclipinvocationlocalizationcreaterequest/data-data.dictionary"/>
public sealed class BetaAppClipInvocationLocalizationCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>betaAppClipInvocationLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "betaAppClipInvocationLocalizations";

    /// <summary>
    /// The attributes that describe the localization. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required BetaAppClipInvocationLocalizationCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required BetaAppClipInvocationLocalizationCreateRequestDataRelationships Relationships { get; set; }
}
