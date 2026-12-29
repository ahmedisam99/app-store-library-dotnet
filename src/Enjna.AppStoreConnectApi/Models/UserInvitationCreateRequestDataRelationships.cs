using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that invites a person to your team.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/userinvitationcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class UserInvitationCreateRequestDataRelationships
{
    /// <summary>
    /// The only apps the person will see, of type <c>apps</c>. Send them when
    /// <see cref="UserInvitationCreateRequestDataAttributes.AllAppsVisible"/> is <c>false</c>.
    /// </summary>
    [JsonPropertyName("visibleApps")]
    public RelationshipDeclarationList? VisibleApps { get; set; }
}
