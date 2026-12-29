using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// How far the upload of a build got.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/builduploadstate"/>
[JsonConverter(typeof(JsonEnumMemberConverter<BuildUploadState>))]
public enum BuildUploadState
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// App Store Connect is waiting for the files.
    /// </summary>
    [EnumMember(Value = "AWAITING_UPLOAD")]
    AwaitingUpload,

    /// <summary>
    /// App Store Connect is processing the build. If that takes more than 24 hours, there may be a
    /// problem that only Apple can solve.
    /// </summary>
    [EnumMember(Value = "PROCESSING")]
    Processing,

    /// <summary>
    /// App Store Connect couldn't process the build. The errors say why. The next upload can have
    /// the same build number.
    /// </summary>
    [EnumMember(Value = "FAILED")]
    Failed,

    /// <summary>
    /// App Store Connect processed the build, and it is ready for testing.
    /// </summary>
    [EnumMember(Value = "COMPLETE")]
    Complete
}
