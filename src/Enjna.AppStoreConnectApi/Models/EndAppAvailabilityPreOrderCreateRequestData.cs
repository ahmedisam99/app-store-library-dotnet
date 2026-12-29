using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that ends a pre-order.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/endappavailabilitypreordercreaterequest/data-data.dictionary"/>
public sealed class EndAppAvailabilityPreOrderCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>endAppAvailabilityPreOrders</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "endAppAvailabilityPreOrders";

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required EndAppAvailabilityPreOrderCreateRequestDataRelationships Relationships { get; set; }
}
