namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents an App Infos resource: the name, categories and age rating
/// that all versions of an app share.
/// </summary>
/// <remarks>
/// An app that is on the App Store has two of these while you prepare its next version: the one
/// people see now, and the one that replaces it when that version goes live.
/// <see cref="AppInfoAttributes.State"/> tells them apart, and you can edit only the second.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appinfo"/>
public sealed class AppInfo : Resource<AppInfoAttributes>
{
}
