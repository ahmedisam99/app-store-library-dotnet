namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents a Workflows resource: what Xcode Cloud does with a product,
/// and when.
/// </summary>
/// <remarks>
/// The API doesn't show everything that a workflow has in Xcode. The post-actions, such as sending
/// the build to testers or a notification to your team, and the environment variables are missing.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ciworkflow"/>
public sealed class CiWorkflow : Resource<CiWorkflowAttributes>
{
}
