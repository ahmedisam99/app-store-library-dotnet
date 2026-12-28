using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// How far App Store Connect got with generating the preview frame of a video, and anything it
/// flagged on the way.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appmediapreviewframeimagestate"/>
public sealed class AppMediaPreviewFrameImageState
{
    /// <summary>
    /// The stage the preview frame reached.
    /// </summary>
    [JsonPropertyName("state")]
    public AppMediaPreviewFrameImageStateState? State { get; set; }

    /// <summary>
    /// The problems that stopped App Store Connect from generating the preview frame.
    /// </summary>
    [JsonPropertyName("errors")]
    public AppMediaStateError[]? Errors { get; set; }

    /// <summary>
    /// The problems App Store Connect generated the preview frame in spite of.
    /// </summary>
    [JsonPropertyName("warnings")]
    public AppMediaStateError[]? Warnings { get; set; }
}
