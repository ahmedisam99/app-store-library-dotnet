namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents an Actors resource: who did something in App Store Connect,
/// which is a person, an API key, Xcode Cloud or Apple.
/// </summary>
/// <remarks>
/// <para>
/// Other resources point to it. To get it in the same response, name one of these in the
/// <c>include</c>, and read it with
/// <see cref="ResourceResponse{TResource}.TryGetIncluded{TIncluded}"/> and the type <c>actors</c>:
/// </para>
/// <para>
/// <see cref="ReviewSubmission"/> has <c>submittedByActor</c> and <c>lastUpdatedByActor</c>.
/// <see cref="Nomination"/> has <c>createdByActor</c>, <c>lastModifiedByActor</c> and
/// <c>submittedByActor</c>. <see cref="InAppPurchaseOfferCodeCustomCode"/> and
/// <see cref="InAppPurchaseOfferCodeOneTimeUseCode"/> have <c>createdByActor</c> and
/// <c>deactivatedByActor</c>.
/// </para>
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/actor"/>
public sealed class Actor : Resource<ActorAttributes>
{
}
