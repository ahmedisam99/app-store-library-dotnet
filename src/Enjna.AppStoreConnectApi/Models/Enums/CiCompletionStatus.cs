using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// How a build, or one of its actions, ended.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cicompletionstatus"/>
[JsonConverter(typeof(JsonEnumMemberConverter<CiCompletionStatus>))]
public enum CiCompletionStatus
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// It succeeded.
    /// </summary>
    [EnumMember(Value = "SUCCEEDED")]
    Succeeded,

    /// <summary>
    /// It failed, for example because a test did.
    /// </summary>
    [EnumMember(Value = "FAILED")]
    Failed,

    /// <summary>
    /// Xcode Cloud had an internal error.
    /// </summary>
    [EnumMember(Value = "ERRORED")]
    Errored,

    /// <summary>
    /// Someone canceled it, or a newer build did.
    /// </summary>
    [EnumMember(Value = "CANCELED")]
    Canceled,

    /// <summary>
    /// Xcode Cloud skipped it, for example because of a newer build.
    /// </summary>
    [EnumMember(Value = "SKIPPED")]
    Skipped
}
