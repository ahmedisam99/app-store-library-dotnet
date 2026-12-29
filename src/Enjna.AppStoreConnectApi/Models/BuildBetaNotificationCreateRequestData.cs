using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that notifies the testers of a build.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/buildbetanotificationcreaterequest/data-data.dictionary"/>
public sealed class BuildBetaNotificationCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>buildBetaNotifications</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "buildBetaNotifications";

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required BuildBetaNotificationCreateRequestDataRelationships Relationships { get; set; }
}
