using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Users resource. They are personal data.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/user/attributes-data.dictionary"/>
public sealed class UserAttributes
{
    /// <summary>
    /// The person's Apple Account.
    /// </summary>
    [JsonPropertyName("username")]
    public string? Username { get; set; }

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
    /// What the person can see and do. Apple deprecated the permission to download reports,
    /// <c>ACCESS_TO_REPORTS</c>, in App Store Connect API 4.3, so it reads as
    /// <see cref="UserRole._Unmapped"/>.
    /// </summary>
    [JsonPropertyName("roles")]
    public UserRole[]? Roles { get; set; }

    /// <summary>
    /// Whether the person sees all apps of your team, also the ones you add later. When it is
    /// <c>false</c>, they see only the <c>visibleApps</c> of the user.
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
