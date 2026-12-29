using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an App Store Version Experiments resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionexperimentv2/attributes-data.dictionary"/>
public sealed class AppStoreVersionExperimentV2Attributes
{
    /// <summary>
    /// The name that you know the experiment by in App Store Connect and App Analytics, up to 64
    /// characters.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The platform of the product page that the experiment tests.
    /// </summary>
    [JsonPropertyName("platform")]
    public Platform? Platform { get; set; }

    /// <summary>
    /// The percentage of people who see a treatment instead of the product page. The treatments
    /// share it, so with 30 and three treatments, 10% of people see each one.
    /// </summary>
    [JsonPropertyName("trafficProportion")]
    public int? TrafficProportion { get; set; }

    /// <summary>
    /// Where the experiment sits in the App Review workflow, or how it ended.
    /// </summary>
    [JsonPropertyName("state")]
    public AppStoreVersionExperimentState? State { get; set; }

    /// <summary>
    /// Whether App Review has to approve the experiment before you can start it. It doesn't have to
    /// when the treatments only change the app icon, or the order of what is already on the App
    /// Store.
    /// </summary>
    [JsonPropertyName("reviewRequired")]
    public bool? ReviewRequired { get; set; }

    /// <summary>
    /// When the experiment started, or <c>null</c> if it hasn't.
    /// </summary>
    [JsonPropertyName("startDate")]
    public DateTimeOffset? StartDate { get; set; }

    /// <summary>
    /// When the experiment ends or ended. Apple doesn't say which of the two it is while the
    /// experiment runs.
    /// </summary>
    [JsonPropertyName("endDate")]
    public DateTimeOffset? EndDate { get; set; }
}
