using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to reserve an App Store review attachment before you upload the file.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstorereviewattachmentcreaterequest"/>
public sealed class AppStoreReviewAttachmentCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppStoreReviewAttachmentCreateRequestData Data { get; set; }
}
