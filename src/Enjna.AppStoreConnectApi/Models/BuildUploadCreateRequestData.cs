using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that starts the upload of a build.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/builduploadcreaterequest/data-data.dictionary"/>
public sealed class BuildUploadCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>buildUploads</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "buildUploads";

    /// <summary>
    /// The attributes to set. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required BuildUploadCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required BuildUploadCreateRequestDataRelationships Relationships { get; set; }
}
