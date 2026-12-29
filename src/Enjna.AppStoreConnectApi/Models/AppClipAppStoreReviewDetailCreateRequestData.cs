using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that tells App Review how to try an App Clip.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipappstorereviewdetailcreaterequest/data-data.dictionary"/>
public sealed class AppClipAppStoreReviewDetailCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appClipAppStoreReviewDetails</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appClipAppStoreReviewDetails";

    /// <summary>
    /// The attributes that describe the review detail. This member is required, since it has
    /// nothing to tell App Review without the links.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppClipAppStoreReviewDetailCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppClipAppStoreReviewDetailCreateRequestDataRelationships Relationships { get; set; }
}
