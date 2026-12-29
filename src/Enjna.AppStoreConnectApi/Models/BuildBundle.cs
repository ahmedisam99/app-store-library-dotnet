namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents a Build Bundles resource: one of the binaries in a build,
/// such as the app or its App Clip.
/// </summary>
/// <remarks>
/// No endpoint returns one by itself. Read a build with <c>buildBundles</c> in its <c>include</c>,
/// and read each bundle with <see cref="ResourceResponse{TResource}.TryGetIncluded{TIncluded}"/>.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/buildbundle"/>
public sealed class BuildBundle : Resource<BuildBundleAttributes>
{
}
