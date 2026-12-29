namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents a Webhook Events resource: something that happened to an app.
/// A delivery has it in its response when you include <c>event</c>.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/webhookevent"/>
public sealed class WebhookEvent : Resource<WebhookEventAttributes>
{
}
