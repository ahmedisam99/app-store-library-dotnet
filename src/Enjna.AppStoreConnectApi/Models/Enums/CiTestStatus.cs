using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// How a test ended.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/citeststatus"/>
[JsonConverter(typeof(JsonEnumMemberConverter<CiTestStatus>))]
public enum CiTestStatus
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// It passed.
    /// </summary>
    [EnumMember(Value = "SUCCESS")]
    Success,

    /// <summary>
    /// It failed.
    /// </summary>
    [EnumMember(Value = "FAILURE")]
    Failure,

    /// <summary>
    /// It passed in some runs and failed in others.
    /// </summary>
    [EnumMember(Value = "MIXED")]
    Mixed,

    /// <summary>
    /// It was skipped.
    /// </summary>
    [EnumMember(Value = "SKIPPED")]
    Skipped,

    /// <summary>
    /// It failed, and you marked it as expected to.
    /// </summary>
    [EnumMember(Value = "EXPECTED_FAILURE")]
    ExpectedFailure
}
