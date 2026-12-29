namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents an Alternative Distribution Package Variants resource: the
/// whole app, encrypted, for some kinds of devices.
/// </summary>
/// <remarks>
/// Its ID is the <c>publicId</c> in the manifest of the package.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/alternativedistributionpackagevariant"/>
public sealed class AlternativeDistributionPackageVariant : Resource<AlternativeDistributionPackageVariantAttributes>
{
}
