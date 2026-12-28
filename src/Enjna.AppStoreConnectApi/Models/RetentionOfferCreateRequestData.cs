using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a retention offer.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/retentionoffercreaterequest/data-data.dictionary"/>
public sealed class RetentionOfferCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>retentionOffers</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "retentionOffers";

    /// <summary>
    /// The attributes that describe the request. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required RetentionOfferCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required RetentionOfferCreateRequestDataRelationships Relationships { get; set; }
}
