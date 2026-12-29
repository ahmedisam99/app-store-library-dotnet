using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// The people an in-app event is for, which the App Store uses for its recommendations. Everyone
/// can find the event, whichever you choose.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appevent/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppEventPurpose>))]
public enum AppEventPurpose
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The event is for everyone.
    /// </summary>
    [EnumMember(Value = "APPROPRIATE_FOR_ALL_USERS")]
    AppropriateForAllUsers,

    /// <summary>
    /// The event is for people who never downloaded the app.
    /// </summary>
    [EnumMember(Value = "ATTRACT_NEW_USERS")]
    AttractNewUsers,

    /// <summary>
    /// The event is for people who opened the app recently.
    /// </summary>
    [EnumMember(Value = "KEEP_ACTIVE_USERS_INFORMED")]
    KeepActiveUsersInformed,

    /// <summary>
    /// The event is for people who downloaded the app, and haven't opened it recently.
    /// </summary>
    [EnumMember(Value = "BRING_BACK_LAPSED_USERS")]
    BringBackLapsedUsers
}
