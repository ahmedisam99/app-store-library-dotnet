using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that commits a file of a build upload.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/builduploadfileupdaterequest/data-data.dictionary"/>
public sealed class BuildUploadFileUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>buildUploadFiles</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "buildUploadFiles";

    /// <summary>
    /// The opaque resource ID of the file to commit. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required BuildUploadFileUpdateRequestDataAttributes Attributes { get; set; }
}
