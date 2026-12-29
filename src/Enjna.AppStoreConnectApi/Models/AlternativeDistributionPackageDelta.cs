namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents an Alternative Distribution Package Deltas resource: an
/// encrypted update from one version of an app to another, with only what changed.
/// </summary>
/// <remarks>
/// The device picks one instead of a variant when it has a version of the app that fits. Its ID is
/// the <c>publicId</c> in the manifest of the package.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/alternativedistributionpackagedelta"/>
public sealed class AlternativeDistributionPackageDelta : Resource<AlternativeDistributionPackageDeltaAttributes>
{
}
