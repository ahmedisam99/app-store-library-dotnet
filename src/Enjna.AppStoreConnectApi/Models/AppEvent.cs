namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents an App Events resource: an in-app event that the App Store
/// shows people, such as a competition or a premiere.
/// </summary>
/// <remarks>
/// What people read about it is in its localizations.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appevent"/>
public sealed class AppEvent : Resource<AppEventAttributes>
{
}
