using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates a nomination.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/nominationcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class NominationCreateRequestDataAttributes
{
    /// <summary>
    /// Whether to send the nomination to Apple now. Set this to <c>false</c> to keep it as a draft.
    /// This attribute is required.
    /// </summary>
    [JsonPropertyName("submitted")]
    public required bool Submitted { get; set; }

    /// <summary>
    /// Your own name for the nomination, up to 60 characters. This attribute is required.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// What is new. This attribute is required.
    /// </summary>
    [JsonPropertyName("type")]
    public required NominationType Type { get; set; }

    /// <summary>
    /// What is coming and why it matters, for the App Store editors. Up to 1,000 characters. This
    /// attribute is required.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description { get; set; }

    /// <summary>
    /// When it comes out, or the first day it could. Apple recommends at least three weeks from
    /// now. This attribute is required.
    /// </summary>
    [JsonPropertyName("publishStartDate")]
    public required DateTimeOffset PublishStartDate { get; set; }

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
}
