using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that reserves a file of an asset pack version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/backgroundassetuploadfilecreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class BackgroundAssetUploadFileCreateRequestDataRelationships
{
    /// <summary>
    /// The version the file belongs to, of type <c>backgroundAssetVersions</c>. This relationship
    /// is required.
    /// </summary>
    [JsonPropertyName("backgroundAssetVersion")]
    public required RelationshipDeclaration BackgroundAssetVersion { get; set; }
}
