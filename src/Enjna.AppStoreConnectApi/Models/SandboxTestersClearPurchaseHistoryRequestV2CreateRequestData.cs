using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that deletes the sandbox purchases of sandbox testers.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/sandboxtestersclearpurchasehistoryrequestv2createrequest/data-data.dictionary"/>
public sealed class SandboxTestersClearPurchaseHistoryRequestV2CreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>sandboxTestersClearPurchaseHistoryRequest</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "sandboxTestersClearPurchaseHistoryRequest";

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required SandboxTestersClearPurchaseHistoryRequestV2CreateRequestDataRelationships Relationships { get; set; }
}
