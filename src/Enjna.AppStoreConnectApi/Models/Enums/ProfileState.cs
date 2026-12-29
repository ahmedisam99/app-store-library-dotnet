using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Whether you can sign an app with a provisioning profile.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/profile/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<ProfileState>))]
public enum ProfileState
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// You can.
    /// </summary>
    [EnumMember(Value = "ACTIVE")]
    Active,

    /// <summary>
    /// You can't, since something the profile has changed or is gone, such as a revoked certificate
    /// or a disabled device. Create another one.
    /// </summary>
    [EnumMember(Value = "INVALID")]
    Invalid
}
