using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// How far the upload of an asset pack version got.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/backgroundassetversionstate"/>
[JsonConverter(typeof(JsonEnumMemberConverter<BackgroundAssetVersionState>))]
public enum BackgroundAssetVersionState
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// App Store Connect is waiting for the file.
    /// </summary>
    [EnumMember(Value = "AWAITING_UPLOAD")]
    AwaitingUpload,

    /// <summary>
    /// App Store Connect is processing the file. If that takes more than 24 hours, there may be a
    /// problem that only Apple can solve.
    /// </summary>
    [EnumMember(Value = "PROCESSING")]
    Processing,

    /// <summary>
    /// App Store Connect couldn't process the file. The state details say why. Solve that, and
    /// upload another version.
    /// </summary>
    [EnumMember(Value = "FAILED")]
    Failed,

    /// <summary>
    /// App Store Connect processed the file. The releases of the version say who gets it.
    /// </summary>
    [EnumMember(Value = "COMPLETE")]
    Complete
}
