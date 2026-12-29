using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// What a nomination is about.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/nomination/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<NominationType>))]
public enum NominationType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// A new app, or its pre-order.
    /// </summary>
    [EnumMember(Value = "APP_LAUNCH")]
    AppLaunch,

    /// <summary>
    /// New features, or another big update.
    /// </summary>
    [EnumMember(Value = "APP_ENHANCEMENTS")]
    AppEnhancements,

    /// <summary>
    /// New content, offers or events.
    /// </summary>
    [EnumMember(Value = "NEW_CONTENT")]
    NewContent
}
