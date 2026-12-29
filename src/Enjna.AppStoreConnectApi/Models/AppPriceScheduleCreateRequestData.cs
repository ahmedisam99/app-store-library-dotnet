using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that sets the price schedule of an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/apppriceschedulecreaterequest/data-data.dictionary"/>
public sealed class AppPriceScheduleCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appPriceSchedules</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appPriceSchedules";

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppPriceScheduleCreateRequestDataRelationships Relationships { get; set; }
}
