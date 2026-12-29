using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that reserves an App Store review attachment.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstorereviewattachmentcreaterequest/data-data.dictionary"/>
public sealed class AppStoreReviewAttachmentCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appStoreReviewAttachments</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appStoreReviewAttachments";

    /// <summary>
    /// The attributes that describe the App Store review attachment to reserve. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppStoreReviewAttachmentCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppStoreReviewAttachmentCreateRequestDataRelationships Relationships { get; set; }
}
