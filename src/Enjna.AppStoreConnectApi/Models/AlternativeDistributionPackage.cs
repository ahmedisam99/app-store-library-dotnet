namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents an Alternative Distribution Packages resource: what someone
/// needs to offer one App Store version of an app outside the App Store.
/// </summary>
/// <remarks>
/// An App Store version has only one package, and the package can have several versions of its own.
/// The files are in those.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/alternativedistributionpackage"/>
public sealed class AlternativeDistributionPackage : Resource<AlternativeDistributionPackageAttributes>
{
}
