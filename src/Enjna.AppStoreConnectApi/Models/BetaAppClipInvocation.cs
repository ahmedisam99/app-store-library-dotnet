namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents a Beta App Clip Invocations resource: a link that testers
/// open the App Clip of a build with, in the TestFlight app.
/// </summary>
/// <remarks>
/// No endpoint returns its localizations by themselves. Read the invocation with
/// <c>betaAppClipInvocationLocalizations</c> in its <c>include</c>, and find their IDs in the
/// relationship of that name.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaappclipinvocation"/>
public sealed class BetaAppClipInvocation : Resource<BetaAppClipInvocationAttributes>
{
}
