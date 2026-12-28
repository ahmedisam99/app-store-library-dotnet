namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents an App Asset Libraries resource: the images and videos an app
/// can reuse across its App Store surfaces. Every app has exactly one, and its ID never changes.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibrary"/>
public sealed class AppAssetLibrary : Resource<AppAssetLibraryAttributes>
{
}
