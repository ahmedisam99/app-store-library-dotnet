using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that commits an App Store review attachment.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstorereviewattachmentupdaterequest/data-data.dictionary"/>
public sealed class AppStoreReviewAttachmentUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appStoreReviewAttachments</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appStoreReviewAttachments";

    /// <summary>
    /// The opaque resource ID of the App Store review attachment to commit. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes that commit the upload. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppStoreReviewAttachmentUpdateRequestDataAttributes Attributes { get; set; }
}
