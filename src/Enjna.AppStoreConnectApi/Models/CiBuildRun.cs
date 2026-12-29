namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents a Build Runs resource: one build of a workflow, with all its
/// actions.
/// </summary>
/// <remarks>
/// Don't confuse it with <see cref="Build"/>, which is the app that a build run can deliver to App
/// Store Connect.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cibuildrun"/>
public sealed class CiBuildRun : Resource<CiBuildRunAttributes>
{
}
