using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// A response that contains the identifier of a seat claim.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/claimseatresponse"/>
public sealed class ClaimSeatResponse
{
    /// <summary>
    /// The identifier of the seat claim that the request created.
    /// </summary>
    [JsonPropertyName("seatClaimId")]
    public string? SeatClaimId { get; set; }
}
