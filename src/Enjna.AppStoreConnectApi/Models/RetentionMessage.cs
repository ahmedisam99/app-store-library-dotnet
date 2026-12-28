namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents a Retention Messages resource, which gives people who start
/// to cancel an auto-renewable subscription a reason to stay. It belongs to an app, holds its
/// content in versions, and appears for the subscriptions you assign it to.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/retentionmessage"/>
public sealed class RetentionMessage : Resource<RetentionMessageAttributes>
{
}
