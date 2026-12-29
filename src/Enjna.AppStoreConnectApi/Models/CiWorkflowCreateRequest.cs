using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to create a workflow.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ciworkflowcreaterequest"/>
public sealed class CiWorkflowCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required CiWorkflowCreateRequestData Data { get; set; }
}
