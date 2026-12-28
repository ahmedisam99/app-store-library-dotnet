using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The request body to claim a seat in a group subscription that uses developer-hosted invitations.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/claimseatrequest"/>
public sealed class ClaimSeatRequest
{
    /// <summary>
    /// A unique identifier you generate for the claim. Maximum length: 128 characters.
    /// If a request fails or times out, send the same value again, so that you don't claim a second seat.
    /// </summary>
    [JsonPropertyName("requestIdentifier")]
    public required string RequestIdentifier { get; set; }

    /// <summary>
    /// The app transaction identifier of the customer who occupies the seat, if you know it when you claim the seat.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appTransactionId")]
    public string? AppTransactionId { get; set; }
}
