namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents an App Asset Library Reference Data resource: Apple's catalog
/// of the files, placement groups and limits the asset library accepts today.
/// </summary>
/// <remarks>
/// Read the catalog when your integration starts instead of hard-coding what is in it. Apple adds
/// specifications and placement groups with new devices, without a new API version.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryrefdatum"/>
public sealed class AppAssetLibraryRefDatum : Resource<AppAssetLibraryRefDatumAttributes>
{
}
