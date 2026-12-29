using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that invites a person to your team.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/userinvitationcreaterequest/data-data.dictionary"/>
public sealed class UserInvitationCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>userInvitations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "userInvitations";

    /// <summary>
    /// The attributes to set. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required UserInvitationCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The apps the person will see. Leave this out for someone who sees all of them.
    /// </summary>
    [JsonPropertyName("relationships")]
    public UserInvitationCreateRequestDataRelationships? Relationships { get; set; }
}
