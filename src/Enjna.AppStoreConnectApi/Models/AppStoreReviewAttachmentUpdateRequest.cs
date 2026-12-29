using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to commit an App Store review attachment once you finish uploading the
/// file.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstorereviewattachmentupdaterequest"/>
public sealed class AppStoreReviewAttachmentUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppStoreReviewAttachmentUpdateRequestData Data { get; set; }
}
