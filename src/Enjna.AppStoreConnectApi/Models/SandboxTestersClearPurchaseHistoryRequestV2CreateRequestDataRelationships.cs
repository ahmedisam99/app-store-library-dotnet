using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that deletes the sandbox purchases of sandbox testers.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/sandboxtestersclearpurchasehistoryrequestv2createrequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class SandboxTestersClearPurchaseHistoryRequestV2CreateRequestDataRelationships
{
    /// <summary>
    /// The sandbox testers whose purchases to delete, of type <c>sandboxTesters</c>. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("sandboxTesters")]
    public required RelationshipDeclarationList SandboxTesters { get; set; }
}
