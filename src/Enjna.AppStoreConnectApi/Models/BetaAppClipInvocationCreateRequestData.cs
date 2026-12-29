using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that gives testers a link that opens an App Clip.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaappclipinvocationcreaterequest/data-data.dictionary"/>
public sealed class BetaAppClipInvocationCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>betaAppClipInvocations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "betaAppClipInvocations";

    /// <summary>
    /// The attributes that describe the invocation. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required BetaAppClipInvocationCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required BetaAppClipInvocationCreateRequestDataRelationships Relationships { get; set; }
}
