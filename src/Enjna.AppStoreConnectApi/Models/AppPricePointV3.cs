namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents an App Price Points resource: one price the App Store offers
/// for an app in one territory, together with what you earn from it. You set an app's price by
/// pointing at a price point rather than by naming an amount.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/apppricepointv3"/>
public sealed class AppPricePointV3 : Resource<AppPricePointV3Attributes>
{
}
