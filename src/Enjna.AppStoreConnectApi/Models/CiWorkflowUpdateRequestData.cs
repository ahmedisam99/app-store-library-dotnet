using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes a workflow.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ciworkflowupdaterequest/data-data.dictionary"/>
public sealed class CiWorkflowUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>ciWorkflows</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "ciWorkflows";

    /// <summary>
    /// The opaque resource ID of the workflow to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value.
    /// </summary>
    [JsonPropertyName("attributes")]
    public CiWorkflowUpdateRequestDataAttributes? Attributes { get; set; }

    /// <summary>
    /// The relationships to change. Leave one unset to keep it as it is.
    /// </summary>
    [JsonPropertyName("relationships")]
    public CiWorkflowUpdateRequestDataRelationships? Relationships { get; set; }
}
