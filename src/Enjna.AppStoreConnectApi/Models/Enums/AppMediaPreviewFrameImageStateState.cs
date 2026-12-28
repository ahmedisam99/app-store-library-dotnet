using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// The stage the preview frame of a video reached.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appmediapreviewframeimagestate"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppMediaPreviewFrameImageStateState>))]
public enum AppMediaPreviewFrameImageStateState
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// App Store Connect is generating the preview frame.
    /// </summary>
    [EnumMember(Value = "PROCESSING")]
    Processing,

    /// <summary>
    /// App Store Connect generated the preview frame.
    /// </summary>
    [EnumMember(Value = "COMPLETE")]
    Complete,

    /// <summary>
    /// App Store Connect couldn't generate the preview frame. Read <c>errors</c> to find out why.
    /// </summary>
    [EnumMember(Value = "FAILED")]
    Failed
}
