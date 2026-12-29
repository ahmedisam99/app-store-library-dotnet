namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents an App Clips resource: a small part of an app that people can
/// open without installing the app.
/// </summary>
/// <remarks>
/// App Store Connect adds it when you upload a build that has an App Clip. You can't create one
/// yourself.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclip"/>
public sealed class AppClip : Resource<AppClipAttributes>
{
}
