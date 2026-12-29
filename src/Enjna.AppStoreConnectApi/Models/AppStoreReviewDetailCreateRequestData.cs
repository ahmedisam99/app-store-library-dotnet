using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates an App Store review detail.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstorereviewdetailcreaterequest/data-data.dictionary"/>
public sealed class AppStoreReviewDetailCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appStoreReviewDetails</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appStoreReviewDetails";

    /// <summary>
    /// The attributes that describe the App Store review detail to create.
    /// </summary>
    [JsonPropertyName("attributes")]
    public AppStoreReviewDetailCreateRequestDataAttributes? Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppStoreReviewDetailCreateRequestDataRelationships Relationships { get; set; }
}
