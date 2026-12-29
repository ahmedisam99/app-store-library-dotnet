using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// How many options of a setting can be on. Apple doesn't describe the values.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/capabilitysetting"/>
[JsonConverter(typeof(JsonEnumMemberConverter<CapabilitySettingAllowedInstances>))]
public enum CapabilitySettingAllowedInstances
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// An entry.
    /// </summary>
    [EnumMember(Value = "ENTRY")]
    Entry,

    /// <summary>
    /// A single option.
    /// </summary>
    [EnumMember(Value = "SINGLE")]
    Single,

    /// <summary>
    /// Several options.
    /// </summary>
    [EnumMember(Value = "MULTIPLE")]
    Multiple
}
