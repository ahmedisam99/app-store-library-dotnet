using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes a sandbox tester.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/sandboxtesterv2updaterequest/data-data.dictionary"/>
public sealed class SandboxTesterV2UpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>sandboxTesters</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "sandboxTesters";

    /// <summary>
    /// The opaque resource ID of the sandbox tester to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required SandboxTesterV2UpdateRequestDataAttributes Attributes { get; set; }
}
