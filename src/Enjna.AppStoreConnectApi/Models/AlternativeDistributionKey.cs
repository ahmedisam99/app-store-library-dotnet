namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents an Alternative Distribution Keys resource: the public key
/// that Apple checks the installs from your website or your alternative app marketplace with.
/// </summary>
/// <remarks>
/// Your server signs an install verification token for each install with the private key. The ID of
/// this resource is the <c>kid</c> in the header of that token.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/alternativedistributionkey"/>
public sealed class AlternativeDistributionKey : Resource<AlternativeDistributionKeyAttributes>
{
}
