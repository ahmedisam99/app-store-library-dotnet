using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to change a sandbox tester.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/sandboxtesterv2updaterequest"/>
public sealed class SandboxTesterV2UpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required SandboxTesterV2UpdateRequestData Data { get; set; }
}
