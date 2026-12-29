using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// What an action of a workflow does.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ciactiontype"/>
[JsonConverter(typeof(JsonEnumMemberConverter<CiActionType>))]
public enum CiActionType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Builds the scheme.
    /// </summary>
    [EnumMember(Value = "BUILD")]
    Build,

    /// <summary>
    /// Analyzes the code.
    /// </summary>
    [EnumMember(Value = "ANALYZE")]
    Analyze,

    /// <summary>
    /// Builds the scheme and runs its tests.
    /// </summary>
    [EnumMember(Value = "TEST")]
    Test,

    /// <summary>
    /// Archives the scheme, which TestFlight and the App Store need.
    /// </summary>
    [EnumMember(Value = "ARCHIVE")]
    Archive
}
