using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// A response that contains the seat counts and the seat claims of a group subscription that uses developer-hosted invitations.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/getseatinforesponse"/>
public sealed class GetSeatInfoResponse
{
    /// <summary>
    /// The number of seats that are available to claim.
    /// </summary>
    [JsonPropertyName("availableSeatCount")]
    public int? AvailableSeatCount { get; set; }

    /// <summary>
    /// The total number of seats in the subscription.
    /// </summary>
    [JsonPropertyName("totalSeatCount")]
    public int? TotalSeatCount { get; set; }

    /// <summary>
    /// The identifiers of the active seat claims.
    /// </summary>
    [JsonPropertyName("assignedSeatClaimIds")]
    public string[]? AssignedSeatClaimIds { get; set; }
}
