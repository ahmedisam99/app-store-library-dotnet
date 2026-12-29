using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// What kind of issue it is.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ciissue/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<CiIssueType>))]
public enum CiIssueType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// A warning from analyzing the code.
    /// </summary>
    [EnumMember(Value = "ANALYZER_WARNING")]
    AnalyzerWarning,

    /// <summary>
    /// An error.
    /// </summary>
    [EnumMember(Value = "ERROR")]
    Error,

    /// <summary>
    /// A failed test.
    /// </summary>
    [EnumMember(Value = "TEST_FAILURE")]
    TestFailure,

    /// <summary>
    /// A warning.
    /// </summary>
    [EnumMember(Value = "WARNING")]
    Warning
}
