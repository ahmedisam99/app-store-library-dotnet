using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that invites a person to your team.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/userinvitationcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class UserInvitationCreateRequestDataAttributes
{
    /// <summary>
    /// The address to send the invitation to. This attribute is required.
    /// </summary>
    [JsonPropertyName("email")]
    public required string Email { get; set; }

    /// <summary>
    /// The person's first name. This attribute is required.
    /// </summary>
    [JsonPropertyName("firstName")]
    public required string FirstName { get; set; }

    /// <summary>
    /// The person's last name. This attribute is required.
    /// </summary>
    [JsonPropertyName("lastName")]
    public required string LastName { get; set; }

    /// <summary>
    /// What the person can see and do once they accept. This attribute is required.
    /// </summary>
    [JsonPropertyName("roles")]
    public required UserRole[] Roles { get; set; }

    /// <summary>
    /// Whether the person will see all apps of your team, also the ones you add later. To limit
    /// them to some, send <c>false</c> together with
    /// <see cref="UserInvitationCreateRequestDataRelationships.VisibleApps"/>. Apple leaves this
    /// optional and doesn't say what happens without it. This library requires it, since nobody
    /// would notice that a person sees too much.
    /// </summary>
    [JsonPropertyName("allAppsVisible")]
    public required bool AllAppsVisible { get; set; }

    /// <summary>
    /// Whether the person can use certificates, identifiers and profiles on Apple's website.
    /// Apple's help says that someone who can also sees all your apps.
    /// </summary>
    [JsonPropertyName("provisioningAllowed")]
    public bool? ProvisioningAllowed { get; set; }
}
