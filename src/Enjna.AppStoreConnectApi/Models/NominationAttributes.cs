using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Nominations resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/nomination/attributes-data.dictionary"/>
public sealed class NominationAttributes
{
    /// <summary>
    /// Your own name for the nomination, up to 60 characters.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// What is new.
    /// </summary>
    [JsonPropertyName("type")]
    public NominationType? Type { get; set; }

    /// <summary>
    /// Whether Apple has the nomination.
    /// </summary>
    [JsonPropertyName("state")]
    public NominationState? State { get; set; }

    /// <summary>
    /// What is coming and why it matters, for the App Store editors. Up to 1,000 characters.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// When it comes out, or the first day it could. Apple recommends at least three weeks from
    /// now.
    /// </summary>
    [JsonPropertyName("publishStartDate")]
    public DateTimeOffset? PublishStartDate { get; set; }

    /// <summary>
    /// The last day it could come out, if you don't know the exact one.
    /// </summary>
    [JsonPropertyName("publishEndDate")]
    public DateTimeOffset? PublishEndDate { get; set; }

    /// <summary>
    /// The kinds of device it is for.
    /// </summary>
    [JsonPropertyName("deviceFamilies")]
    public DeviceFamily[]? DeviceFamilies { get; set; }

    /// <summary>
    /// The languages it is in, such as <c>en-US</c>.
    /// </summary>
    [JsonPropertyName("locales")]
    public string[]? Locales { get; set; }

    /// <summary>
    /// Whether you plan an in-app event for it.
    /// </summary>
    [JsonPropertyName("hasInAppEvents")]
    public bool? HasInAppEvents { get; set; }

    /// <summary>
    /// Whether it comes out in some countries or regions first.
    /// </summary>
    [JsonPropertyName("launchInSelectMarketsFirst")]
    public bool? LaunchInSelectMarketsFirst { get; set; }

    /// <summary>
    /// Whether people can order the app before it comes out.
    /// </summary>
    [JsonPropertyName("preOrderEnabled")]
    public bool? PreOrderEnabled { get; set; }

    /// <summary>
    /// The URLs of anything that helps the editors, such as art or a TestFlight public link. Up to
    /// five.
    /// </summary>
    [JsonPropertyName("supplementalMaterialsUris")]
    public string[]? SupplementalMaterialsUris { get; set; }

    /// <summary>
    /// Anything else that sets the app or your team apart. Up to 500 characters.
    /// </summary>
    [JsonPropertyName("notes")]
    public string? Notes { get; set; }

    /// <summary>
    /// When the nomination was created.
    /// </summary>
    [JsonPropertyName("createdDate")]
    public DateTimeOffset? CreatedDate { get; set; }

    /// <summary>
    /// When someone last changed the nomination.
    /// </summary>
    [JsonPropertyName("lastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; set; }

    /// <summary>
    /// When the nomination was submitted.
    /// </summary>
    [JsonPropertyName("submittedDate")]
    public DateTimeOffset? SubmittedDate { get; set; }
}
