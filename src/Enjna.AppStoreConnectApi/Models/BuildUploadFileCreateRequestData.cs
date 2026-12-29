using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that reserves a file of a build upload.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/builduploadfilecreaterequest/data-data.dictionary"/>
public sealed class BuildUploadFileCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>buildUploadFiles</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "buildUploadFiles";

    /// <summary>
    /// The attributes to set. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required BuildUploadFileCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required BuildUploadFileCreateRequestDataRelationships Relationships { get; set; }
}
