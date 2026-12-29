using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that starts a build.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cibuildruncreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class CiBuildRunCreateRequestDataAttributes
{
    /// <summary>
    /// Whether to build without cached data. That takes much longer, which costs compute hours. It
    /// counts for this build only. Apple doesn't say whether leaving it out follows
    /// <see cref="CiWorkflowAttributes.Clean"/>, or whether <c>false</c> overrides it.
    /// </summary>
    [JsonPropertyName("clean")]
    public bool? Clean { get; set; }
}
