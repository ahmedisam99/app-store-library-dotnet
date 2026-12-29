using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Why a build was canceled.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cibuildrun/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<CiBuildRunCancelReason>))]
public enum CiBuildRunCancelReason
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// A newer build of the workflow replaced it.
    /// </summary>
    [EnumMember(Value = "AUTOMATICALLY_BY_NEWER_BUILD")]
    AutomaticallyByNewerBuild,

    /// <summary>
    /// Someone canceled it.
    /// </summary>
    [EnumMember(Value = "MANUALLY_BY_USER")]
    ManuallyByUser
}
