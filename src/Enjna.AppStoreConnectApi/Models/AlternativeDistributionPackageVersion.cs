namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents an Alternative Distribution Package Versions resource: one
/// state of an alternative distribution package, with its variants and deltas.
/// </summary>
/// <remarks>
/// This isn't a version of the app. Apple sends the variants first, so nobody has to wait for the
/// deltas. If there are any, they come later, in another version of the package.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/alternativedistributionpackageversion"/>
public sealed class AlternativeDistributionPackageVersion : Resource<AlternativeDistributionPackageVersionAttributes>
{
}
