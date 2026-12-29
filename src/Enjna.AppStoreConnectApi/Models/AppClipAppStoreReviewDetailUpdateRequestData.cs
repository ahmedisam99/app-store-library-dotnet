using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes how App Review can try an App Clip.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipappstorereviewdetailupdaterequest/data-data.dictionary"/>
public sealed class AppClipAppStoreReviewDetailUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appClipAppStoreReviewDetails</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appClipAppStoreReviewDetails";

    /// <summary>
    /// The opaque resource ID of the review detail to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppClipAppStoreReviewDetailUpdateRequestDataAttributes Attributes { get; set; }
}
