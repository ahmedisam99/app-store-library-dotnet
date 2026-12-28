using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// A customer that belongs to a group.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/groupmemberentry"/>
public sealed class GroupMemberEntry
{
    /// <summary>
    /// The unique identifier of the member's app download transaction.
    /// </summary>
    [JsonPropertyName("appTransactionId")]
    public string? AppTransactionId { get; set; }
}
