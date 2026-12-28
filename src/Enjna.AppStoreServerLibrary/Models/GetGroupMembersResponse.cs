using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// A response that contains a page of the customers that belong to a group.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/getgroupmembersresponse"/>
public sealed class GetGroupMembersResponse
{
    /// <summary>
    /// The customers that belong to the group.
    /// </summary>
    [JsonPropertyName("members")]
    public GroupMemberEntry[]? Members { get; set; }

    /// <summary>
    /// A token you send in the next request to get more members. It's present only when more members are available.
    /// </summary>
    [JsonPropertyName("paginationToken")]
    public string? PaginationToken { get; set; }

    /// <summary>
    /// Whether the group has more members than the response contains.
    /// </summary>
    [JsonPropertyName("hasMore")]
    public bool? HasMore { get; set; }
}
