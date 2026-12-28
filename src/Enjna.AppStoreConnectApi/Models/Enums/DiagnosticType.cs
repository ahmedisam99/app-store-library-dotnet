using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// The kind of problem a diagnostic signature describes.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/diagnosticsignature/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<DiagnosticType>))]
public enum DiagnosticType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The app writes too much to disk.
    /// </summary>
    [EnumMember(Value = "DISK_WRITES")]
    DiskWrites,

    /// <summary>
    /// The app stops responding.
    /// </summary>
    [EnumMember(Value = "HANGS")]
    Hangs,

    /// <summary>
    /// The app is slow to launch.
    /// </summary>
    [EnumMember(Value = "LAUNCHES")]
    Launches
}
