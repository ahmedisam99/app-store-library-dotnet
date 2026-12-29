using System;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// An exception thrown when a webhook notification isn't signed with the secret of the webhook, so
/// it might not come from App Store Connect. It doesn't say what was wrong with the signature.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/configuring-webhook-notifications"/>
public sealed class WebhookSignatureException : Exception
{
    /// <summary>
    /// Creates a new webhook signature exception.
    /// </summary>
    public WebhookSignatureException()
        : base("The signature of the webhook notification is missing or wrong.")
    {
    }
}
