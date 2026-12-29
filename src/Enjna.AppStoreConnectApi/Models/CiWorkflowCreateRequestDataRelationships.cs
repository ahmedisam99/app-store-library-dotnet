using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a workflow.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ciworkflowcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class CiWorkflowCreateRequestDataRelationships
{
    /// <summary>
    /// The product, of type <c>ciProducts</c>. This member is required.
    /// </summary>
    [JsonPropertyName("product")]
    public required RelationshipDeclaration Product { get; set; }

    /// <summary>
    /// The repository that has the Xcode project, of type <c>scmRepositories</c>.
    /// <see cref="AppStoreConnectAPIClient.ListPrimaryRepositoriesForCiProductAsync"/> lists the
    /// ones of the product. This member is required.
    /// </summary>
    [JsonPropertyName("repository")]
    public required RelationshipDeclaration Repository { get; set; }

    /// <summary>
    /// The Xcode version to build with, of type <c>ciXcodeVersions</c>. This member is required.
    /// </summary>
    [JsonPropertyName("xcodeVersion")]
    public required RelationshipDeclaration XcodeVersion { get; set; }

    /// <summary>
    /// The macOS version to build on, of type <c>ciMacOsVersions</c>. Take one that has the Xcode
    /// version: <see cref="AppStoreConnectAPIClient.ListMacOsVersionsForCiXcodeVersionAsync"/>
    /// lists them. This member is required.
    /// </summary>
    [JsonPropertyName("macOsVersion")]
    public required RelationshipDeclaration MacOsVersion { get; set; }
}
