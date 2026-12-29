using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of a request that updates a Builds resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/buildupdaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class BuildUpdateRequestDataRelationships
{
    /// <summary>
    /// The app encryption declaration to attach to the build, of type
    /// <c>appEncryptionDeclarations</c>. Apple has to approve it first. Find one with
    /// <see cref="AppStoreConnectAPIClient.ListAppEncryptionDeclarationsForAppAsync"/>.
    /// </summary>
    [JsonPropertyName("appEncryptionDeclaration")]
    public RelationshipDeclaration? AppEncryptionDeclaration { get; set; }
}
