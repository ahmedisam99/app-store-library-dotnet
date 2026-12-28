using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The request body that identifies the customer who occupies a claimed seat.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/associateseatrequest"/>
public sealed class AssociateSeatRequest
{
    /// <summary>
    /// The app transaction identifier of the customer who occupies the seat.
    /// </summary>
    [JsonPropertyName("appTransactionId")]
    public required string AppTransactionId { get; set; }
}
