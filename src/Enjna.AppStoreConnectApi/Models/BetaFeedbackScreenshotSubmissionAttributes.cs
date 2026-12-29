using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Beta Feedback Screenshot Submissions resource.
/// </summary>
/// <remarks>
/// This is personal data. It identifies a tester by their email address, and describes their
/// device.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betafeedbackscreenshotsubmission/attributes-data.dictionary"/>
public sealed class BetaFeedbackScreenshotSubmissionAttributes
{
    /// <summary>
    /// When the tester sent the feedback.
    /// </summary>
    [JsonPropertyName("createdDate")]
    public DateTimeOffset? CreatedDate { get; set; }

    /// <summary>
    /// What the tester wrote.
    /// </summary>
    [JsonPropertyName("comment")]
    public string? Comment { get; set; }

    /// <summary>
    /// The email address of the tester. App Store Connect has none for someone who joined through a
    /// public link, unless they gave one with this feedback.
    /// </summary>
    [JsonPropertyName("email")]
    public string? Email { get; set; }

    /// <summary>
    /// The model of the tester's device.
    /// </summary>
    [JsonPropertyName("deviceModel")]
    public string? DeviceModel { get; set; }

    /// <summary>
    /// The version of the operating system on the device.
    /// </summary>
    [JsonPropertyName("osVersion")]
    public string? OsVersion { get; set; }

    /// <summary>
    /// The language and region of the device.
    /// </summary>
    [JsonPropertyName("locale")]
    public string? Locale { get; set; }

    /// <summary>
    /// The time zone of the device.
    /// </summary>
    [JsonPropertyName("timeZone")]
    public string? TimeZone { get; set; }

    /// <summary>
    /// The kind of processor in the device.
    /// </summary>
    [JsonPropertyName("architecture")]
    public string? Architecture { get; set; }

    /// <summary>
    /// How the device was connected to the internet.
    /// </summary>
    [JsonPropertyName("connectionType")]
    public DeviceConnectionType? ConnectionType { get; set; }

    /// <summary>
    /// The Apple Watch paired with the device: its model and its version of watchOS.
    /// </summary>
    [JsonPropertyName("pairedAppleWatch")]
    public string? PairedAppleWatch { get; set; }

    /// <summary>
    /// How long the app had been open, in milliseconds.
    /// </summary>
    [JsonPropertyName("appUptimeInMilliseconds")]
    public long? AppUptimeInMilliseconds { get; set; }

    /// <summary>
    /// The free space on the device, in bytes.
    /// </summary>
    [JsonPropertyName("diskBytesAvailable")]
    public long? DiskBytesAvailable { get; set; }

    /// <summary>
    /// The size of the storage of the device, in bytes.
    /// </summary>
    [JsonPropertyName("diskBytesTotal")]
    public long? DiskBytesTotal { get; set; }

    /// <summary>
    /// The battery level of the device, in percent.
    /// </summary>
    [JsonPropertyName("batteryPercentage")]
    public int? BatteryPercentage { get; set; }

    /// <summary>
    /// The width of the screen, in points.
    /// </summary>
    [JsonPropertyName("screenWidthInPoints")]
    public int? ScreenWidthInPoints { get; set; }

    /// <summary>
    /// The height of the screen, in points.
    /// </summary>
    [JsonPropertyName("screenHeightInPoints")]
    public int? ScreenHeightInPoints { get; set; }

    /// <summary>
    /// The platform the app was built for. An iOS app can run on another one.
    /// </summary>
    [JsonPropertyName("appPlatform")]
    public Platform? AppPlatform { get; set; }

    /// <summary>
    /// The platform of the device.
    /// </summary>
    [JsonPropertyName("devicePlatform")]
    public Platform? DevicePlatform { get; set; }

    /// <summary>
    /// The kind of device.
    /// </summary>
    [JsonPropertyName("deviceFamily")]
    public DeviceFamily? DeviceFamily { get; set; }

    /// <summary>
    /// The ID of the bundle the feedback is about. Apple doesn't say whether that is a bundle ID or
    /// the resource ID of a build bundle.
    /// </summary>
    [JsonPropertyName("buildBundleId")]
    public string? BuildBundleId { get; set; }

    /// <summary>
    /// The screenshots, which show whatever was on the tester's screen.
    /// </summary>
    [JsonPropertyName("screenshots")]
    public BetaFeedbackScreenshotImage[]? Screenshots { get; set; }
}
