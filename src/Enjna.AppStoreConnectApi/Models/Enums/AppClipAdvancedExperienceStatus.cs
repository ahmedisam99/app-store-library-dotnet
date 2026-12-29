using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Whether people can open an App Clip through an advanced experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperience/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppClipAdvancedExperienceStatus>))]
public enum AppClipAdvancedExperienceStatus
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// People can open the App Clip through it. Developers have reported experiences with this
    /// status that took days to work.
    /// </summary>
    [EnumMember(Value = "RECEIVED")]
    Received,

    /// <summary>
    /// It is turned off. Apple says that people can't open the App Clip through it then.
    /// </summary>
    [EnumMember(Value = "DEACTIVATED")]
    Deactivated,

    /// <summary>
    /// The app is being transferred to another developer.
    /// </summary>
    [EnumMember(Value = "APP_TRANSFER_IN_PROGRESS")]
    AppTransferInProgress
}
