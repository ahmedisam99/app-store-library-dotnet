using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models.Enums;

/// <summary>
/// Whether Apple or your app hosts the invitations to the seats of a multiseat purchase.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invitationmanagement"/>
[JsonConverter(typeof(JsonEnumMemberConverter<InvitationManagement>))]
public enum InvitationManagement
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Apple hosts the invitations.
    /// </summary>
    [EnumMember(Value = "APPLE")]
    Apple,

    /// <summary>
    /// Your app hosts the invitations.
    /// </summary>
    [EnumMember(Value = "DEVELOPER")]
    Developer
}
