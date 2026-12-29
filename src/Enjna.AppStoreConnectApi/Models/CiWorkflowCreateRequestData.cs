using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a workflow.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ciworkflowcreaterequest/data-data.dictionary"/>
public sealed class CiWorkflowCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>ciWorkflows</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "ciWorkflows";

    /// <summary>
    /// The attributes to set. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required CiWorkflowCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// What the workflow belongs to and builds with. This member is required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required CiWorkflowCreateRequestDataRelationships Relationships { get; set; }
}
