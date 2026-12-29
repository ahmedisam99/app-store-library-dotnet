using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that applies a treatment to an App Store version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionpromotioncreaterequest/data-data.dictionary"/>
public sealed class AppStoreVersionPromotionCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appStoreVersionPromotions</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appStoreVersionPromotions";

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppStoreVersionPromotionCreateRequestDataRelationships Relationships { get; set; }
}
