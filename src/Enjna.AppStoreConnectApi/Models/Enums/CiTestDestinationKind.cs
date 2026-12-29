using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// What tests run on.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/citestdestinationkind"/>
[JsonConverter(typeof(JsonEnumMemberConverter<CiTestDestinationKind>))]
public enum CiTestDestinationKind
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// A simulated device.
    /// </summary>
    [EnumMember(Value = "SIMULATOR")]
    Simulator,

    /// <summary>
    /// A Mac.
    /// </summary>
    [EnumMember(Value = "MAC")]
    Mac
}
