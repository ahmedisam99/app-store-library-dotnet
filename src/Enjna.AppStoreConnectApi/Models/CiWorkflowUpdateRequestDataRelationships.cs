using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that changes a workflow.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ciworkflowupdaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class CiWorkflowUpdateRequestDataRelationships
{
    /// <summary>
    /// The Xcode version to build with, of type <c>ciXcodeVersions</c>.
    /// </summary>
    [JsonPropertyName("xcodeVersion")]
    public RelationshipDeclaration? XcodeVersion { get; set; }

    /// <summary>
    /// The macOS version to build on, of type <c>ciMacOsVersions</c>. Take one that has the Xcode
    /// version: <see cref="AppStoreConnectAPIClient.ListMacOsVersionsForCiXcodeVersionAsync"/>
    /// lists them.
    /// </summary>
    [JsonPropertyName("macOsVersion")]
    public RelationshipDeclaration? MacOsVersion { get; set; }
}
