namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents an App Custom Product Pages resource: another version of an
/// app's product page on the App Store, with an address of its own.
/// </summary>
/// <remarks>
/// What people see on the page is in its versions, which go through App Review. The page itself has
/// its name, and whether people can see it.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appcustomproductpage"/>
public sealed class AppCustomProductPage : Resource<AppCustomProductPageAttributes>
{
}
