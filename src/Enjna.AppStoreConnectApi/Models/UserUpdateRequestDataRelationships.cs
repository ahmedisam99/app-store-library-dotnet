using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that changes what a person on your team can see and do.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/userupdaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class UserUpdateRequestDataRelationships
{
    /// <summary>
    /// The only apps the person sees from now on, of type <c>apps</c>. They replace the whole list,
    /// so the person loses every app you leave out. Apple doesn't say what this does for someone
    /// who sees all apps, so send <see cref="UserUpdateRequestDataAttributes.AllAppsVisible"/> as
    /// <c>false</c> with it.
    /// </summary>
    [JsonPropertyName("visibleApps")]
    public RelationshipDeclarationList? VisibleApps { get; set; }
}
