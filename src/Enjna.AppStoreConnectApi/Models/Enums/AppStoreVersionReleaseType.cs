using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// How an App Store version goes live once it is approved.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversion/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppStoreVersionReleaseType>))]
public enum AppStoreVersionReleaseType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// You release the version yourself.
    /// </summary>
    [EnumMember(Value = "MANUAL")]
    Manual,

    /// <summary>
    /// The version goes live as soon as it is approved.
    /// </summary>
    [EnumMember(Value = "AFTER_APPROVAL")]
    AfterApproval,

    /// <summary>
    /// The version goes live after approval, no earlier than the date you set. If it is approved
    /// before then, it waits as <see cref="AppVersionState.PendingDeveloperRelease"/>.
    /// </summary>
    [EnumMember(Value = "SCHEDULED")]
    Scheduled
}
