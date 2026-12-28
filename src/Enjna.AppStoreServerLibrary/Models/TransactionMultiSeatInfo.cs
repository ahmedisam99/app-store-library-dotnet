using System.Text.Json.Serialization;
using Enjna.AppStoreServerLibrary.Models.Enums;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// Information about the seats in a transaction for a multiseat purchase.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/transactionmultiseatinfo"/>
public sealed class TransactionMultiSeatInfo
{
    /// <summary>
    /// Whether Apple or your app hosts the invitations to the seats of the purchase.
    /// </summary>
    [JsonPropertyName("invitationManagement")]
    public InvitationManagement? InvitationManagement { get; set; }

    /// <summary>
    /// The number of seats in this transaction at each price.
    /// </summary>
    [JsonPropertyName("priceTiers")]
    public MultiSeatPriceTier[]? PriceTiers { get; set; }

    /// <summary>
    /// The number of seats in this transaction that a seat-based refund revoked.
    /// </summary>
    [JsonPropertyName("revokedSeatQuantity")]
    public int? RevokedSeatQuantity { get; set; }
}
