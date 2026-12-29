using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that reserves an App Store review attachment.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstorereviewattachmentcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppStoreReviewAttachmentCreateRequestDataRelationships
{
    /// <summary>
    /// The review detail the attachment belongs to, of type <c>appStoreReviewDetails</c>. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("appStoreReviewDetail")]
    public required RelationshipDeclaration AppStoreReviewDetail { get; set; }
}
