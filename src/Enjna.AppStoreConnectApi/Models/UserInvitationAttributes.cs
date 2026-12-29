using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a User Invitations resource. They are personal data.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/userinvitation/attributes-data.dictionary"/>
public sealed class UserInvitationAttributes
{
    /// <summary>
    /// The address the invitation went to. The person can accept it with an Apple Account that has
    /// another address.
    /// </summary>
    [JsonPropertyName("email")]
    public string? Email { get; set; }

    /// <summary>
    /// The person's first name.
    /// </summary>
    [JsonPropertyName("firstName")]
    public string? FirstName { get; set; }

    /// <summary>
    /// The person's last name.
    /// </summary>
    [JsonPropertyName("lastName")]
    public string? LastName { get; set; }

    /// <summary>
    /// When the invitation expires, three days after it was sent.
    /// </summary>
    [JsonPropertyName("expirationDate")]
    public DateTimeOffset? ExpirationDate { get; set; }

    /// <summary>
    /// What the person can see and do once they accept. Apple deprecated the permission to download
    /// reports, <c>ACCESS_TO_REPORTS</c>, in App Store Connect API 4.3, so it reads as
    /// <see cref="UserRole._Unmapped"/>.
    /// </summary>
    [JsonPropertyName("roles")]
    public UserRole[]? Roles { get; set; }

    /// <summary>
    /// Whether the person will see all apps of your team. When it is <c>false</c>, they will see
    /// only the <c>visibleApps</c> of the invitation.
    /// </summary>
    [JsonPropertyName("allAppsVisible")]
    public bool? AllAppsVisible { get; set; }

    /// <summary>
    /// Whether the person can use certificates, identifiers and profiles on Apple's website.
    /// Apple's help says that someone who can also sees all your apps.
    /// </summary>
    [JsonPropertyName("provisioningAllowed")]
    public bool? ProvisioningAllowed { get; set; }
}
