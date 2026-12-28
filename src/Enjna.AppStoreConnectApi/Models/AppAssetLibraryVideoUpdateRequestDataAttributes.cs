using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes an App Asset Library Videos resource or commits
/// its upload.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryvideoupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppAssetLibraryVideoUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// Set this to <c>true</c> to retire the video, so that it can't have new placements. Apple
    /// refuses it for a video that isn't approved.
    /// </summary>
    [JsonPropertyName("archived")]
    public bool? Archived { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// The timecode of the frame that represents the video before it plays, such as
    /// <c>00:00:03:00</c>. App Store Connect then generates a new
    /// <see cref="AppAssetLibraryVideoAttributes.PreviewFrameImage"/>.
    /// </summary>
    [JsonPropertyName("previewFrameTimeCode")]
    public string? PreviewFrameTimeCode { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// Your own name for the video, which helps you find it in the library.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public string? ReferenceName { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// Set this to <c>true</c> once you send every upload operation, to tell App Store Connect the
    /// file is complete. The commit takes no checksum, unlike that of an App Review screenshot.
    /// </summary>
    [JsonPropertyName("uploaded")]
    public bool? Uploaded { get => Get<bool?>(); set => Set(value); }
}
