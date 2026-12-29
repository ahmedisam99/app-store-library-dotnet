using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// How far a build, or one of its actions, is.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ciexecutionprogress"/>
[JsonConverter(typeof(JsonEnumMemberConverter<CiExecutionProgress>))]
public enum CiExecutionProgress
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// It hasn't started.
    /// </summary>
    [EnumMember(Value = "PENDING")]
    Pending,

    /// <summary>
    /// It is running.
    /// </summary>
    [EnumMember(Value = "RUNNING")]
    Running,

    /// <summary>
    /// It is done, which doesn't mean that it succeeded.
    /// </summary>
    [EnumMember(Value = "COMPLETE")]
    Complete
}
