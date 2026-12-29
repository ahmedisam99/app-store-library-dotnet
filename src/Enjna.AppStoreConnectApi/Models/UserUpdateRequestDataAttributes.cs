using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes what a person on your team can see and do.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/userupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class UserUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// All the roles the person has from now on. Leave this unassigned to keep the ones they have.
    /// <c>null</c> asks Apple to clear them. If they have <see cref="UserRole._Unmapped"/>, change
    /// their roles in App Store Connect instead: sending it throws, and a list without it takes
    /// that role away.
    /// </summary>
    [JsonPropertyName("roles")]
    public UserRole[]? Roles { get => Get<UserRole[]?>(); set => Set(value); }

    /// <summary>
    /// Whether the person sees all apps of your team, also the ones you add later. To limit them to
    /// some, send <c>false</c> together with
    /// <see cref="UserUpdateRequestDataRelationships.VisibleApps"/>.
    /// </summary>
    [JsonPropertyName("allAppsVisible")]
    public bool? AllAppsVisible { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Whether the person can use certificates, identifiers and profiles on Apple's website.
    /// Apple's help says that someone who can also sees all your apps.
    /// </summary>
    [JsonPropertyName("provisioningAllowed")]
    public bool? ProvisioningAllowed { get => Get<bool?>(); set => Set(value); }
}
