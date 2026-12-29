using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A screenshot that a tester sent from TestFlight.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betafeedbackscreenshotimage"/>
public sealed class BetaFeedbackScreenshotImage
{
    /// <summary>
    /// The URL to download the image from, until it expires. Don't share it, since it leads to a
    /// tester's screen.
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>
    /// The width of the image.
    /// </summary>
    [JsonPropertyName("width")]
    public int? Width { get; set; }

    /// <summary>
    /// The height of the image.
    /// </summary>
    [JsonPropertyName("height")]
    public int? Height { get; set; }

    /// <summary>
    /// When the URL expires. Read the feedback again for a new one.
    /// </summary>
    [JsonPropertyName("expirationDate")]
    public DateTimeOffset? ExpirationDate { get; set; }
}
