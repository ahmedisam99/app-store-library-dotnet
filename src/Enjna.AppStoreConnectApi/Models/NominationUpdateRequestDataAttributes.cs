using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes, submits or archives a nomination.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/nominationupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class NominationUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// Set this to <c>true</c> to send a draft to Apple. Apple doesn't say whether <c>false</c>
    /// takes a submitted nomination back.
    /// </summary>
    [JsonPropertyName("submitted")]
    public bool? Submitted { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Set this to <c>true</c> to archive the nomination, which you can't undo.
    /// </summary>
    [JsonPropertyName("archived")]
    public bool? Archived { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Your own name for the nomination, up to 60 characters.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// What is new. You can't change it once the nomination is submitted.
    /// </summary>
    [JsonPropertyName("type")]
    public NominationType? Type { get => Get<NominationType?>(); set => Set(value); }

    /// <summary>
    /// What is coming and why it matters, for the App Store editors. Up to 1,000 characters.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// When it comes out, or the first day it could. Apple recommends at least three weeks from
    /// now.
    /// </summary>
    [JsonPropertyName("publishStartDate")]
    public DateTimeOffset? PublishStartDate { get => Get<DateTimeOffset?>(); set => Set(value); }

    /// <summary>
    /// The last day it could come out, if you don't know the exact one.
    /// </summary>
    [JsonPropertyName("publishEndDate")]
    public DateTimeOffset? PublishEndDate { get => Get<DateTimeOffset?>(); set => Set(value); }

    /// <summary>
    /// The kinds of device it is for.
    /// </summary>
    [JsonPropertyName("deviceFamilies")]
    public DeviceFamily[]? DeviceFamilies { get => Get<DeviceFamily[]?>(); set => Set(value); }

    /// <summary>
    /// The languages it is in, such as <c>en-US</c>.
    /// </summary>
    [JsonPropertyName("locales")]
    public string[]? Locales { get => Get<string[]?>(); set => Set(value); }

    /// <summary>
    /// Whether you plan an in-app event for it.
    /// </summary>
    [JsonPropertyName("hasInAppEvents")]
    public bool? HasInAppEvents { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Whether it comes out in some countries or regions first.
    /// </summary>
    [JsonPropertyName("launchInSelectMarketsFirst")]
    public bool? LaunchInSelectMarketsFirst { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Whether people can order the app before it comes out.
    /// </summary>
    [JsonPropertyName("preOrderEnabled")]
    public bool? PreOrderEnabled { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// The URLs of anything that helps the editors, such as art or a TestFlight public link. Up to
    /// five.
    /// </summary>
    [JsonPropertyName("supplementalMaterialsUris")]
    public string[]? SupplementalMaterialsUris { get => Get<string[]?>(); set => Set(value); }

    /// <summary>
    /// Anything else that sets the app or your team apart. Up to 500 characters.
    /// </summary>
    [JsonPropertyName("notes")]
    public string? Notes { get => Get<string?>(); set => Set(value); }
}
