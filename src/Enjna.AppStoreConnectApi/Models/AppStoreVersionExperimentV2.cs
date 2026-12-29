namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents an App Store Version Experiments resource: a test that shows
/// some people another version of an app's product page, to find out which one brings more
/// downloads.
/// </summary>
/// <remarks>
/// App Store Connect calls it a product page optimization test. What people see instead of the
/// product page is in its treatments.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionexperimentv2"/>
public sealed class AppStoreVersionExperimentV2 : Resource<AppStoreVersionExperimentV2Attributes>
{
}
