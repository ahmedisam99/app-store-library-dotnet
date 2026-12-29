using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an Accessibility Declarations resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/accessibilitydeclaration/attributes-data.dictionary"/>
public sealed class AccessibilityDeclarationAttributes
{
    /// <summary>
    /// The kind of device the declaration is about.
    /// </summary>
    [JsonPropertyName("deviceFamily")]
    public DeviceFamily? DeviceFamily { get; set; }

    /// <summary>
    /// Whether people see the declaration on the App Store.
    /// </summary>
    [JsonPropertyName("state")]
    public AccessibilityDeclarationState? State { get; set; }

    /// <summary>
    /// Whether people can use the app with VoiceOver, through gestures, braille and speech.
    /// </summary>
    [JsonPropertyName("supportsVoiceover")]
    public bool? SupportsVoiceover { get; set; }

    /// <summary>
    /// Whether people can use the app with their voice. Apple TV and Apple Watch don't have this
    /// one.
    /// </summary>
    [JsonPropertyName("supportsVoiceControl")]
    public bool? SupportsVoiceControl { get; set; }

    /// <summary>
    /// Whether people can make the text at least twice as large. The Mac doesn't have this one.
    /// </summary>
    [JsonPropertyName("supportsLargerText")]
    public bool? SupportsLargerText { get; set; }

    /// <summary>
    /// Whether text and icons stand out enough from what is behind them, or people can make them.
    /// </summary>
    [JsonPropertyName("supportsSufficientContrast")]
    public bool? SupportsSufficientContrast { get; set; }

    /// <summary>
    /// Whether people can use the app in dark colors.
    /// </summary>
    [JsonPropertyName("supportsDarkInterface")]
    public bool? SupportsDarkInterface { get; set; }

    /// <summary>
    /// Whether the app says what matters with shapes or text too, and not only with color.
    /// </summary>
    [JsonPropertyName("supportsDifferentiateWithoutColorAlone")]
    public bool? SupportsDifferentiateWithoutColorAlone { get; set; }

    /// <summary>
    /// Whether the app changes or leaves out the animations that can make people feel sick.
    /// </summary>
    [JsonPropertyName("supportsReducedMotion")]
    public bool? SupportsReducedMotion { get; set; }

    /// <summary>
    /// Whether videos and audio have captions, for speech and for the sounds that matter.
    /// </summary>
    [JsonPropertyName("supportsCaptions")]
    public bool? SupportsCaptions { get; set; }

    /// <summary>
    /// Whether videos have a spoken description of what they show.
    /// </summary>
    [JsonPropertyName("supportsAudioDescriptions")]
    public bool? SupportsAudioDescriptions { get; set; }
}
