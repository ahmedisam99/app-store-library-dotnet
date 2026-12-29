namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents an Advanced App Clip Experiences resource: an App Clip card
/// for one link, which can belong to a place.
/// </summary>
/// <remarks>
/// No endpoint returns its localizations by themselves. Read the experience with
/// <c>localizations</c> in its <c>include</c>, and read each one as an
/// <see cref="AppClipAdvancedExperienceLocalization"/> with
/// <see cref="ResourceResponse{TResource}.TryGetIncluded{TIncluded}"/>.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperience"/>
public sealed class AppClipAdvancedExperience : Resource<AppClipAdvancedExperienceAttributes>
{
}
