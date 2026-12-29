using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes a beta app review detail.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaappreviewdetailupdaterequest/data-data.dictionary"/>
public sealed class BetaAppReviewDetailUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>betaAppReviewDetails</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "betaAppReviewDetails";

    /// <summary>
    /// The opaque resource ID of the review detail to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required BetaAppReviewDetailUpdateRequestDataAttributes Attributes { get; set; }
}
