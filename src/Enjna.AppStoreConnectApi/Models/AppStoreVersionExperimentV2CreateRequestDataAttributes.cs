using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates an App Store version experiment.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionexperimentv2createrequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppStoreVersionExperimentV2CreateRequestDataAttributes
{
    /// <summary>
    /// The name that you know the experiment by in App Store Connect and App Analytics, up to 64
    /// characters. This attribute is required.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// The platform of the product page to test. App Store Connect Help describes experiments only
    /// for iOS and iPadOS apps. This attribute is required.
    /// </summary>
    [JsonPropertyName("platform")]
    public required Platform Platform { get; set; }

    /// <summary>
    /// The percentage of people who see a treatment instead of the product page. The treatments
    /// share it, so with 30 and three treatments, 10% of people see each one. This attribute is
    /// required.
    /// </summary>
    [JsonPropertyName("trafficProportion")]
    public required int TrafficProportion { get; set; }
}
