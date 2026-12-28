namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents an App Asset Library Placements resource, which shows one
/// library image or video on one App Store surface. It can't change after you create it: to show
/// something else in its place, delete it, create another and order the group again.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryplacement"/>
public sealed class AppAssetLibraryPlacement : Resource<AppAssetLibraryPlacementAttributes>
{
}
