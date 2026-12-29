using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that reserves an App Store review attachment.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstorereviewattachmentcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppStoreReviewAttachmentCreateRequestDataAttributes
{
    /// <summary>
    /// The size of the attachment, in bytes. App Store Connect uses it to decide how to split the
    /// upload. This attribute is required.
    /// </summary>
    [JsonPropertyName("fileSize")]
    public required long FileSize { get; set; }

    /// <summary>
    /// The name of the attachment you are about to upload, including its extension. This attribute
    /// is required.
    /// </summary>
    [JsonPropertyName("fileName")]
    public required string FileName { get; set; }
}
