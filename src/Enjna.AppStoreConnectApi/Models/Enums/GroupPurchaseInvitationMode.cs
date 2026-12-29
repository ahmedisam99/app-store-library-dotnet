using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Who hosts the seat invitations for the multiseat purchases customers make in an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/app/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<GroupPurchaseInvitationMode>))]
public enum GroupPurchaseInvitationMode
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Apple sends the invitations and manages how members accept them. This is the default.
    /// </summary>
    [EnumMember(Value = "APPLE_HOSTED")]
    AppleHosted,

    /// <summary>
    /// Your app hosts the invitations. You're responsible for verifying the age of invited members
    /// and getting any parental consent.
    /// </summary>
    [EnumMember(Value = "DEVELOPER_HOSTED")]
    DeveloperHosted
}
