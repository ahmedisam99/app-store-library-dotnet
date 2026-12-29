namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents a Profiles resource: a provisioning profile, which says who
/// can sign an app and where the app can run.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/profile"/>
public sealed class Profile : Resource<ProfileAttributes>
{
}
