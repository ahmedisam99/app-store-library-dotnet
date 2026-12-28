using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// The kind of analysis a diagnostic insight holds.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/diagnosticinsighttype"/>
[JsonConverter(typeof(JsonEnumMemberConverter<DiagnosticInsightType>))]
public enum DiagnosticInsightType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// How the impact of the signature changed between the current version of the app and previous
    /// ones.
    /// </summary>
    [EnumMember(Value = "TREND")]
    Trend
}
