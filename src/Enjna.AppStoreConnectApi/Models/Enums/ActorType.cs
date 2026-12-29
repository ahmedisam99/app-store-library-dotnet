using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// What did something in App Store Connect.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/actor/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<ActorType>))]
public enum ActorType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// A person on your team.
    /// </summary>
    [EnumMember(Value = "USER")]
    User,

    /// <summary>
    /// An API key.
    /// </summary>
    [EnumMember(Value = "API_KEY")]
    ApiKey,

    /// <summary>
    /// Xcode Cloud.
    /// </summary>
    [EnumMember(Value = "XCODE_CLOUD")]
    XcodeCloud,

    /// <summary>
    /// Apple.
    /// </summary>
    [EnumMember(Value = "APPLE")]
    Apple
}
