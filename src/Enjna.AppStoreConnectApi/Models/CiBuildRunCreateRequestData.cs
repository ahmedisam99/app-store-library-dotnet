using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that starts a build.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cibuildruncreaterequest/data-data.dictionary"/>
public sealed class CiBuildRunCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>ciBuildRuns</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "ciBuildRuns";

    /// <summary>
    /// How to build.
    /// </summary>
    [JsonPropertyName("attributes")]
    public CiBuildRunCreateRequestDataAttributes? Attributes { get; set; }

    /// <summary>
    /// What to build. This member is required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required CiBuildRunCreateRequestDataRelationships Relationships { get; set; }
}
