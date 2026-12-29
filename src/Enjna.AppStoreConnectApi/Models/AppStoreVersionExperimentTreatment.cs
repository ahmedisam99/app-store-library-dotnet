namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents an App Store Version Experiment Treatments resource: what an
/// experiment shows some people instead of the product page.
/// </summary>
/// <remarks>
/// A treatment is a copy of the product page, on which you change the app icon, the screenshots or
/// the app previews. An experiment can have up to three.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionexperimenttreatment"/>
public sealed class AppStoreVersionExperimentTreatment : Resource<AppStoreVersionExperimentTreatmentAttributes>
{
}
