using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that reserves a file of a build upload.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/builduploadfilecreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class BuildUploadFileCreateRequestDataRelationships
{
    /// <summary>
    /// The build upload the file belongs to, of type <c>buildUploads</c>. This relationship is
    /// required.
    /// </summary>
    [JsonPropertyName("buildUpload")]
    public required RelationshipDeclaration BuildUpload { get; set; }
}
