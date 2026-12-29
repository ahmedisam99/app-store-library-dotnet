using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to invite a person to your team.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/userinvitationcreaterequest"/>
public sealed class UserInvitationCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required UserInvitationCreateRequestData Data { get; set; }
}
