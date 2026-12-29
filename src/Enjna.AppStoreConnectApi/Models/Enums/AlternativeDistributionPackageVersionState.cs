using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Whether a version of an alternative distribution package is the current one.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/alternativedistributionpackageversion/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AlternativeDistributionPackageVersionState>))]
public enum AlternativeDistributionPackageVersionState
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// It is the current version, and you can download it.
    /// </summary>
    [EnumMember(Value = "COMPLETED")]
    Completed,

    /// <summary>
    /// A newer version of the package replaced it.
    /// </summary>
    [EnumMember(Value = "REPLACED")]
    Replaced
}
