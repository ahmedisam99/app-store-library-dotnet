using System.Collections.Generic;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Build Bundles resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/buildbundle/attributes-data.dictionary"/>
public sealed class BuildBundleAttributes
{
    /// <summary>
    /// The bundle ID of the binary.
    /// </summary>
    [JsonPropertyName("bundleId")]
    public string? BundleId { get; set; }

    /// <summary>
    /// Whether the binary is the app, an App Clip or an Apple Watch app.
    /// </summary>
    [JsonPropertyName("bundleType")]
    public BuildBundleType? BundleType { get; set; }

    /// <summary>
    /// The build of the SDK you made the binary with.
    /// </summary>
    [JsonPropertyName("sdkBuild")]
    public string? SdkBuild { get; set; }

    /// <summary>
    /// The build of the operating system you made the binary with.
    /// </summary>
    [JsonPropertyName("platformBuild")]
    public string? PlatformBuild { get; set; }

    /// <summary>
    /// The name of the bundle.
    /// </summary>
    [JsonPropertyName("fileName")]
    public string? FileName { get; set; }

    /// <summary>
    /// Whether the binary works with SiriKit.
    /// </summary>
    [JsonPropertyName("hasSirikit")]
    public bool? HasSirikit { get; set; }

    /// <summary>
    /// Whether the bundle has on-demand resources.
    /// </summary>
    [JsonPropertyName("hasOnDemandResources")]
    public bool? HasOnDemandResources { get; set; }

    /// <summary>
    /// Whether the bundle has a pre-rendered app icon.
    /// </summary>
    [JsonPropertyName("hasPrerenderedIcon")]
    public bool? HasPrerenderedIcon { get; set; }

    /// <summary>
    /// Whether the binary uses location services.
    /// </summary>
    [JsonPropertyName("usesLocationServices")]
    public bool? UsesLocationServices { get; set; }

    /// <summary>
    /// Whether an iOS app in the bundle can be on the Mac App Store.
    /// </summary>
    [JsonPropertyName("isIosBuildMacAppStoreCompatible")]
    public bool? IsIosBuildMacAppStoreCompatible { get; set; }

    /// <summary>
    /// Whether the bundle has the symbols that make its crash reports readable.
    /// </summary>
    [JsonPropertyName("includesSymbols")]
    public bool? IncludesSymbols { get; set; }

    /// <summary>
    /// The URL of the symbol file of the binary.
    /// </summary>
    [JsonPropertyName("dSYMUrl")]
    public string? DSymUrl { get; set; }

    /// <summary>
    /// The CPU architectures the binary supports.
    /// </summary>
    [JsonPropertyName("supportedArchitectures")]
    public string[]? SupportedArchitectures { get; set; }

    /// <summary>
    /// The capabilities a device needs to run the binary.
    /// </summary>
    [JsonPropertyName("requiredCapabilities")]
    public string[]? RequiredCapabilities { get; set; }

    /// <summary>
    /// The protocols the binary uses to talk to external accessories.
    /// </summary>
    [JsonPropertyName("deviceProtocols")]
    public string[]? DeviceProtocols { get; set; }

    /// <summary>
    /// The languages the binary is localized in.
    /// </summary>
    [JsonPropertyName("locales")]
    public string[]? Locales { get; set; }

    /// <summary>
    /// The entitlements of each executable in the bundle, by the path of the executable and then by
    /// the entitlement.
    /// </summary>
    [JsonPropertyName("entitlements")]
    public Dictionary<string, Dictionary<string, string>>? Entitlements { get; set; }

    /// <summary>
    /// The <c>BADownloadAllowance</c> of the bundle, which is about its background assets. Apple
    /// doesn't describe it here.
    /// </summary>
    [JsonPropertyName("baDownloadAllowance")]
    public long? BaDownloadAllowance { get; set; }

    /// <summary>
    /// The <c>BAMaxInstallSize</c> of the bundle, which is about its background assets. Apple
    /// doesn't describe it here.
    /// </summary>
    [JsonPropertyName("baMaxInstallSize")]
    public long? BaMaxInstallSize { get; set; }

    /// <summary>
    /// The oldest version of the operating system the binary runs on.
    /// </summary>
    [JsonPropertyName("minimumOsVersion")]
    public string? MinimumOsVersion { get; set; }
}
