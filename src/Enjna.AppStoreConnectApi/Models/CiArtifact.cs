namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents an Artifacts resource: a file that an action of a build made,
/// such as its logs or the app.
/// </summary>
/// <remarks>
/// Xcode Cloud keeps it for up to 30 days after the build is done.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ciartifact"/>
public sealed class CiArtifact : Resource<CiArtifactAttributes>
{
}
