using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that commits an In-App Purchase App Store Review
/// Screenshots resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/inapppurchaseappstorereviewscreenshotupdaterequest/data-data.dictionary"/>
public sealed class InAppPurchaseAppStoreReviewScreenshotUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>inAppPurchaseAppStoreReviewScreenshots</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "inAppPurchaseAppStoreReviewScreenshots";

    /// <summary>
    /// The opaque resource ID of the screenshot to commit. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change.
    /// </summary>
    [JsonPropertyName("attributes")]
    public InAppPurchaseAppStoreReviewScreenshotUpdateRequestDataAttributes? Attributes { get; set; }
}
