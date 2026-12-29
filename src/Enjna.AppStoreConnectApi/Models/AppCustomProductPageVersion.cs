namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents an App Custom Product Page Versions resource: what people see
/// on a custom product page, which goes through App Review as one unit.
/// </summary>
/// <remarks>
/// When App Review approves a version, it takes the place of the one before it on the App Store.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appcustomproductpageversion"/>
public sealed class AppCustomProductPageVersion : Resource<AppCustomProductPageVersionAttributes>
{
}
