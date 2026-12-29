using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes a link that testers open an App Clip with.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaappclipinvocationupdaterequest/data-data.dictionary"/>
public sealed class BetaAppClipInvocationUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>betaAppClipInvocations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "betaAppClipInvocations";

    /// <summary>
    /// The opaque resource ID of the invocation to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required BetaAppClipInvocationUpdateRequestDataAttributes Attributes { get; set; }
}
