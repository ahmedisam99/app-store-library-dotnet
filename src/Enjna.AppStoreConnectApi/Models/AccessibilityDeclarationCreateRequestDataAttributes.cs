using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates a draft of an accessibility declaration.
/// </summary>
/// <remarks>
/// A feature you leave out counts as one the app doesn't support. Before you declare one, people
/// have to be able to do all the common tasks of the app with it, and App Store Connect Help has
/// criteria for each.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/accessibilitydeclarationcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AccessibilityDeclarationCreateRequestDataAttributes
{
    /// <summary>
    /// The kind of device the declaration is about. You can't change it later. This attribute is
    /// required.
    /// </summary>
    [JsonPropertyName("deviceFamily")]
    public required DeviceFamily DeviceFamily { get; set; }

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
