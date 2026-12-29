using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates an alternative distribution package.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/alternativedistributionpackagecreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AlternativeDistributionPackageCreateRequestDataRelationships
{
    /// <summary>
    /// The approved App Store version to create the package for, of type <c>appStoreVersions</c>.
    /// This relationship is required.
    /// </summary>
    [JsonPropertyName("appStoreVersion")]
    public required RelationshipDeclaration AppStoreVersion { get; set; }
}
