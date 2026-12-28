using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// How the impact of a signature changed in the current version of the app compared with previous
/// versions.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/diagnosticinsightdirection"/>
[JsonConverter(typeof(JsonEnumMemberConverter<DiagnosticInsightDirection>))]
public enum DiagnosticInsightDirection
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The impact grew, so the signature regressed.
    /// </summary>
    [EnumMember(Value = "UP")]
    Up,

    /// <summary>
    /// The impact shrank, so the signature improved.
    /// </summary>
    [EnumMember(Value = "DOWN")]
    Down,

    /// <summary>
    /// The impact didn't change significantly.
    /// </summary>
    [EnumMember(Value = "UNDEFINED")]
    Undefined
}
