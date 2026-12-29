using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to delete the sandbox purchases of one or more sandbox testers.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/sandboxtestersclearpurchasehistoryrequestv2createrequest"/>
public sealed class SandboxTestersClearPurchaseHistoryRequestV2CreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required SandboxTestersClearPurchaseHistoryRequestV2CreateRequestData Data { get; set; }
}
