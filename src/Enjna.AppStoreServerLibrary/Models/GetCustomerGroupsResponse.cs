using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// A response that contains the groups a customer belongs to, and their role in each group.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/getcustomergroupsresponse"/>
public sealed class GetCustomerGroupsResponse
{
    /// <summary>
    /// The groups that the customer belongs to, or an empty array if there are none.
    /// </summary>
    [JsonPropertyName("groups")]
    public GroupEntry[]? Groups { get; set; }
}
