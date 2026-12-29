using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes or publishes a draft of an accessibility
/// declaration.
/// </summary>
/// <remarks>
/// Apple says that a feature you leave out of a change goes back to <c>false</c>, so send every
/// feature the app supports. To publish, its guide sends <see cref="Publish"/> alone.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/accessibilitydeclarationupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AccessibilityDeclarationUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// Set this to <c>true</c> to show the declaration to everyone on the App Store. You can't take
    /// it back, only publish another one in its place.
    /// </summary>
    [JsonPropertyName("publish")]
    public bool? Publish { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Whether people can use the app with VoiceOver, through gestures, braille and speech.
    /// </summary>
    [JsonPropertyName("supportsVoiceover")]
    public bool? SupportsVoiceover { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Whether people can use the app with their voice. Apple TV and Apple Watch don't have this
    /// one.
    /// </summary>
    [JsonPropertyName("supportsVoiceControl")]
    public bool? SupportsVoiceControl { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Whether people can make the text at least twice as large. The Mac doesn't have this one.
    /// </summary>
    [JsonPropertyName("supportsLargerText")]
    public bool? SupportsLargerText { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Whether text and icons stand out enough from what is behind them, or people can make them.
    /// </summary>
    [JsonPropertyName("supportsSufficientContrast")]
    public bool? SupportsSufficientContrast { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Whether people can use the app in dark colors.
    /// </summary>
    [JsonPropertyName("supportsDarkInterface")]
    public bool? SupportsDarkInterface { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Whether the app says what matters with shapes or text too, and not only with color.
    /// </summary>
    [JsonPropertyName("supportsDifferentiateWithoutColorAlone")]
    public bool? SupportsDifferentiateWithoutColorAlone { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Whether the app changes or leaves out the animations that can make people feel sick.
    /// </summary>
    [JsonPropertyName("supportsReducedMotion")]
    public bool? SupportsReducedMotion { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Whether videos and audio have captions, for speech and for the sounds that matter.
    /// </summary>
    [JsonPropertyName("supportsCaptions")]
    public bool? SupportsCaptions { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Whether videos have a spoken description of what they show.
    /// </summary>
    [JsonPropertyName("supportsAudioDescriptions")]
    public bool? SupportsAudioDescriptions { get => Get<bool?>(); set => Set(value); }
}
